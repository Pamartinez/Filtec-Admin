using ClosedXML.Excel;
using Library;
using Models;
using Prices.Calculation.Properties;
using Services;
using Services.Interface;

namespace Prices.Calculation
{
    public static class ExportToExcelHelper
    {
        public static void ExportProduct(string savePath,List<IProduct> products, IUnitOfTypesService unitOfTypesServices , string sheetName = "Sheet1")
        {
            var actionDiscount = new Action<IXLCell>(cell =>
            {
                cell.Style.Font.Bold = true;
            });

            var actionHeader = new Action<IXLCell>(cell =>
            {
                cell.Style.Font.Bold = true;
                cell.Style.Font.Italic = true;
            });

            var actionNumber = new Action<IXLCell>(cell =>
            {
                //cell.SetDataType(XLDataType.Number);
            });

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(sheetName);
                var rowIndex = 1;
                worksheet.CreateCell(rowIndex, 1, Resources.Name, actionHeader);
                worksheet.CreateCell(rowIndex, 2, Resources.Presentation, actionHeader);
                worksheet.CreateCell(rowIndex, 3, Resources.UnitPrice, actionHeader);
                worksheet.CreateCell(rowIndex, 4, Resources.GrossPrice, actionHeader);
                worksheet.CreateCell(rowIndex, 5, Resources.SalePrice, actionHeader);
                worksheet.SheetView.FreezeRows(1);

                foreach (var product in products)
                {
                    rowIndex += 1;
                    var productRowStart = rowIndex;

                    worksheet.CreateCell(rowIndex, 1, product.Name);
                    worksheet.CreateCell(rowIndex, 2, unitOfTypesServices.GetUnitOfSymbolDisplayName(product));

                    product.SetCalculatePrices();
                    worksheet.CreateCell(rowIndex, 3, product.UnitPrice.ToCurrency());
                    worksheet.CreateCell(rowIndex, 4, product.GrossPrice.ToCurrency());
                    worksheet.CreateCell(rowIndex, 5, product.SalePrice.ToCurrency());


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
                            worksheet.CreateCell(rowIndex, 3, discount.To == null ? "∞" : discount.To.ToString());
                            worksheet.CreateCell(rowIndex, 4, discount.Discount + "%");

                            discount.CalculatePriceDiscount(product);
                            worksheet.CreateCell(rowIndex, 5, discount.Price.ToCurrency());
                        }

                        rowIndex += 1;
                        worksheet.CreateCell(rowIndex, 1, " ");
                        // Grouping the rows under "Vegetables" and collapsing them
                        var start = rowIndex - product.Discounts.Count - 2;
                        worksheet.Rows(start, rowIndex ).Group();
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
                workbook.SaveAs(savePath);
            }
        }

        private static void CreateCell(this IXLWorksheet worksheet, int row, int column, string value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }

        private static void CreateCell(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }
    }
}
