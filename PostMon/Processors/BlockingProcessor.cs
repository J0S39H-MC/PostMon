using PostMon.CloudServices;
using PostMon.Configuration;
using PostMon.EventHandlers;
using PostMon.Interfaces;
using PostMon.Models;
using PostMon.Services;
using Serilog;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace PostMon.Processors
{
    internal class BlockingProcessor : IProcessor
    {
        public bool IsComplete { get; private set; }

        // thread-safe collections
        // todo consider replacing with channels ?
        private readonly BlockingCollection<string> unparsedRecordCache;
        private readonly BlockingCollection<TradeRecord> parsedRecordCache;
        private readonly BlockingCollection<TradeSummaryRecord> summaryRecordCache;

        private readonly IMapper<TradeRecord> tradeMapper;
        private readonly TradeFileDataService fileDataService;
        private readonly TradeRecordEventHandler eventHandler;
        private readonly PostMonConfig config;
        private readonly IStoreManager cloudStorageManager;
        private readonly FileWriter fileWriter;
        private long starttime;
        private int sequence;        

        public BlockingProcessor(TradeFileDataService dataService, IMapper<TradeRecord> mapper, PostMonConfig postMonConfig, IStoreManager storeManager)
        {
            if (dataService is null)
                throw new ArgumentNullException(nameof(dataService));   

            fileDataService = dataService as TradeFileDataService;
            tradeMapper = mapper;  
            config = postMonConfig;
            cloudStorageManager = storeManager;

            unparsedRecordCache = new BlockingCollection<string>(new ConcurrentQueue<string>(), postMonConfig.CacheSize);
            parsedRecordCache = new BlockingCollection<TradeRecord>(new ConcurrentQueue<TradeRecord>(), postMonConfig.CacheSize);
            summaryRecordCache = new BlockingCollection<TradeSummaryRecord>();
            eventHandler = new TradeRecordEventHandler();
            fileWriter = new FileWriter(config);
        }

        public void Start()
        {            
            //// create and kick off dedicated thread for reading (streaming) records from source.
            var readerTask = Task.Factory.StartNew(() => 
            {
                starttime = Stopwatch.GetTimestamp();
                fileDataService.TryFillTradeDataCache(unparsedRecordCache); 
            }, TaskCreationOptions.LongRunning);

            //// create and kick of thread for parsing
            var parserTask = Task.Factory.StartNew(() => { ParseSourceTradeData(unparsedRecordCache, parsedRecordCache); }, TaskCreationOptions.None);

            //// aggregator task trade
            var aggregatorTask = Task.Factory.StartNew(() => { AggregateTradeData(parsedRecordCache, summaryRecordCache); },  TaskCreationOptions.None);

            Task.WaitAll(readerTask, parserTask, aggregatorTask);
        }

        private async void AggregateTradeData(BlockingCollection<TradeRecord> parsedRecordCache, BlockingCollection<TradeSummaryRecord> summaryRecordCache)
        {
            if (parsedRecordCache != null && summaryRecordCache != null)
            {
                try
                {                    
                    foreach (TradeRecord tradeRecord in parsedRecordCache.GetConsumingEnumerable())
                    {
                        eventHandler.OnEvent(tradeRecord);
                    }
                }
                finally
                {
                    summaryRecordCache.CompleteAdding();

                    fileWriter.Write(eventHandler.TradeSummary);

                    IsComplete = true;
                }
            }
        }

        private void ParseSourceTradeData(BlockingCollection<string> unparsedRecordCache, BlockingCollection<TradeRecord> parsedRecordCache)
        {
            try
            {
                foreach (string record in unparsedRecordCache.GetConsumingEnumerable())
                {
                    if (tradeMapper.TryMap(record, out TradeRecord trade))
                    {
                        sequence++;
                        parsedRecordCache.Add(trade);
                    }
                }
            }
            finally
            {
                parsedRecordCache.CompleteAdding();
            }
        }

        public void Shutdown()
        {
            summaryRecordCache?.Dispose();
        }
    }
}