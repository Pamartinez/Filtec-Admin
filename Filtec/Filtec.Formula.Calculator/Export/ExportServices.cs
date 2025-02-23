using ClosedXML.Excel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Models;
using Filtec.Services.Interface;
using Library;
using Prices.Calculation.Models;
using Prices.Calculation.Models.BaseItems;
using Services.Interface;

namespace Filtec.Formula.Calculator.Export;

public interface IExportServices
{
    void ExportAll();
    void ExportProduct();
    void ExportSupplier();
    void ExportMaterials();
    void ExportFormulas();
}


internal class ExportServices(
    IUnitOfTypesService unitOfTypesServices,
    IFormulasService formulasService,
    IProductosService productosService,
    ISuppliersServices suppliersServices,
    IMaterialsWithSuppliersServices materialsWithSuppliersServices): ExportBase, IExportServices
{
    protected enum ExcelType
    {
        Formulas = 1,
        Productos = 2,
        Materiales = 3,
        MaterialesProveedores = 4,
        Proveedores = 5
    }

    protected interface IExportSheet<T>
    {
        string Name { get; set; }
        List<T> Items { get; set; }
        ExcelType ExcelType { get; set; }
    }
    protected class ExportSheet<T> : IExportSheet<T>
    {
        public string Name { get; set; }
        public List<T> Items { get; set; } = new();
        public ExcelType ExcelType { get; set; }

    }

    private readonly SaveFileDialog saveFileDialog = new()
    {
        DefaultExt = "xlsx",
        Filter = "Excel|*.xlsx"
    };

    public void ExportAll()
    {
        //SaveDialog((savePath) =>
        //{
        //    var configuration = new List<IExportSheet>
        //    {
        //        new ExportSheet<Prices.Calculation.Models.Formula>
        //        {
        //            Items = formulasService.GetListWithPrices(new List<Guid>()).ToList(),
        //            Name = "Formulas",
        //            ExcelType = ExcelType.Formulas
        //        },
        //        new ExportSheet<Product>
        //        {
        //            Items = productosService.GetListWithPrices(new List<Guid>()).ToList(),
        //            Name = "Productos",
        //            ExcelType = ExcelType.Productos
        //        },
        //        new ExportSheet<Material>
        //        {
        //            Items = materialsWithSuppliersServices.GetList(),
        //            Name = "Materiales",
        //            ExcelType = ExcelType.Materiales
        //        },
        //        new ExportSheet<MaterialSupplier>
        //        {
        //            Items = materialsWithSuppliersServices.GetMaterialsSuppliers(),
        //            Name = "Materiales Proveedores",
        //            ExcelType = ExcelType.MaterialesProveedores
        //        },
        //        new ExportSheet<Supplier>
        //        {
        //            Items = suppliersServices.GetList(),
        //            Name = "Proveedores",
        //            ExcelType = ExcelType.Proveedores
        //        }
        //    };

        //    Export(savePath, workbook =>
        //    {
        //        CreateWorkSheetForProducts(configuration, workbook);
        //        CreateWorkSheetForMaterials(configuration2, workbook);
        //        CreateWorkSheetForMaterialSupplier(configuration3, workbook);
        //        CreateWorkSheetForSuppliers(configuration4, workbook);
        //    });
        //});
    }

    public void ExportProduct()
    {
        SaveDialog((savePath) =>
        {
            var configuration = new List<ExportSheet<IProduct>>
            {
                new()
                {
                    Items = productosService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                    Name = "Productos"
                }
            };
            ExportIProducts(configuration, savePath);
        });
    }
  
    public void ExportFormulas()
    {
        SaveDialog((savePath) =>
        {
            var configuration = new List<ExportSheet<IProduct>>
                {
                    new()
                    {
                        Items = formulasService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                        Name = "Formulas"
                    }
                };
            ExportIProducts(configuration, savePath);
        });

    }

    public void ExportSupplier()
    {
        SaveDialog((savePath) =>
        {
            var configuration = new ExportSheet<Supplier>
            {
                Items = suppliersServices.GetList(),
                Name = "Proveedores"
            };
            ExportSupplier(configuration, savePath);
        });
    }

    public void ExportMaterials()
    {
        SaveDialog((savePath) =>
        {
            var configuration = new ExportSheet<Material>
            {
                Items = materialsWithSuppliersServices.GetList(),
                Name = "Materiales"
            };
            var configuration2 = new ExportSheet<MaterialSupplier>
            {
                Items = materialsWithSuppliersServices.GetMaterialsSuppliers(),
                Name = "Materiales Proveedores"
            };
            ExportMaterials(configuration, configuration2, savePath);
        });
    }

    #region IProducts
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
                worksheet.CreateCell(rowIndex, 2, unitOfTypesServices.GetUnitOfSymbolDisplayName(row));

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
    }
    #endregion

    #region Suppliers

    protected void ExportSupplier(ExportSheet<Models.Supplier> exportConfiguration, string savePath)
    {
        Export(savePath, workbook => { CreateWorkSheetForSuppliers(exportConfiguration, workbook); });
    }

    private void CreateWorkSheetForSuppliers(ExportSheet<Supplier> exportConfiguration, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(exportConfiguration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Nombre   ", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Desde   ", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Hasta   ", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Descripcion", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in exportConfiguration.Items)
        {
            rowIndex += 1;
            var rowStart = rowIndex;
            worksheet.CreateCell(rowIndex, 1, row.Name);
            worksheet.CreateCell(rowIndex, 2, row.StartWorkingHours.FormatTimeSpan());
            worksheet.CreateCell(rowIndex, 3, row.EndWorkingHours.FormatTimeSpan());
            worksheet.CreateCell(rowIndex, 4, row.Description);

            if (row.SupplierContact.Any())
            {
                rowIndex += 2;

                worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 3, "Email", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 4, "Telefono", ActionHeaderSecondHeader);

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

    #endregion

    #region Materials

    protected void ExportMaterials(ExportSheet<Material> exportConfiguration, ExportSheet<MaterialSupplier> exportConfiguration2, string savePath)
    {
        Export(savePath, workbook =>
        {
            CreateWorkSheetForMaterials(exportConfiguration, workbook);
            CreateWorkSheetForMaterialSupplier(exportConfiguration2, workbook);
        });
    }

    private void CreateWorkSheetForMaterials(ExportSheet<Material> exportConfiguration, XLWorkbook workbook)
    {
        var unitTypes = unitOfTypesServices.GetUnitTypes();

        var worksheet = workbook.Worksheets.Add(exportConfiguration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, Resources.Name, ActionHeader);
        worksheet.CreateCell(rowIndex, 3, Resources.Presentation, ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, Resources.SalePrice, ActionHeader);
        worksheet.CreateCell(rowIndex, 6, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in exportConfiguration.Items)
        {
            rowIndex += 1;
            var rowStart = rowIndex;
            worksheet.CreateCell(rowIndex, 1, row.LogicalId);
            worksheet.CreateCell(rowIndex, 2, row.Name);
            worksheet.CreateCell(rowIndex, 3, unitTypes.GetValueOrDefault(row.UnitOf));
            worksheet.CreateCell(rowIndex, 4, $"{row.Amount} {unitOfTypesServices.GetUnitOfSymbolDisplayName(row.UnitOf, row.UnitSymbol)}");
            worksheet.CreateCellCurrency(rowIndex, 5, row.Price, ActionCurrency);
            worksheet.CreateCell(rowIndex, 6, row.SupplierCount);
        }

        AddStyleToSheet(worksheet);
    }

    private void CreateWorkSheetForMaterialSupplier(ExportSheet<MaterialSupplier> exportConfiguration, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(exportConfiguration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, Resources.Name, ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in exportConfiguration.Items)
        {
            rowIndex += 1;
            var rowStart = rowIndex;
            worksheet.CreateCell(rowIndex, 1, row.LogicalId);
            worksheet.CreateCell(rowIndex, 2, row.Name);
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
                MessageBox.Show(Resources.ExportSuccess, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(Resources.ErrorExcel + Environment.NewLine + Environment.NewLine + exception.Message, Resources.Failed, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}