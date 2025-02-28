using System.Globalization;

namespace Library;

public static class CurrencyHelper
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
    private static int GetDecimalPlaces(decimal value)
    {
        var valueStr = value.ToString(CultureInfo.InvariantCulture);
        if (valueStr.Contains("."))
            return valueStr.Split('.')[1].Length; // Count digits after decimal point
        return 0; // No decimal places
    }
}