using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class ProductosService(IProductsHandler handler, IAccessContext access)
    : SaveGuardServiceWithTags<Product, IProductsHandler>(handler, access), IProductosService
{
    protected override string DuplicateMessage => "Ya existe un producto con ese nombre.";

    public override async Task<Product?> GetAsync(Guid id)
    {
        var item = await Handler.GetAsync(id);
        item?.SetCalculatePrices();
        return item;
    }

    public async Task<List<Product>> GetListWithPricesAsync(List<Guid> tags)
    {
        var items = await Handler.GetListAsync(tags);
        items.ForEach(item => item.SetCalculatePrices());
        return items;
    }

    public async Task<List<SupplierInfo>> GetSuppliersAsync() => await Handler.GetSuppliersAsync();
}