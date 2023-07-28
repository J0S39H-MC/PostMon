using PostMon.Interfaces;
using PostMon.Models;
using PostMon.Schemas;
using Serilog;

namespace PostMon.Mappers
{
    public class SimpleMapper : IMapper<TradeRecord>
    {
        private readonly IReadOnlyDictionary<int, FieldSchema> fieldMap;        

        public SimpleMapper(InputFileSchema fileDefinition)
        {
            this.fieldMap = fileDefinition.FieldSchemaDictionary;
        }

        public SimpleMapper()
        {            
        }

        // simple mapper is very naive, the file definition is tightly coupled to the mapping logic.
        // if there any change to the field this class has to be modified and recompiled which is not a good thing since out design should anticipate possible changes to the file schema.
        public TradeRecord TryMap(string message)
        {          
            try
            {
                string[] parsedString = message.Split(',');    
                ulong timestamp = ulong.Parse(parsedString[0]);
                string symbol = parsedString[1];
                uint qty = uint.Parse(parsedString[2]);
                uint price = uint.Parse(parsedString[3]);

                return new TradeRecord(timestamp, symbol, qty, price);
            }
            catch (Exception e)
            {
                Log.Error($"Exception occurred while trying to map message : {message}", e);                
                return null;
            }
        }

        public bool TryMap(string message, out TradeRecord value)
        {
            value = TryMap(message);

            return value != null;
        }        
    }
}