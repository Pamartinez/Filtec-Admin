using Filtec.Models;
using Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IProductosService : IBaseServiceWitTags<Product>
{
    List<Product> GetListWithPrices(List<Guid> tags);
}