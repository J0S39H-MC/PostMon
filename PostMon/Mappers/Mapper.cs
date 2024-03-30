using System.Linq.Expressions;
using System.Reflection;


namespace PostMon.Mappers
{
    /// <summary>
    ///  This implementation uses expression trees to create the trade object
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class Mapper<T>
    {
        protected Action<V, string> TryGetPropertySetter<V>(string propertyName)            
        {
            if (string.IsNullOrEmpty(propertyName)) return null;

            // reflective 
            PropertyInfo property = typeof(V).GetProperty(propertyName);

            ParameterExpression targetObjectExp = Expression.Parameter(typeof(V), "target");
            ParameterExpression valueExpParam = Expression.Parameter(typeof(string), "value");

            MemberExpression propertyExp = Expression.Property(targetObjectExp, property);

            Expression convertedValueExp = Expression.Convert(valueExpParam, property.PropertyType, ConvertToType(propertyExp, Type.GetTypeCode(property.PropertyType)));

            Delegate @delegate = Expression.Lambda(Expression.Call(Expression.Convert(targetObjectExp, typeof(V)), property.SetMethod, convertedValueExp), targetObjectExp, valueExpParam).Compile();

            return (Action<V, string>)@delegate;
        }

        private static MethodInfo ConvertToType(MemberExpression propertyExpression, TypeCode typeCode)
        {
            string conversionMethod = nameof(Convert.ToString);
            switch (typeCode)
            {
                case TypeCode.Int16:
                    conversionMethod = nameof(Convert.ToInt16);
                    break;
                case TypeCode.UInt32:
                    conversionMethod = nameof(Convert.ToUInt32);
                    break;
                case TypeCode.Int32:
                    conversionMethod = nameof(Convert.ToInt32);
                    break;
                case TypeCode.Int64:
                    conversionMethod = nameof(Convert.ToInt64);
                    break;
                case TypeCode.UInt64:
                    conversionMethod = nameof(Convert.ToUInt64);
                    break;
                case TypeCode.Single:
                    conversionMethod = nameof(Convert.ToSingle);
                    break;
                case TypeCode.Byte:
                    conversionMethod = nameof(Convert.ToByte);
                    break;
                case TypeCode.String:
                    conversionMethod = nameof(Convert.ToString);
                    break;
                default:
                    throw new NotSupportedException($"{ typeCode } not supported");                    
            }

            MethodInfo changeTypeMethod = typeof(Convert).GetMethod(conversionMethod, new Type[] { typeof(string) });

            return changeTypeMethod;
        }
    }
}
