using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;
using Services;
using Services.BaseServices;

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

    public override Product Get(Guid id)
    {
        var item = Handler.Get(id);
        item.SetCalculatePrices();
        return item;
    }
}