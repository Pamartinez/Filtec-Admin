using Filtec.Admin.Models;
using Filtec.Models;
using Filtec.Services.Interface;
using Filtec.Library;

namespace Filtec.Admin.Services;

internal sealed class CatalogoService(
    IProductosService      productosService,
    IPresentacionesService presentacionesService,
    IUnitOfTypesService    unitOfTypes) : ICatalogoService
{
    public async Task<List<CatalogItem>> GetListAsync(List<Guid> tagIds)
    {
		try
		{
            var productsTask = productosService.GetListWithPricesAsync(tagIds);
            var presentacionesTask = presentacionesService.GetListAsync(tagIds);
            await Task.WhenAll(productsTask, presentacionesTask);

            var items = new List<CatalogItem>();

            foreach (var p in productsTask.Result)
                items.Add(new CatalogItem
                {
                    Id = p.Id,
                    Tipo = "Producto",
                    Nombre = p.Name,
                    PrecioCom = p.GrossPrice,
                    PrecioVenta = p.SalePrice,
                    Descuentos = p.Discounts.Count,
                    SearchTagsIds = p.SearchTagsIds,
                });

            foreach (var pr in presentacionesTask.Result)
                items.Add(new CatalogItem
                {
                    Id = pr.Id,
                    Tipo = "Presentación",
                    Nombre = pr.Name,
                    PrecioCom = pr.CostoTotal,
                    PrecioVenta = pr.SalePrice,
                    Descuentos = pr.Discounts.Count,
                    SearchTagsIds = pr.SearchTagsIds,
                });

            return items
                .OrderBy(i => i.Tipo)
                .ThenBy(i => i.Nombre)
                .ToList();
        }
		catch (Exception)
		{

			throw;
		}
    }

    public async Task<CatalogDetail?> GetDetailAsync(CatalogItem item) => item.Tipo switch
    {
        "Producto"     => MapProducto(await productosService.GetAsync(item.Id)),
        "Presentación" => MapPresentacion(await presentacionesService.GetEnrichedAsync(item.Id)),
        _              => null,
    };

    private CatalogDetail? MapProducto(Product? p) => p is null ? null : new CatalogDetail
    {
        Tipo               = "Producto",
        Nombre             = p.Name,
        Descripcion        = p.Description,
        Revenue            = p.Revenue,
        IsProfitPercentage = p.IsProfitPercentage,
        Tax                = p.Tax,
        PrecioVenta        = p.SalePrice,
        PrecioCompra       = p.GrossPrice,
        Unidad             = $"{p.Amount.ToNumberFormat()} {unitOfTypes.GetUnitOfSymbolDisplayName(p.UnitOf, p.UnitSymbol)}".Trim(),
        Proveedores        = p.SupplierCount,
        Descuentos         = p.Discounts,
    };

    private static CatalogDetail? MapPresentacion(Presentacion? pr) => pr is null ? null : new CatalogDetail
    {
        Tipo               = "Presentación",
        Nombre             = pr.Name,
        Descripcion        = pr.Description,
        Revenue            = pr.Revenue,
        IsProfitPercentage = pr.IsProfitPercentage,
        Tax                = pr.Tax,
        PrecioVenta        = pr.SalePrice,
        FormulaNombre      = pr.FormulaNombre,
        PackingDisplay     = pr.PackingDisplay,
        CostoFormula       = pr.CostoFormula,
        CostoEmpaque       = pr.CostoEmpaque,
        CostoTotal         = pr.CostoTotal,
        Descuentos         = pr.Discounts,
    };
}
