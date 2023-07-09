using Disruptor.Dsl;
using PostMon.Configuration;
using PostMon.EventHandlers;
using PostMon.Interfaces;
using PostMon.Models;
using Serilog;
using System.Diagnostics;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace PostMon.Processors
{
    public sealed class DisruptorProcessor : IProcessor
    {        
        private readonly IObservableDataService dataService;
        private readonly IMapper<TradeRecord> tradeMapper;
        private readonly PostTradeEventHandler eventHandler;
        private readonly Disruptor<Trade> disruptor;
        private readonly PostMonConfig config;
        private IObservable<string> obsTrades;
        private IDisposable handle;
        private long starttime;     

        public bool IsComplete { get; private set; }

        private readonly IScheduler subscriberThread = new NewThreadScheduler(x => new Thread(x) { Name = "WriterThread" });
        private readonly IScheduler observerThread = new NewThreadScheduler(x => new Thread(x) { Name = "ReaderThread" });

        public DisruptorProcessor(IObservableDataService dataService, IMapper<TradeRecord> mapper, PostMonConfig config)
        {
            this.dataService = dataService;
            this.tradeMapper = mapper;
            this.config = config;
            this.disruptor = new Disruptor<Trade>(() => new Trade(), config.CacheSize);
            this.eventHandler = new PostTradeEventHandler();
        }

        public void Start()
        {
            disruptor.HandleEventsWith(eventHandler);
            disruptor.Start();
            obsTrades = dataService.GetObservableTradeData();
            handle = obsTrades.SubscribeOn(subscriberThread).ObserveOn(observerThread).Subscribe((rawMessage) => OnNext(rawMessage), OnError, OnCompleted);
            starttime = Stopwatch.GetTimestamp();
        }

        private object OnNext(string rawMessage)
        {
            if (tradeMapper.TryMap(rawMessage, out TradeRecord tradeRecord))
            {
                using (var scope = disruptor.PublishEvent())
                {
                    // reuses an object from the ring buffer.
                    Trade trade = scope.Event();
                    trade.TimeStamp = tradeRecord.timeStamp;
                    trade.Symbol = tradeRecord.symbol;
                    trade.Price = tradeRecord.price;
                    trade.Quantity = tradeRecord.quantity;
                }
            }

            return System.Reactive.Unit.Default;
        }

        private void OnCompleted()
        {          
            string outputfileName = $"{DateTime.Now.ToString("yyyyMMddhhmmssff")}-{config.OutboundFileName}";
            string outputPath = Path.Combine(config.OutboundFilePath, outputfileName);
            FileInfo fileInfo = new FileInfo(outputPath);
            using (StreamWriter str = new StreamWriter(outputPath))
            {
                foreach (var item in eventHandler.TradeSummary.OrderBy(p => p.Key))
                {
                    str.WriteLine($"{item.Value.Symbol},{item.Value.MaxTimeGap},{item.Value.TotalVolume},{item.Value.WeightedAveragePrice},{item.Value.MaxPrice}");
                }

                var stoptime = Stopwatch.GetTimestamp();
                TimeSpan timeSpan = Stopwatch.GetElapsedTime(starttime, stoptime);
               
                Log.Information($"{outputPath} : Processed {disruptor.GetSequenceValueFor(eventHandler) + 1} records in {timeSpan.Milliseconds}ms");
                //str.WriteLine($"Time Taken: { stopwatch.Elapsed.TotalMilliseconds}ms ");
            }

            IsComplete = true;
        }

        private void OnError(Exception e)
        {
            // log error
            Log.Error($"Exception occurred during processing of file at {config.InboundFilePath}", e);
        }   

        public void Shutdown()
        {
            handle?.Dispose();
            disruptor?.Shutdown();
        }
    }
}