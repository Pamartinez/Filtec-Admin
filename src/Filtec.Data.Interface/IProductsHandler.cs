using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IProductsHandler : IHandlerWitTags<Product>
{
    Task<bool> IsSupplierUsedAsync(Guid supplierId);
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
