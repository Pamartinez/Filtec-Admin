using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

// Guards, but only the save half: the key is (EmployeeId, Date) rather than Name — an absence has no
// name — and nothing references an absence, so SqlCanBeDeleted stays "" and always permits.
public interface IAusenciasHandler : ISaveGuardHandler<Ausencia>
{
}
