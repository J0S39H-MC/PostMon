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

        private readonly BlockingCollection<string> unparsedRecordCache;
        private readonly BlockingCollection<TradeRecord> parsedRecordCache;
        private readonly BlockingCollection<TradeSummaryRecord> summaryRecordCache;

        private readonly IMapper<TradeRecord> tradeMapper;
        private readonly TradeFileDataService fileDataService;
        private readonly TradeRecordEventHandler eventHandler;
        private readonly PostMonConfig config;
        private readonly IStoreManager cloudStorageManager;
        private long starttime;        
        private int totalRecordCount;

        public BlockingProcessor(IObservableDataService dataService, IMapper<TradeRecord> mapper, PostMonConfig postMonConfig, IStoreManager storeManager)
        {
            if (dataService is null)
                throw new ArgumentNullException(nameof(dataService));   

            fileDataService = dataService as TradeFileDataService;
            tradeMapper = mapper;  
            unparsedRecordCache = new BlockingCollection<string>(new ConcurrentQueue<string>(), postMonConfig.CacheSize);
            parsedRecordCache = new BlockingCollection<TradeRecord>(new ConcurrentQueue<TradeRecord>(), postMonConfig.CacheSize);
            summaryRecordCache = new BlockingCollection<TradeSummaryRecord>();
            eventHandler = new TradeRecordEventHandler();
            config = postMonConfig;
            cloudStorageManager = storeManager;
        }

        public void Shutdown()
        {            
            summaryRecordCache?.Dispose();
        }

        public void Start()
        {            
            //// create and kick off dedicated thread for reading (streaming) records from source.
            var readerTask = Task.Factory.StartNew(() =>
            {
                starttime = Stopwatch.GetTimestamp();

                foreach (string dataLine in fileDataService.getTradeData()) 
                {
                    if (dataLine == null)
                    {
                        unparsedRecordCache.CompleteAdding();
                        break;
                    }
                    
                    Interlocked.Increment(ref totalRecordCount);
                    unparsedRecordCache.TryAdd(dataLine);
                }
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
                    //foreach (var tradeRecord in sourceCache.GetConsumingEnumerable())
                    foreach (TradeRecord tradeRecord in parsedRecordCache.GetConsumingEnumerable())
                    {
                        eventHandler.OnEvent(tradeRecord);
                    }
                }
                finally
                {
                    summaryRecordCache.CompleteAdding();

                    string currentDts = DateTime.Now.ToString("yyyyMMddhhmmssff");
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


                        Log.Information($"{outputPath} : Processed { totalRecordCount } records in { timeSpan.Milliseconds }ms");                        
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
                        parsedRecordCache.Add(trade);
                    }
                }
            }
            finally
            {
                parsedRecordCache.CompleteAdding();
            }
        }
    }
}