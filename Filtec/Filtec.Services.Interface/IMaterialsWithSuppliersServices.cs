using Filtec.Models;
using Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IMaterialsWithSuppliersServices : IBaseServiceWitTags<MaterialWithSuppliers>
{
    bool CanByDeleted(Guid materialId);
}