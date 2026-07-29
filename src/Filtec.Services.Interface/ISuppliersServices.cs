using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface ISuppliersServices : IBaseServiceWitTags<Supplier>
{
    Task<List<Supplier>> GetByIdsAsync(List<Guid> ids);
}