using System.Globalization;

namespace Library;

public static class NumberFormatHelper
{
    public static string ToCurrency(this double value)
    {
        var parts = value.ToString(CultureInfo.InvariantCulture).Split('.');
        var decimalPart = 0;
        if (parts.Length > 1)
        {
            decimalPart = parts[1].Length;
        }

        return value.ToString("C" + decimalPart);
    }
    public static string ToCurrency(this decimal value)
    {
        var decimalPart = GetDecimalPlaces(value);
        return ToCurrency(value, decimalPart);
    }

    public static string ToCurrency(this decimal value, int decimalPart)
    {
        return value.ToString("C" + decimalPart);
    }

    public static string ToCurrency(this int value, int decimalPart = 0)
    {
        return value.ToString("C" + decimalPart);
    }

    public static double CurrencyToDouble(this string value)
    {
        var ok = double.TryParse(value, NumberStyles.Currency, CultureInfo.CurrentCulture.NumberFormat, out var number);
        return ok ? number : 0;
    }

    public static decimal CurrencyToDecimal(this string value)
    {
        var ok = decimal.TryParse(value, NumberStyles.Currency, CultureInfo.CurrentCulture.NumberFormat, out var number);
        return ok ? number : 0;
    }

    public static string ToPercentage(this double value)
    {
        return $"{value}%";
    }

    public static string ToPercentage(this decimal value)
    {
        return $"{value}%";
    }

    public static string ToNumberFormat(this double value)
    {
        var decimalPart = GetDecimalPlaces(value.ToType<decimal>());
        return ToNumberFormat(value.ToType<decimal>(), decimalPart);
    }

    public static string ToNumberFormat(this decimal value)
    {
        var decimalPart = GetDecimalPlaces(value);
        return ToNumberFormat(value, decimalPart);
    }

    public static string ToNumberFormat(this decimal value, int decimalPart)
    {
        return value.ToString("N" + decimalPart);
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