using PostMon.Models;
using System.Collections.Immutable;

namespace PostMon.Schemas
{
    public sealed class InputFileSchema
    {
        private readonly ImmutableDictionary<int, FieldSchema> fieldSchemaDictionary;

        public InputFileSchema()
        {
            fieldSchemaDictionary = ImmutableDictionary.CreateRange(new KeyValuePair<int, FieldSchema>[]
            {
                KeyValuePair.Create(0, new FieldSchema(0, nameof(Trade.TimeStamp), typeof(ulong))),
                KeyValuePair.Create(1, new FieldSchema(1, nameof(Trade.Symbol), typeof(string))),
                KeyValuePair.Create(2, new FieldSchema(2, nameof(Trade.Quantity), typeof(uint))),
                KeyValuePair.Create(3, new FieldSchema(3, nameof(Trade.Price), typeof(uint)))

            });           
        }               

        public InputFileSchema(ImmutableDictionary<int, FieldSchema> fieldSchemaDictionary)
        {
            if (fieldSchemaDictionary == null)
                throw new ArgumentNullException(nameof(fieldSchemaDictionary));

            this.fieldSchemaDictionary = fieldSchemaDictionary;            
        }


        // Defines the structure of the file independent of the processing/parser logic.
        // if the file structure changes i can update the structure here without touching any of the parser logic.
        // the file definition is tied to the poco model. 
        // changing of the file is isolated from the parsing of the file.
        public IReadOnlyDictionary<int, FieldSchema> FieldSchemaDictionary => fieldSchemaDictionary;

        public char Delimiter { get => ','; }
    }
}
