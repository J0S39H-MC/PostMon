using Disruptor.Dsl;
using PostMon.CloudServices;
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
    internal sealed class DisruptorProcessor : IProcessor
    {        
        private readonly IObservableDataService dataService;
        private readonly IMapper<TradeRecord> tradeMapper;
        private readonly PostTradeEventHandler eventHandler;
        private readonly Disruptor<Trade> disruptor;
        private readonly PostMonConfig config;
        private readonly IStoreManager cloudStorageManager;
        private IObservable<string> obsTrades;
        private IDisposable handle;
        private long starttime;  
        
        public bool IsComplete { get; private set; }

        private readonly IScheduler observerThread = new NewThreadScheduler(x => new Thread(x) { Name = "ObserverThread" });
        
        public DisruptorProcessor(IObservableDataService dataService, IMapper<TradeRecord> mapper, PostMonConfig config, IStoreManager storeManager)
        {
            this.dataService = dataService;
            this.tradeMapper = mapper;
            this.config = config;
            this.cloudStorageManager = storeManager;
            this.disruptor = new Disruptor<Trade>(() => new Trade(), config.CacheSize);
            this.eventHandler = new PostTradeEventHandler();
        }

        public void Start()
        {
            disruptor.HandleEventsWith(eventHandler);
            disruptor.Start();
            obsTrades = dataService.GetObservableTradeData();
            handle = obsTrades.ObserveOn(observerThread).Subscribe((rawMessage) => OnNext(rawMessage), OnError, OnCompleted);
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

        private async void OnCompleted()
        {
            string currentDts = DateTime.Now.ToString("yyyyMMddhhmmssff");
            string outputfileName = $"{currentDts}-{config.OutboundFileName}";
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
            }

            if (!string.IsNullOrWhiteSpace(config.S3Bucket))
            {
                Log.Information($"uploading {outputPath} to cloud storage {config.S3Bucket}");

                var uploadStart = Stopwatch.GetTimestamp();
                var isSuccess = await cloudStorageManager.Store(config.S3Bucket, $"{currentDts}-PostMonTradeAnalytics", outputPath);
                var uploadEnd = Stopwatch.GetTimestamp();

                Log.Information(isSuccess ? $"Successsfully uploaded file to {config.S3Bucket} in {Stopwatch.GetElapsedTime(uploadStart, uploadEnd).Milliseconds}ms" : $"Failed to upload file to {config.S3Bucket}");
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