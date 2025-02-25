using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IProductosService : IBaseServiceWitTags<Product>
{
    List<Product> GetListWithPrices(List<Guid> tags);
    List<ProductSupplier> GetSuppliers();
}