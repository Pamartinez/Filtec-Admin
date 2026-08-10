using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IMaterialsHandler : IHandlerWitTags<Material>, ISaveGuardHandler<Material>
{
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
