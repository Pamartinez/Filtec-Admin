using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IPackingHandler : IHandlerWitTags<Packing>
{
    Task<bool> CanBeDeletedAsync(Guid packingId);
    Task<bool> IsSupplierUsedAsync(Guid supplierId);
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
