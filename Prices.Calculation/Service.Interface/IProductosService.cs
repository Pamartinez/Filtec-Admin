using Models;
using Services.Interface.BaseServices;

namespace Services.Interface;

public interface IProductosService : IBaseServiceWitTags<ProductoItem>
{
    List<ProductoItem> GetListWithPrices(List<Guid> tags);
}