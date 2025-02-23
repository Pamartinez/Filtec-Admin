using Data.Interface;
using Filtec.Services.Interface;
using Prices.Calculation.Models;
using Services.BaseServices;

namespace Filtec.Services;

internal class MaterialsWithSuppliersServices(IMaterialsHandler handler) 
    : BaseServiceWitTags<Material, IMaterialsHandler>(handler), IMaterialsWithSuppliersServices
{
    public bool CanByDeleted(Guid materialId)
    {
        return Handler.CanByDeleted(materialId);
    }

    public List<MaterialSupplier> GetMaterialsSuppliers()
    {
        return Handler.GetMaterialsSuppliers();
    }
}