using Models;
using Services.Interface.BaseServices;

namespace Services.Interface;

public interface IProductosService : IBaseServiceWitTags<Product>
{
    List<Product> GetListWithPrices(List<Guid> tags);
}