using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class SuppliersServices(ISuppliersHandler handler)
    : BaseServiceWitTags<Supplier, ISuppliersHandler>(handler), ISuppliersServices
{
   public List<Supplier> GeList(List<Guid> ids)
   {
       return !ids.Any() ? [] : handler.GeList(ids);
   }
}