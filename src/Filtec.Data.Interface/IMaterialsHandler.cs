using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IMaterialsHandler : IHandlerWitTags<Material>
{
    Task<bool> CanByDeletedAsync(Guid materialId);
    Task<bool> IsSupplierUsedAsync(Guid supplierId);
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
