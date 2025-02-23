using Prices.Calculation.Models;
using Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IMaterialsWithSuppliersServices : IBaseServiceWitTags<Material>
{
    bool CanByDeleted(Guid materialId);
    List<MaterialSupplier> GetMaterialsSuppliers();
}