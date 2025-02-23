using Data.Interface.Handlers;
using Prices.Calculation.Models;

namespace Data.Interface;

public interface IMaterialsHandler: IHandlerWitTags<Material>
{
    bool CanByDeleted(Guid materialId);
    List<MaterialSupplier> GetMaterialsSuppliers();
}