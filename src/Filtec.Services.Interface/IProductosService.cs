using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IProductosService : IBaseServiceWitTags<Product>
{
    Task<List<Product>> GetListWithPricesAsync(List<Guid> tags);
    Task<List<SupplierInfo>> GetSuppliersAsync();
}