using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class MaterialesService(IMaterialsHandler handler) 
    : BaseServiceWitTags<Material, IMaterialsHandler>(handler), IMaterialesService
{
    public bool CanByDeleted(Guid materialId)
    {
        return Handler.CanByDeleted(materialId);
    }

    public List<MaterialSupplier> GetSuppliers()
    {
        return Handler.GetSuppliers();
    }
}