using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PostMon.CloudServices;
using PostMon.Configuration;
using PostMon.Interfaces;
using PostMon.Mappers;
using PostMon.Models;
using PostMon.Processors;
using PostMon.Schemas;
using PostMon.Services;
using Serilog;
using System.Collections.Immutable;

namespace PostMon.Infrastructure
{
    public static class DependencyInjector
    {
        public static IServiceCollection InjectCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            PostMonConfig postmonConfig = new PostMonConfig();
            configuration.GetSection("PostMon").Bind(postmonConfig);
            postmonConfig.Validate();

            int position = -1;
            List<FieldSchema> fieldSchemas = new();                        
            configuration.GetSection("FileSchema").Bind(fieldSchemas);
            ImmutableDictionary<int, FieldSchema> fieldDictionary = fieldSchemas.ToImmutableDictionary(key => ++position, value => { value.FieldPosition = position; return value; });

            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();

            services.AddSingleton(new TradeFileDataService(postmonConfig.InboundFilePath));
            services.AddSingleton(new InputFileSchema(fieldDictionary));
            services.AddSingleton(getProcessor(new TradeMapper(new InputFileSchema(fieldDictionary)), postmonConfig, new AWSStoreManager(new AmazonS3Client())));
            services.AddSingleton<PostTradeMonitor>();
            
            return services;
        }

        private static IProcessor getProcessor(IMapper<TradeRecord> mapper, PostMonConfig postmonConfig, IStoreManager cloudStorageManager) 
        {
            switch (postmonConfig.Processor)
            {
                case ProcessorType.Blocking:
                    return new BlockingProcessor(new TradeFileDataService(postmonConfig.InboundFilePath), mapper, postmonConfig, cloudStorageManager);
                case ProcessorType.Disruptor:
                    return new DisruptorProcessor(new TradeFileDataService(postmonConfig.InboundFilePath), mapper, postmonConfig, cloudStorageManager);
                case ProcessorType.Channel:
                    return new ChannelBasedProcessor(new TradeFileDataService(postmonConfig.InboundFilePath), mapper, postmonConfig, cloudStorageManager);
                default:
                    Log.Error("Processor type is not supported");
                    throw new NotSupportedException("Processor type is not supported");
            }
        }
    }
}
