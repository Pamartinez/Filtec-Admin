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
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(sheetName);
                var rowIndex = 1;

                worksheet.CreateCell(rowIndex, 1, Resources.Name);
                worksheet.CreateCell(rowIndex, 2, Resources.Presentation);
                worksheet.CreateCell(rowIndex, 3, Resources.UnitPrice);
                worksheet.CreateCell(rowIndex, 4, Resources.GrossPrice);
                worksheet.CreateCell(rowIndex, 5, Resources.SalePrice);
                worksheet.Range("A1:E1").SetAutoFilter();
                worksheet.SheetView.FreezeRows(1);

                foreach (var product in products)
                {
                    rowIndex += 1;

                    worksheet.CreateCell(rowIndex, 1, product.Name);
                    worksheet.CreateCell(rowIndex, 2, unitOfTypesServices.GetUnitOfSymbolDisplayName(product));

                    product.SetCalculatePrices();

                    worksheet.CreateCell(rowIndex, 3, product.UnitPrice.ToCurrency());
                    worksheet.CreateCell(rowIndex, 4, product.GrossPrice.ToCurrency());
                    worksheet.CreateCell(rowIndex, 5, product.SalePrice.ToCurrency());

                    if (product.Discounts.Any())
                    {
                        rowIndex += 1;

                        worksheet.CreateCell(rowIndex, 2, Resources.From);
                        worksheet.Cell(rowIndex, 2).Style.Font.Bold = true;
                        worksheet.CreateCell(rowIndex, 3, Resources.To);
                        worksheet.CreateCell(rowIndex, 4, Resources.Discount);
                        worksheet.CreateCell(rowIndex, 5, Resources.Price);

                        foreach (var discount in product.Discounts)
                        {
                            rowIndex += 1;
                            worksheet.CreateCell(rowIndex, 2, discount.From,cell =>  cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left);
                            worksheet.CreateCell(rowIndex, 3, discount.To == null ? "∞" : discount.To.ToString());
                            worksheet.CreateCell(rowIndex, 4, discount.Discount + "%");

                            var value = product.UnitPrice * (1 - discount.Discount / 100).ToRoundUp(product.Round);
                            worksheet.CreateCell(rowIndex, 5, value.ToCurrency());
                        }

                        // Grouping the rows under "Vegetables" and collapsing them
                        worksheet.Rows(rowIndex - product.Discounts.Count, rowIndex).Group();
                        worksheet.Rows(rowIndex - product.Discounts.Count, rowIndex).Collapse();
                    }
                }

                // Remove manual AutoFilter before creating a table
                var range = worksheet.RangeUsed(); // Detects the used range
                range.SetAutoFilter(false); // Disables existing AutoFilter

                // Apply Table Formatting
                var table = range.CreateTable(); // Converts range into a table
                table.Theme = XLTableTheme.TableStyleMedium9; // Apply a predefined Excel table style
                table.ShowAutoFilter = true; // Enable filtering in the table
                table.ShowRowStripes = true; // Enable alternating row colors for readability


                // Adjust column widths for better visibility
                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(savePath);
            }
        }

        private static void CreateCell(this IXLWorksheet worksheet, int row, int column, object value, Action<IXLCell> action = null)
        {
            var cell = worksheet.Cell(row, column);
            cell.Value = value;
            action?.Invoke(cell);
        }

        //public void Export2()
        //{
        //    using (var workbook = new XLWorkbook())
        //    using (var memoryStream = new MemoryStream())
        //    {
        //        var worksheet = workbook.Worksheets.Add("Sheet1");

        //        workbook.SaveAs(memoryStream);
        //        memoryStream.Seek(0, SeekOrigin.Begin);
        //    }
        //}
    }
}
