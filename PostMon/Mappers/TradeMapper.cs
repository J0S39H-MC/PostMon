using PostMon.Extensions;
using PostMon.Schemas;
using PostMon.Models;
using static PostMon.Extensions.MemoryExtensions;
using Serilog;
using PostMon.Interfaces;

namespace PostMon.Mappers
{
    public sealed class TradeMapper : Mapper<TradeRecord>, IMapper<TradeRecord>
    {
        private readonly Trade trade = new Trade();
        private readonly Dictionary<int, Action<Trade, string>> funcCache = new Dictionary<int, Action<Trade, string>>();
        private readonly InputFileSchema fileDefinition;
        private readonly IReadOnlyDictionary<int, FieldSchema> fieldMap;


        public TradeMapper(InputFileSchema fileDefinition)
        {
            this.fileDefinition = fileDefinition ?? throw new ArgumentNullException(nameof(fileDefinition));
            this.fieldMap = fileDefinition.FieldSchemaDictionary;
            // add validator here 
            // todo if one field fails then abort?
        }

        /// <summary>
        /// Attempt to map a message to a specified domain object. 
        /// It is possible that the message fails to map and returns a null object.
        /// Since this is a critical path exceptions are logged but not thrown. 
        /// The requirements gave us some safe assumptions but if the need arises we can abort if a bad mapping is detected.
        /// </summary>
        /// <param name="message"></param>
        /// <returns>TradeRecord or null</returns>
        public bool TryMap(string message, out TradeRecord tradeRecord)
        { 
            SpanSplitEnumerator<char> parsedString = message.AsSpan().Split(fileDefinition.Delimiter);          

            trade.Reset();

            tradeRecord = null;

            int index = 0;
            while (parsedString.MoveNext())
            {
                ReadOnlySpan<char> currentvalue = parsedString.Current;
                FieldSchema fieldSchema;

                try
                {
                    if (fieldMap.TryGetValue(index, out fieldSchema))
                    {
                        Action<Trade, string> fieldMappingMethod;
                        if (funcCache.TryGetValue(fieldSchema.FieldPosition, out fieldMappingMethod))
                            fieldMappingMethod(trade, currentvalue.ToString());
                        else
                        {
                            Action<Trade, string> propertySetter = TryGetPropertySetter<Trade>(fieldSchema.FieldName);
                            if (propertySetter != null)
                            {
                                propertySetter(trade, currentvalue.ToString());
                                funcCache.Add(fieldSchema.FieldPosition, propertySetter);
                            }
                            else
                            {
                                // log error don't throw exception in this critical hot path
                                // add try catch to handle parse failures
                                return false;
                            }
                        }
                    }
                    index++;
                }
                catch (Exception ex) when (ex is NotSupportedException || ex is FormatException) 
                {
                    Log.Error($"Exception occurred while trying to map message : {message}", ex);
                    return false;
                }               
            }

            tradeRecord = trade.getTradeRecord();
    
            return true;
        }
    }
}