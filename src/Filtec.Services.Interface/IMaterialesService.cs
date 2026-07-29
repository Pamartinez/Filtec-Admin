using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IMaterialesService : IBaseServiceWitTags<Material>
{
    Task<List<SupplierInfo>> GetSuppliersAsync();
}