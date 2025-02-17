using Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IMaterialsWithSuppliersHandler : IHandlerWitTags<MaterialWithSuppliers>
{
    bool CanByDeleted(Guid materialId);
}