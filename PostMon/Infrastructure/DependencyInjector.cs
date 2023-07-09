using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PostMon.Configuration;
using PostMon.Interfaces;
using PostMon.Mappers;
using PostMon.Models;
using PostMon.Processors;
using PostMon.Schemas;
using PostMon.Services;
using Serilog;
using Serilog.Core;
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

            services.AddSingleton<IObservableDataService>(new TradeFileDataService(postmonConfig.InboundFilePath));
            services.AddSingleton(new InputFileSchema(fieldDictionary));
            services.AddSingleton(getProcessor(new TradeMapper(new InputFileSchema(fieldDictionary)), postmonConfig));            
            services.AddSingleton<PostTradeMonitor>();

            return services;
        }

        private static IProcessor getProcessor(IMapper<TradeRecord> mapper, PostMonConfig postmonConfig) 
        {
            switch (postmonConfig.Processor)
            {
                case ProcessorType.Blocking:
                    return new BlockingProcessor(new TradeFileDataService(postmonConfig.InboundFilePath), mapper, postmonConfig);
                case ProcessorType.Disruptor:
                    return new DisruptorProcessor(new TradeFileDataService(postmonConfig.InboundFilePath), mapper, postmonConfig);
                default:
                    Log.Error("Processor type is not supported");
                    throw new NotSupportedException("Processor type is not supported");
            } 
        }
    }
}
