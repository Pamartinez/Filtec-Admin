using System.ComponentModel;
using System.Text.Json.Nodes;

namespace Filtec.Library;

public static class CommonUtils
{
    public static T ToType<T>(this JsonNode? value)
    {
        try
        {
            return value is not null ? value.GetValue<T>() : default;
        }
        catch (Exception)
        {
            return default;
        }
    }

    public static T ToType<T>(this object value)
    {
        try
        {
            if (value == null)
            {
                return default;
            }
            else
            {
                return (Convert.IsDBNull(value) ? default : (T) ChangeType(value, typeof(T)));
            }
        }
        catch (Exception)
        {
            return default;
        }
    }

    internal static object ChangeType(object value, Type conversionType)
    {
        if (conversionType == null)
        {
            throw new ArgumentNullException(nameof(conversionType));
        }

        if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition() == typeof(Nullable<>))
        {
            if (value == null)
            {
                return null;
            }

            conversionType = new NullableConverter(conversionType).UnderlyingType;
        }

        return Convert.ChangeType(value, conversionType);
    }

}
