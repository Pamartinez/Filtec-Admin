using ClosedXML.Excel;
using Library;
using Prices.Calculation.Models;
using Prices.Calculation.Properties;
using Services.Interface;

namespace Prices.Calculation.Services.Export
{
    public interface IExportServices
    {
        void ExportFormulas();
    }

    public class ExportServices : IExportServices
    {
        protected class ExportSheet<T>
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

        protected Action<IXLCell> ActionHeaderSecondHeader = cell =>
        {
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        };

        protected Action<IXLCell> ActionHeader = cell =>
        {
            cell.Style.Font.Bold = true;
            cell.Style.Font.Italic = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        };


        protected Action<IXLCell> ActionCurrency = cell => { cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; };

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
            Export(savePath, workbook => { CreateWorkSheetForProducts(exportConfiguration, workbook); });
        }

        protected void CreateWorkSheetForProducts(List<ExportSheet<IProduct>> exportConfiguration, XLWorkbook workbook)
        {
            foreach (var sheet in exportConfiguration)
            {
                var worksheet = workbook.Worksheets.Add(sheet.Name);
                var rowIndex = 1;
                worksheet.CreateCell(rowIndex, 1, Resources.Name, ActionHeader);
                worksheet.CreateCell(rowIndex, 2, Resources.Presentation, ActionHeader);
                worksheet.CreateCell(rowIndex, 3, Resources.UnitPrice, ActionHeader);
                worksheet.CreateCell(rowIndex, 4, Resources.GrossPrice, ActionHeader);
                worksheet.CreateCell(rowIndex, 5, Resources.SalePrice, ActionHeader);
                worksheet.SheetView.FreezeRows(1);

                foreach (var row in sheet.Items)
                {
                    rowIndex += 1;
                    var rowStart = rowIndex;

                    worksheet.CreateCell(rowIndex, 1, row.Name);
                    worksheet.CreateCell(rowIndex, 2, _unitOfTypesServices.GetUnitOfSymbolDisplayName(row));

                    worksheet.CreateCellCurrency(rowIndex, 3, row.UnitPrice, row.Round, ActionCurrency);
                    worksheet.CreateCellCurrency(rowIndex, 4, row.GrossPrice, row.Round, ActionCurrency);
                    worksheet.CreateCellCurrency(rowIndex, 5, row.SalePrice, row.Round, ActionCurrency);


                    if (row.Discounts.Any())
                    {
                        rowIndex += 2;

                        worksheet.CreateCell(rowIndex, 2, Resources.From, ActionHeaderSecondHeader);
                        worksheet.CreateCell(rowIndex, 3, Resources.To, ActionHeaderSecondHeader);
                        worksheet.CreateCell(rowIndex, 4, Resources.Discount, ActionHeaderSecondHeader);
                        worksheet.CreateCell(rowIndex, 5, Resources.Price, ActionHeaderSecondHeader);

                        foreach (var discount in row.Discounts)
                        {
                            rowIndex += 1;
                            worksheet.CreateCell(rowIndex, 2, discount.From);
                            if (discount.To == null)
                            {
                                worksheet.CreateCell(rowIndex, 3, "∞", cell => cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right );
                            }
                            else
                            {
                                worksheet.CreateCell(rowIndex, 3, discount.To.Value);
                            }

                            worksheet.CreateCellPercentage(rowIndex, 4, discount.Discount);
                            worksheet.CreateCellCurrency(rowIndex, 5, discount.Price, row.Round, ActionCurrency);
                        }

                        rowIndex += 1;
                        worksheet.CreateCell(rowIndex, 1, " ");
                        // Grouping the rows under "Vegetables" and collapsing them
                        var start = rowIndex - row.Discounts.Count - 2;
                        worksheet.Rows(start, rowIndex).Group();
                        worksheet.Rows(start, rowIndex).Collapse();
                    }

                    var rowFinal = rowIndex; // Final row after all discount rows

                    // Apply a single border around the entire product block (product + discounts)
                    var range = worksheet.Range(rowStart, 1, rowFinal, 5);
                    range.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
                }

                AddStyleToSheet(worksheet);
            }
        }

        protected void AddStyleToSheet(IXLWorksheet worksheet)
        {
            // Remove manual AutoFilter before creating a table
            var range = worksheet.RangeUsed(); // Detects the used range
            range.SetAutoFilter(false); // Disables existing AutoFilter

            // Apply Table Formatting
            var table = range.CreateTable(); // Converts range into a table
            table.Theme = XLTableTheme.TableStyleMedium9; // Apply a predefined Excel table style
            table.ShowAutoFilter = false; // Enable filtering in the table
            table.ShowRowStripes = true; // Enable alternating row colors for readability

            // Set outline summary row above the detail rows
            worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;
            // worksheet.Outline.SummaryHLocation = XLOutlineSummaryHLocation.Right;

            // Adjust column widths for better visibility
            worksheet.Columns().AdjustToContents();
        }

        protected void Export(string savePath, Action<XLWorkbook> action)
        {
            using (var workbook = new XLWorkbook())
            {
                action.Invoke(workbook);
                workbook.SaveAs(savePath);
            }
        }
    }
}
