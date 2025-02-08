using ClosedXML.Excel;
using Library;
using Models;
using Prices.Calculation.Properties;
using Services;
using Services.Interface;
using System.Globalization;

namespace Prices.Calculation
{
    public class ExportConfiguration
    {
        public string SavePath { get; set; }
        public List<ExportSheet> Sheets { get; set; } = new();
    }

    public class ExportSheet
    {
        public string Name { get; set; }
        public List<IProduct> Items { get; set; } = new();
    }

    public static class ExportToExcelHelper
    {
        public static bool ExportProduct(ExportConfiguration exportConfiguration, IUnitOfTypesService unitOfTypesServices, out Exception exception)
        {
            try
            {
                var actionDiscount = new Action<IXLCell>(cell =>
                {
                    cell.Style.Font.Bold = true;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                });

                var actionHeader = new Action<IXLCell>(cell =>
                {
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Italic = true;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                });

                var actionCurrency = new Action<IXLCell>(cell => { cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; });

                using (var workbook = new XLWorkbook())
                {
                    foreach (var sheet in exportConfiguration.Sheets)
                    {
                        var worksheet = workbook.Worksheets.Add(sheet.Name);
                        var rowIndex = 1;
                        worksheet.CreateCell(rowIndex, 1, Resources.Name, actionHeader);
                        worksheet.CreateCell(rowIndex, 2, Resources.Presentation, actionHeader);
                        worksheet.CreateCell(rowIndex, 3, Resources.UnitPrice, actionHeader);
                        worksheet.CreateCell(rowIndex, 4, Resources.GrossPrice, actionHeader);
                        worksheet.CreateCell(rowIndex, 5, Resources.SalePrice, actionHeader);
                        worksheet.SheetView.FreezeRows(1);

                        foreach (var product in sheet.Items)
                        {
                            rowIndex += 1;
                            var productRowStart = rowIndex;

                            worksheet.CreateCell(rowIndex, 1, product.Name);
                            worksheet.CreateCell(rowIndex, 2, unitOfTypesServices.GetUnitOfSymbolDisplayName(product));

                            product.SetCalculatePrices();
                            worksheet.CreateCell(rowIndex, 3, product.UnitPrice.ToCurrency(), actionCurrency);
                            worksheet.CreateCell(rowIndex, 4, product.GrossPrice.ToCurrency(), actionCurrency);
                            worksheet.CreateCell(rowIndex, 5, product.SalePrice.ToCurrency(), actionCurrency);


                            if (product.Discounts.Any())
                            {
                                rowIndex += 2;

                                worksheet.CreateCell(rowIndex, 2, Resources.From, actionDiscount);
                                worksheet.CreateCell(rowIndex, 3, Resources.To, actionDiscount);
                                worksheet.CreateCell(rowIndex, 4, Resources.Discount, actionDiscount);
                                worksheet.CreateCell(rowIndex, 5, Resources.Price, actionDiscount);

                                foreach (var discount in product.Discounts)
                                {
                                    rowIndex += 1;
                                    worksheet.CreateCell(rowIndex, 2, discount.From);
                                    worksheet.CreateCell(rowIndex, 3, discount.To == null ? "∞" : discount.To.ToString(),
                                        discount.To == null ? cell => cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right : null);
                                    worksheet.CreateCellPercentage(rowIndex, 4, discount.Discount);

                                    discount.CalculatePriceDiscount(product);
                                    worksheet.CreateCell(rowIndex, 5, discount.Price.ToCurrency(), actionCurrency);
                                }

                                rowIndex += 1;
                                worksheet.CreateCell(rowIndex, 1, " ");
                                // Grouping the rows under "Vegetables" and collapsing them
                                var start = rowIndex - product.Discounts.Count - 2;
                                worksheet.Rows(start, rowIndex).Group();
                                worksheet.Rows(start, rowIndex).Collapse();
                            }

                            var productRowFinal = rowIndex; // Final row after all discount rows

                            // Apply a single border around the entire product block (product + discounts)
                            var productAndDiscountsRange = worksheet.Range(productRowStart, 1, productRowFinal, 5);
                            productAndDiscountsRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
                        }

                        // Remove manual AutoFilter before creating a table
                        var range = worksheet.RangeUsed(); // Detects the used range
                        range.SetAutoFilter(false); // Disables existing AutoFilter

                        // Apply Table Formatting
                        var table = range.CreateTable(); // Converts range into a table
                        table.Theme = XLTableTheme.TableStyleMedium9; // Apply a predefined Excel table style
                        table.ShowAutoFilter = true; // Enable filtering in the table
                        table.ShowRowStripes = true; // Enable alternating row colors for readability

                        // Set outline summary row above the detail rows
                        worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;
                        // worksheet.Outline.SummaryHLocation = XLOutlineSummaryHLocation.Right;

                        // Adjust column widths for better visibility
                        worksheet.Columns().AdjustToContents();

                    }
                    
                    workbook.SaveAs(exportConfiguration.SavePath);
                    exception = null;
                    return true;
                }
            }
            catch (Exception e)
            {
                exception = e;
                return false;
            }
        }

        private static void CreateCell(this IXLWorksheet worksheet, int row, int column, string value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }

        private static void CreateCell(this IXLWorksheet worksheet, int row, int column, int value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }

        private static void CreateCellPercentage(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            var decimalPlaces = GetDecimalPlaces(value);
            cell.Value = value / 100;  // Convert 1% to 0.01
            cell.Style.NumberFormat.Format = $"0.{new string('0', decimalPlaces)}%";  // Apply percentage format
            action?.Invoke(cell);
        }

        private static void CreateCellCurrency(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
        {
            //var currencyFormat = GetCurrencyFormat();
            var cell = worksheet.Cell(row, column);
            cell.Value = value.ToCurrency();
            //cell.Style.NumberFormat.Format = currencyFormat;
            action?.Invoke(cell);
        }

        private static string GetCurrencyFormat()
        {
            CultureInfo culture = Thread.CurrentThread.CurrentCulture;
            NumberFormatInfo numberFormat = culture.NumberFormat;

            // Get currency symbol
            string currencySymbol = numberFormat.CurrencySymbol;

            // Determine decimal places dynamically
            int decimalPlaces = numberFormat.CurrencyDecimalDigits;
            string decimalPattern = new string('0', decimalPlaces);

            return $"{currencySymbol}#,##0.{decimalPattern}";
        }


        private static int GetDecimalPlaces(decimal value)
        {
            string valueStr = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (valueStr.Contains("."))
                return valueStr.Split('.')[1].Length; // Count digits after decimal point
            return 0; // No decimal places
        }
    }
}
