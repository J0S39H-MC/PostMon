using PostMon.CloudServices;
using PostMon.Configuration;
using PostMon.EventHandlers;
using PostMon.Interfaces;
using PostMon.Mappers;
using PostMon.Models;
using PostMon.Services;
using System.Collections.Concurrent;
using System;
using System.Threading.Channels;
using System.Diagnostics;

namespace PostMon.Processors
{
    internal class ChannelBasedProcessor : IProcessor
    {
        public bool IsComplete { get; private set; }


        private readonly IMapper<TradeRecord> tradeMapper;
        private readonly TradeFileDataService fileDataService;
        private readonly TradeRecordEventHandler eventHandler;
        private readonly PostMonConfig config;
        private readonly IStoreManager cloudStorageManager;
        private readonly FileWriter fileWriter;

        private Channel<string> rawMessageChannel;
        private Channel<TradeRecord> channel;

        public ChannelBasedProcessor(TradeFileDataService dataService, IMapper<TradeRecord> mapper, PostMonConfig postMonConfig, IStoreManager storeManager)
        {
            if (dataService is null)
                throw new ArgumentNullException(nameof(dataService));

            fileDataService = dataService as TradeFileDataService;
            tradeMapper = mapper;
            config = postMonConfig;
            cloudStorageManager = storeManager;
            channel = Channel.CreateBounded<TradeRecord>(new BoundedChannelOptions(postMonConfig.CacheSize));
            rawMessageChannel = Channel.CreateBounded<string>(new BoundedChannelOptions(postMonConfig.CacheSize));



            unparsedRecordCache = new BlockingCollection<string>(new ConcurrentQueue<string>(), postMonConfig.CacheSize);
            parsedRecordCache = new BlockingCollection<TradeRecord>(new ConcurrentQueue<TradeRecord>(), postMonConfig.CacheSize);
            summaryRecordCache = new BlockingCollection<TradeSummaryRecord>();
            eventHandler = new TradeRecordEventHandler();
            fileWriter = new FileWriter(config);
        }


        public void Shutdown()
        {
            throw new NotImplementedException();
        }

        public void Start()
        {
            // write to channel 
            var readerTask = Task.Factory.StartNew(() =>
            {

                foreach (var message in fileDataService.StreamTradeData())
                {
                    rawMessageChannel.Writer.WriteAsync(message);
                }



            }, TaskCreationOptions.LongRunning);

            var parserTask = Task.Factory.StartNew(() => 
            {
                ValueTask<string> rawMessageTask = rawMessageChannel.Reader.ReadAsync();

                rawMessageTask.Result;

            }, TaskCreationOptions.None);


            // dequeue from channel 

            throw new NotImplementedException();
        }
    }
}
