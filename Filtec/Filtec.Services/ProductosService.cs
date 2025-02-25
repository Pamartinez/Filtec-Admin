using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class ProductosService(IProductsHandler handler)
    : BaseServiceWitTags<Product, IProductsHandler>(handler), IProductosService
{
    public List<Product> GetListWithPrices(List<Guid> tags)
    {
        var items = Handler.GetList(tags);
        items.ForEach(item => item.SetCalculatePrices());
        return items;
    }

    public List<ProductSupplier> GetSuppliers()
    {
        return Handler.GetSuppliers();
    }

    public override Product Get(Guid id)
    {
        var item = Handler.Get(id);
        item.SetCalculatePrices();
        return item;
    }
}