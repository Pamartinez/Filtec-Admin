using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IPackingServices : IBaseServiceWitTags<Packing>
{
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
