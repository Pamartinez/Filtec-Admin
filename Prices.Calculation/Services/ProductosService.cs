using Data.Interface;
using Models;
using Services.BaseServices;
using Services.Interface;

namespace Services;

internal class ProductosService(IProductosHandler handler)
    : BaseServiceWitTags<Product, IProductosHandler>(handler), IProductosService
{
    public List<Product> GetListWithPrices(List<Guid> tags)
    {
        var items = Handler.GetList(tags);
        items.ForEach(item => item.SetCalculatePrices());
        return items.ToList();
    }
}