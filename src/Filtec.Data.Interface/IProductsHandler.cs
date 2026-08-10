using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IProductsHandler : IHandlerWitTags<Product>, ISaveGuardHandler<Product>
{
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
