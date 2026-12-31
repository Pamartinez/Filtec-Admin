using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class ProductsHandler(JsonStore store) : HandlerWithTags<Product>(store), IProductsHandler
{
    public Task<List<SupplierInfo>> GetSuppliersAsync() => SupplierInfosAsync(p => p.Suppliers);

    protected override void ArrangeChildren(Product item)
    {
        base.ArrangeChildren(item);
        item.Suppliers.Sort();
        item.Discounts = item.Discounts.OrderBy(d => d.FromQuantity).ToList();
    }
}
