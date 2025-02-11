using ClosedXML.Excel;
using System.Globalization;

namespace Prices.Calculation.Services.Export
{
    public static class ExportToExcelHelper
    {
        public static void CreateCell(this IXLWorksheet worksheet, int row, int column, string value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }

        public static void CreateCell(this IXLWorksheet worksheet, int row, int column, int value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }

        public static void CreateCellCurrency(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
        {
            var decimalPlaces = GetDecimalPlaces(value);
            worksheet.CreateCellCurrency(row, column, value, decimalPlaces, action);
        }

        public static void CreateCellCurrency(this IXLWorksheet worksheet, int row, int column, decimal value, int numberOfDecimals, Action<IXLCell> action = null)
        {
            var currencySymbol = Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol;

            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            var format = "#,##" + (numberOfDecimals == 0 ? "0" : $"0.{new string('0', numberOfDecimals)} ");
            cell.Style.NumberFormat.Format = $"\"{currencySymbol}\"{format}"  ;  // Apply percentage format
            action?.Invoke(cell);
        }

        public static void CreateCellPercentage(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
        {
            var decimalPlaces = GetDecimalPlaces(value);
            worksheet.CreateCellPercentage(row, column, value, decimalPlaces, action);
        }

        public static void CreateCellPercentage(this IXLWorksheet worksheet, int row, int column, decimal value, int numberOfDecimals, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value / 100;  // Convert 1% to 0.01
            cell.Style.NumberFormat.Format = numberOfDecimals == 0 ? "0%" : $"0.{new string('0', numberOfDecimals)}%";  // Apply percentage format
            action?.Invoke(cell);
        }

        private static int GetDecimalPlaces(decimal value)
        {
            string valueStr = value.ToString(CultureInfo.InvariantCulture);
            if (valueStr.Contains("."))
                return valueStr.Split('.')[1].Length; // Count digits after decimal point
            return 0; // No decimal places
        }
    }
}
