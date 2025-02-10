using ClosedXML.Excel;
using Library;
using Models;
using Prices.Calculation.Properties;
using Services;
using Services.Interface;

namespace Prices.Calculation.Services.Export
{
    public interface IExportServices
    {
        void ExportFormulas();
    }

    public class ExportServices : IExportServices
    {
        public class ExportSheet<T>
        {
            public string Name { get; set; }
            public List<T> Items { get; set; } = new();
        }

        private readonly SaveFileDialog saveFileDialog = new();
        private readonly IUnitOfTypesService _unitOfTypesServices;
        private readonly IFormulasService _formulasService;

        public ExportServices(IUnitOfTypesService unitOfTypesServices, IFormulasService formulasService)
        {
            _unitOfTypesServices = unitOfTypesServices;
            _formulasService = formulasService;
            saveFileDialog.DefaultExt = "xlsx";
            saveFileDialog.Filter = "Excel|*.xlsx";
        }

        public void ExportFormulas()
        {
            SaveDialog((savePath) =>
            {
                var configuration = new List<ExportSheet<IProduct>>
                {
                    new()
                    {
                        Items = _formulasService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                        Name = "Formulas"
                    }
                };
                ExportIProducts(configuration, savePath);
            });

        }

        public void SaveDialog(Action<string> action)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    action.Invoke(saveFileDialog.FileName);
                    MessageBox.Show(Resources.ExportSuccess, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(Resources.ErrorExcel + Environment.NewLine + Environment.NewLine + exception.Message, Resources.Failed, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected void ExportIProducts(List<ExportSheet<IProduct>> exportConfiguration, string savePath)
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
            Export(savePath, workbook =>
            {
                foreach (var sheet in exportConfiguration)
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
                        worksheet.CreateCell(rowIndex, 2, _unitOfTypesServices.GetUnitOfSymbolDisplayName(product));

                        product.SetCalculatePrices();
                        worksheet.CreateCellCurrency(rowIndex, 3, product.UnitPrice, actionCurrency);
                        worksheet.CreateCellCurrency(rowIndex, 4, product.GrossPrice, actionCurrency);
                        worksheet.CreateCellCurrency(rowIndex, 5, product.SalePrice, actionCurrency);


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
                                worksheet.CreateCellCurrency(rowIndex, 5, discount.Price, actionCurrency);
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

                    AddStyleToSheet(worksheet);
                }
            });
        }

        private void AddStyleToSheet(IXLWorksheet worksheet)
        {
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

        private void Export(string savePath, Action<XLWorkbook> action)
        {
            using (var workbook = new XLWorkbook())
            {
                action.Invoke(workbook);
                workbook.SaveAs(savePath);
            }
        }
    }
}
