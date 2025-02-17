using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;
using Services.BaseServices;

namespace Filtec.Services
{
    internal class MaterialsWithSuppliersServices(IMaterialsWithSuppliersHandler handler) 
        : BaseServiceWitTags<MaterialWithSuppliers, IMaterialsWithSuppliersHandler>(handler), IMaterialsWithSuppliersServices
    {
        public bool CanByDeleted(Guid materialId)
        {
            return Handler.CanByDeleted(materialId);
        }
    }
}
