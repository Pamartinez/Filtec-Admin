using ClosedXML.Excel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Models;
using Filtec.Services.Interface;
using Library;
using System.Text.RegularExpressions;

namespace Filtec.Formula.Calculator.Services;

public interface IExportServices
{
    void ExportAll();
    void ExportProduct();
    void ExportSupplier();
    void ExportMaterials();
    void ExportFormulas();
    void ExportFormulasSeparate();
}


internal class ExportServices(
    IUnitOfTypesService unitOfTypesServices,
    IFormulasService formulasService,
    IProductosService productosService,
    ISuppliersServices suppliersServices,
    IMaterialesService materialesService): ExportBase, IExportServices
{
    protected enum ExcelType
    {
        Formulas,
        Products,
        ProductsSupplier,
        Materials,
        MaterialsSupplier,
        Supplier
    }

    protected class ExportSheet<T> 
    {
        public string Name { get; set; }
        public List<T> Items { get; set; } = new();

    }

    private readonly SaveFileDialog saveFileDialog = new()
    {
        DefaultExt = "xlsx",
        Filter = "Excel|*.xlsx"
    };

    public void ExportAll()
    {
        var all = (ExcelType[])Enum.GetValues(typeof(ExcelType));
        CreateExcel(all);
    }

    public void ExportProduct()
    {
        CreateExcel(ExcelType.Products, ExcelType.ProductsSupplier);
    }
  
    public void ExportFormulas()
    {
        CreateExcel(ExcelType.Formulas);
    }

    public void ExportFormulasSeparate()
    {
        var folderBrowserDialog = new FolderBrowserDialog();
        if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var path = folderBrowserDialog.SelectedPath;
                var formulas = formulasService.GetListWithPrices(new List<Guid>());

                foreach (var formula in formulas)
                {
                    var validFileName = Regex.Replace(formula.Name, @"[<>:""/\\|?*\x00-\x1F]", "");

                    var savePath = Path.Combine(path, validFileName + ".xlsx");
                    Export(savePath, workbook =>
                    {
                        CreateWorkSheetForFormulas(formula, workbook);
                    });
                }


                MessageBox.Show(@"El archivo fue creado exitosamente.", Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(@"Un error a ocurrido tratando de crear el archivo." + Environment.NewLine + Environment.NewLine + exception.Message, Resources.Failed, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

    public void ExportSupplier()
    {
        CreateExcel(ExcelType.Supplier);
    }

    public void ExportMaterials()
    {
        CreateExcel(ExcelType.Materials, ExcelType.MaterialsSupplier);
    }

    private void CreateExcel(params ExcelType[] types)
    {
        var uniqueTypes = new HashSet<ExcelType>(types); // Remove duplicates automatically
        var order = uniqueTypes.Order();
        SaveDialog((savePath) =>
        {
            Export(savePath, workbook =>
            {
                foreach (var type in order)
                {
                    switch (type)
                    {
                        case ExcelType.Formulas:
                        {
                            var configuration = new ExportSheet<Models.Formula>
                            {
                                Items = formulasService.GetListWithPrices(new List<Guid>()),
                                Name = "Formulas"
                            };
                            CreateWorkSheetForIProducts(configuration, workbook);
                            break;
                        }
                        case ExcelType.Products:
                        {
                            var configuration = new ExportSheet<Product>
                            {
                                Items = productosService.GetListWithPrices(new List<Guid>()),
                                Name = "Productos"
                            };
                            CreateWorkSheetForIProducts(configuration, workbook);
                            break;
                        }
                        case ExcelType.ProductsSupplier:
                        {
                            var configuration = new ExportSheet<ProductSupplier>
                            {
                                Items = productosService.GetSuppliers(),
                                Name = "Productos Proveedores"
                            };
                            CreateWorkSheetForSupplierAndItems(configuration, workbook);
                            break;
                        }
                        case ExcelType.Materials:
                        {
                            var configuration = new ExportSheet<Material>
                            {
                                Items = materialesService.GetList(),
                                Name = "Materiales"
                            };

                            CreateWorkSheetForMaterials(configuration, workbook);
                            break;
                        }
                        case ExcelType.MaterialsSupplier:
                        {
                            var configuration = new ExportSheet<MaterialSupplier>
                            {
                                Items = materialesService.GetSuppliers(),
                                Name = "Materiales Proveedores"
                            };
                            CreateWorkSheetForSupplierAndItems(configuration, workbook);
                            break;
                        }
                        case ExcelType.Supplier:
                        {
                            var configuration = new ExportSheet<Supplier>
                            {
                                Items = suppliersServices.GetList(),
                                Name = "Proveedores"
                            };
                            CreateWorkSheetForSuppliers(configuration, workbook);
                            break;
                        }
                    }
                }
            });
        });
    }

    #region Formulas
    protected void CreateWorkSheetForFormulas(Models.Formula formula, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(formula.Name);
        var rowIndex = 1;
        worksheet.CreateCell(rowIndex, 1, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Unidad", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        rowIndex += 1;
        worksheet.CreateCell(rowIndex, 1, formula.Name);
        worksheet.CreateCell(rowIndex, 2, unitOfTypesServices.GetUnitOfSymbolDisplayName(formula.UnitOf, formula.UnitSymbol));
        worksheet.CreateCell(rowIndex, 3, formula.Amount);

        rowIndex += 2;
        worksheet.CreateCell(rowIndex, 2, "Materiales" , ActionHeader);
        rowIndex += 2;

        worksheet.CreateCell(rowIndex, 1, "Producto", ActionHeaderSecondHeader);
        worksheet.CreateCell(rowIndex, 2, "Cantidad", ActionHeaderSecondHeader);
        worksheet.CreateCell(rowIndex, 3, "Unidad", ActionHeaderSecondHeader);

        foreach (var row in formula.Materials)
        {
            rowIndex += 1;
            worksheet.CreateCell(rowIndex, 1, row.Name);
            worksheet.CreateCell(rowIndex, 2, row.Amount);
            worksheet.CreateCell(rowIndex, 3, unitOfTypesServices.GetUnitOfSymbolDisplayName(row.UnitOf, row.UnitSymbol));
        }

        AddStyleToSheet(worksheet);
    }
    #endregion
    
    #region IProducts
    protected void CreateWorkSheetForIProducts<TP>(ExportSheet<TP> configuration, XLWorkbook workbook) where TP: IProduct
    {
        var isProductos = typeof(TP) == typeof(Product);
        var worksheet = workbook.Worksheets.Add(configuration.Name);
        var rowIndex = 1;
        var starColumnt = isProductos ? 1 : 0;
        worksheet.CreateCell(rowIndex, 1, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Presentación", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Precio Unitario", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Precio Bruto", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Precio de venta", ActionHeader);
       
        if (isProductos)
        {
            worksheet.CreateCell(rowIndex, 6, "Proveedores", ActionHeader);
        }

        worksheet.SheetView.FreezeRows(1);

        foreach (var row in configuration.Items)
        {
            rowIndex += 1;
            var rowStart = rowIndex;

            worksheet.CreateCell(rowIndex, 1, row.Name);
            worksheet.CreateCell(rowIndex, 2, unitOfTypesServices.GetUnitOfSymbolDisplayName(row));

            worksheet.CreateCellCurrency(rowIndex, 3, row.UnitPrice, row.Round, ActionCurrency);
            worksheet.CreateCellCurrency(rowIndex, 4, row.GrossPrice, row.Round, ActionCurrency);
            worksheet.CreateCellCurrency(rowIndex, 5, row.SalePrice, row.Round, ActionCurrency);

            if (isProductos)
            {
                worksheet.CreateCell(rowIndex, 6, (row as Product).SupplierCount);
            }
          


            if (row.Discounts.Any())
            {
                rowIndex += 2;

                worksheet.CreateCell(rowIndex, 2, "Desde", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 3, "Hasta", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 4, "Descuento", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 5, "Precio", ActionHeaderSecondHeader);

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

                    worksheet.CreateCellPercentage(rowIndex, 4, discount.Discount.ToType<decimal>());
                    worksheet.CreateCellCurrency(rowIndex, 5, discount.Price, row.Round, ActionCurrency);
                }

                rowIndex += 1;
                worksheet.CreateCell(rowIndex, 1, " ");
                // Grouping the rows under "Vegetables" and collapsing them
                var start = rowIndex - row.Discounts.Count - 2;
                worksheet.Rows(start, rowIndex).Group();
                worksheet.Rows(start, rowIndex).Collapse();
            }
            
            // Apply a single border around the entire product block (product + discounts)
            var range = worksheet.Range(rowStart, 1, rowIndex, 5 + starColumnt);
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        }

        AddStyleToSheet(worksheet);
    }
    #endregion

    #region Suppliers
    private void CreateWorkSheetForSuppliers(ExportSheet<Supplier> exportConfiguration, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(exportConfiguration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Desde", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Hasta", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Dias de las Semana", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Descripción", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in exportConfiguration.Items)
        {
            rowIndex += 1;

            var selectedDays = row.DaysOfWeek.Split(',').Select(d => (DayOfWeek)Enum.Parse(typeof(DayOfWeek), d));

            var rowStart = rowIndex;
            worksheet.CreateCell(rowIndex, 1, row.Name, ActionTop);
            worksheet.CreateCell(rowIndex, 2, row.StartWorkingHours.FormatTimeSpan(), ActionTop);
            worksheet.CreateCell(rowIndex, 3, row.EndWorkingHours.FormatTimeSpan(), ActionTop);
            worksheet.CreateCell(rowIndex, 4, string.Join(',', selectedDays), ActionTop);
            worksheet.CreateCell(rowIndex, 5, row.Description, ActionTop);

            if (row.SupplierContact.Any())
            {
                rowIndex += 2;

                worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 3, "Email", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 4, "Teléfono", ActionHeaderSecondHeader);

                foreach (var supplierContact in row.SupplierContact)
                {
                    rowIndex += 1;
                    worksheet.CreateCell(rowIndex, 2, supplierContact.Name);
                    worksheet.CreateCell(rowIndex, 3, supplierContact.Email);
                    worksheet.CreateCell(rowIndex, 4, supplierContact.Phone);
               
                }

                rowIndex += 1;
                worksheet.CreateCell(rowIndex, 1, " ");
                // Grouping the rows under "Vegetables" and collapsing them
                var start = rowIndex - row.SupplierContact.Count - 2;
                worksheet.Rows(start, rowIndex).Group();
                worksheet.Rows(start, rowIndex).Collapse();
            }

            var rowFinal = rowIndex; // Final row after all discount rows

            // Apply a single border around the entire product block (product + discounts)
            var range = worksheet.Range(rowStart, 1, rowFinal, 4);
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        }

        AddStyleToSheet(worksheet);
    }

    private void CreateWorkSheetForSupplierAndItems<TS>(ExportSheet<TS> exportConfiguration, XLWorkbook workbook) where TS : ISupplier
    {
        var worksheet = workbook.Worksheets.Add(exportConfiguration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        var group = exportConfiguration.Items.GroupBy(p => p.LogicalId);
        foreach (var row in group)
        {
            rowIndex += 1;
            var rowStart = rowIndex;
            worksheet.CreateCell(rowIndex, 1, row.Key);
            worksheet.CreateCell(rowIndex, 2, row.Count());

            if (row.Any())
            {
                rowIndex += 2;
                worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeaderSecondHeader);

                foreach (var r in row)
                {
                    rowIndex += 1;
                    worksheet.CreateCell(rowIndex, 2, r.Name);
                }

                rowIndex += 1;
                worksheet.CreateCell(rowIndex, 1, " ");
                // Grouping the rows under "Vegetables" and collapsing them
                var start = rowIndex - row.Count() - 2;
                worksheet.Rows(start, rowIndex).Group();
                worksheet.Rows(start, rowIndex).Collapse();
            }

            // Apply a single border around the entire product block (product + discounts)
            var range = worksheet.Range(rowStart, 1, rowIndex, 2);
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        }

        AddStyleToSheet(worksheet);
    }
    #endregion

    #region Materials
    private void CreateWorkSheetForMaterials(ExportSheet<Material> exportConfiguration, XLWorkbook workbook)
    {
        var unitTypes = unitOfTypesServices.GetUnitTypes();

        var worksheet = workbook.Worksheets.Add(exportConfiguration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Presentación", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Precio de venta", ActionHeader);
        worksheet.CreateCell(rowIndex, 6, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in exportConfiguration.Items)
        {
            rowIndex += 1;
            worksheet.CreateCell(rowIndex, 1, row.LogicalId);
            worksheet.CreateCell(rowIndex, 2, row.Name);
            worksheet.CreateCell(rowIndex, 3, unitTypes.GetValueOrDefault(row.UnitOf));
            worksheet.CreateCell(rowIndex, 4, $"{row.Amount} {unitOfTypesServices.GetUnitOfSymbolDisplayName(row.UnitOf, row.UnitSymbol)}");
            worksheet.CreateCellCurrency(rowIndex, 5, row.Price, ActionCurrency);
            worksheet.CreateCell(rowIndex, 6, row.SupplierCount);
        }

        AddStyleToSheet(worksheet);
    }
    #endregion

    public void SaveDialog(Action<string> action)
    {
        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                action.Invoke(saveFileDialog.FileName);
                MessageBox.Show(@"El archivo fue creado exitosamente.", Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(@"Un error a ocurrido tratando de crear el archivo." + Environment.NewLine + Environment.NewLine + exception.Message, Resources.Failed, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}