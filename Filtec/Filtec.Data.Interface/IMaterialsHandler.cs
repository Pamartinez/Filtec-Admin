using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IMaterialsHandler : IHandlerWitTags<Material>
{
    bool CanByDeleted(Guid materialId);
    List<MaterialSupplier> GetSuppliers();
}