using Data.Interface;
using Models;
using Services.BaseServices;
using Services.Interface;

namespace Services;

internal class ProductosService(IProductsHandler handler)
    : BaseServiceWitTags<Product, IProductsHandler>(handler), IProductosService
{
    public List<Product> GetListWithPrices(List<Guid> tags)
    {
        var items = Handler.GetList(tags);
        items.ForEach(item => item.SetCalculatePrices());
        return items.ToList();
    }
}