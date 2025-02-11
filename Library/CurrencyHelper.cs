using System.Globalization;

namespace Library
{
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
            return value.ToString("C" + decimalPart);
        }

        public static string ToCurrency(this int value)
        {
            return value.ToString("C");
        }

        public static double CurrencyToDouble(this object value)
        {
            double number;
            var ok = double.TryParse(value.ToString(), NumberStyles.Currency, CultureInfo.CurrentCulture.NumberFormat, out number);
            return ok ? number : 0;
        }
        public static decimal CurrencyToDecimal(this object value)
        {
            decimal number;
            var ok = decimal.TryParse(value.ToString(), NumberStyles.Currency, CultureInfo.CurrentCulture.NumberFormat, out number);
            return ok ? number : 0;
        }

        public static decimal CurrencyToInterger(this object value)
        {
            int number;
            var ok = int.TryParse(value.ToString(), NumberStyles.Currency, CultureInfo.CurrentCulture.NumberFormat, out number);
            return ok ? number : 0;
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
}