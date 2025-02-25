using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface ISuppliersHandler : IHandlerWitTags<Supplier>
{
    List<Supplier> GeList(List<Guid> ids);
}