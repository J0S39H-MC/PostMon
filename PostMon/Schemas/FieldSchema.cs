
using PostMon.Extensions;

namespace PostMon.Schemas
{
    public sealed class FieldSchema
    {        
        private string type;
        public FieldSchema() { }

        public FieldSchema(string fieldName, Type fieldType)
        {            
            FieldName = fieldName;
            FieldType = fieldType;
        }

        public FieldSchema(int fieldPosition, string fieldName, Type fieldType)
        {
            FieldPosition = fieldPosition;
            FieldName = fieldName;
            FieldType = fieldType;
        }

        public int FieldPosition { get;  set; }

        public string FieldName { get;  set; }

        public string Type
        {
            get { return type; }
            set
            {
                type = value;
                FieldType = PostMonTypeExtensions.GetTypeFromSimpleName(type);
            }
        }

        public Type FieldType { get; private set; }
    }
}
