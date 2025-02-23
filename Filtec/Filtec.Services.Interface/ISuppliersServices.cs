using Filtec.Models;
using Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface ISuppliersServices : IBaseServiceWitTags<Supplier>
{
    List<Supplier> GeList(List<Guid> ids);
}