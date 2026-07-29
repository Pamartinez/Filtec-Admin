using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface ISuppliersHandler : IHandlerWitTags<Supplier>
{
    Task<List<Supplier>> GetByIdsAsync(List<Guid> ids);
}