using Models;
using Services.Interface.BaseServices;

namespace Services.Interface;

public interface IProductosService : IBaseServiceWitTags<ProductItem>
{
    List<ProductItem> GetListWithPrices(List<Guid> tags);
}