using Data.Interface;
using Library;
using Models;
using Services.Interface;

namespace Services;

internal class ProductosService(IProductosHandler handler)
    : BaseService<ProductoItem, IProductosHandler>(handler), IProductosService
{
    public List<ProductoItem> GetListWithPrices(HashSet<string> tags)
    {
        var items = Handler.GetList(tags);
        items.ForEach(item => item.SetCalculatePrices());
        return items.ToList();
    }
}