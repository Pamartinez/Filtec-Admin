using ClosedXML.Excel;
using Filtec.Models;
using Filtec.Services.Interface;
using Library;
using Prices.Calculation.Models;
using Prices.Calculation.Properties;
using Prices.Calculation.Services.Export;
using Services.Interface;
using static Prices.Calculation.Services.Export.ExportServices;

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
    IMaterialsWithSuppliersServices materialsWithSuppliersServices)
    : Prices.Calculation.Services.Export.ExportServices(unitOfTypesServices, formulasService), IExportServices
{
    private readonly IFormulasService _formulasService = formulasService;



    public void ExportAll()
    {
        SaveDialog((savePath) =>
        {
            var configuration = new List<ExportSheet<IProduct>>
            {
                new()
                {
                    Items = _formulasService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                    Name = "Formulas"
                },
                new()
                {
                    Items = productosService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                    Name = "Productos"
                }
            };

            var configuration2 = new ExportSheet<Material>
            {
                Items = materialsWithSuppliersServices.GetList(),
                Name = "Materiales"
            };
            var configuration3 = new ExportSheet<MaterialSupplier>
            {
                Items = materialsWithSuppliersServices.GetMaterialsSuppliers(),
                Name = "Materiales Proveedores"
            }; 
            var configuration4 = new ExportSheet<Supplier>
            {
                Items = suppliersServices.GetList(),
                Name = "Proveedores"
            };

            Export(savePath, workbook =>
            {
                CreateWorkSheetForProducts(configuration, workbook);
                CreateWorkSheetForMaterials(configuration2, workbook);
                CreateWorkSheetForMaterialSupplier(configuration3, workbook);
                CreateWorkSheetForSuppliers(configuration4, workbook);
            });
        });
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

    #region Suppliers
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
        worksheet.CreateCell(rowIndex, 2, PublicResources.Name, ActionHeader);
        worksheet.CreateCell(rowIndex, 3, PublicResources.Presentation, ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, PublicResources.SalePrice, ActionHeader);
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
        worksheet.CreateCell(rowIndex, 2, PublicResources.Name, ActionHeader);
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
}