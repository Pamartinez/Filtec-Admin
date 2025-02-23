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

    public class ExportServices : ExportBase, IExportServices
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
        
        protected void ExportIProducts(List<ExportSheet<IProduct>> exportConfiguration, string savePath)
        {
            Export(savePath, workbook => {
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
                                    worksheet.CreateCell(rowIndex, 3, "∞", cell => cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right);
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

    }
}
