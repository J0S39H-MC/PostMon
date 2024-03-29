using Disruptor.Dsl;
using PostMon.CloudServices;
using PostMon.Configuration;
using PostMon.EventHandlers;
using PostMon.Interfaces;
using PostMon.Models;
using PostMon.Services;
using Serilog;
using System.Diagnostics;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace PostMon.Processors
{
    internal sealed class DisruptorProcessor : IProcessor
    {        
        private readonly TradeFileDataService dataService;
        private readonly IMapper<TradeRecord> tradeMapper;
        private readonly PostTradeEventHandler eventHandler;
        private readonly Disruptor<Trade> disruptor;
        private readonly PostMonConfig config;
        private readonly IStoreManager cloudStorageManager;
        private IObservable<string> obsTrades;
        private IDisposable handle;
        private long starttime; 
        private readonly FileWriter fileWriter;
        
        public bool IsComplete { get; private set; }

        // thread for observing messages 
        private readonly IScheduler observerThread = new NewThreadScheduler(x => new Thread(x) { Name = "ObserverThread" });
        
        public DisruptorProcessor(TradeFileDataService dataService, IMapper<TradeRecord> mapper, PostMonConfig config, IStoreManager storeManager)
        {
            this.dataService = dataService;
            this.tradeMapper = mapper;
            this.config = config;
            this.cloudStorageManager = storeManager;
            this.disruptor = new Disruptor<Trade>(() => new Trade(), config.CacheSize);
            this.eventHandler = new PostTradeEventHandler();
            this.fileWriter = new FileWriter(config);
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

            Console.WriteLine(Thread.CurrentThread.Name);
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
            fileWriter.Write(eventHandler.TradeSummary);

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