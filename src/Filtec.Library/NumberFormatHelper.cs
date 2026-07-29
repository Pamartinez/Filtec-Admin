using System.Globalization;

namespace Filtec.Library;

public static class NumberFormatHelper
{
    public static string ToCurrency(this double value, CultureInfo? culture = null)
    {
        var parts = value.ToString(CultureInfo.InvariantCulture).Split('.');
        var decimalPart = parts.Length > 1 ? parts[1].Length : 0;
        return value.ToString("C" + decimalPart, culture);
    }

    public static string ToCurrency(this decimal value, CultureInfo? culture = null)
    {
        var decimalPart = GetDecimalPlaces(value);
        return value.ToString("C" + decimalPart, culture);
    }

    public static string ToCurrency(this decimal value, int decimalPart, CultureInfo? culture = null)
    {
        return value.ToString("C" + decimalPart, culture);
    }

    public static string ToCurrency(this int value, int decimalPart = 0, CultureInfo? culture = null)
    {
        return value.ToString("C" + decimalPart, culture);
    }

    public static string ToNumberFormat(this double value)
    {
        var decimalPart = GetDecimalPlaces((decimal)value);
        return ToNumberFormat((decimal)value, decimalPart);
    }

    public static string ToNumberFormat(this decimal value)
    {
        var decimalPart = GetDecimalPlaces(value);
        return ToNumberFormat(value, decimalPart);
    }

    public static string ToNumberFormat(this decimal value, int decimalPart)
    {
        var decimalPart1 = GetDecimalPlaces(value);
        var newDecimalPart = Math.Min(decimalPart, decimalPart1);
        return value.ToString("N" + newDecimalPart);
    }

    public static string ToNumberFormat(this int value, int decimalPart = 0)
    {
        return value.ToString("N" + decimalPart);
    }

    private static int GetDecimalPlaces(decimal value)
    {
        var valueStr = value.ToString(CultureInfo.InvariantCulture);
        if (valueStr.Contains("."))
            return valueStr.Split('.')[1].Length; // Count digits after decimal point
        return 0; // No decimal places
    }

    public static double ToDouble(this string value)
    {
        var ok = double.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture.NumberFormat, out var number);
        return ok ? number : 0;
    }

    public static decimal ToDecimal(this string value)
    {
        var ok = decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture.NumberFormat, out var number);
        return ok ? number : 0;
    }

    public static int ToInt(this string value)
    {
        var ok = int.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture.NumberFormat, out var number);
        return ok ? number : 0;
    }
}