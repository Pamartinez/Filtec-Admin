using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IAusenciasHandler : IHandler<Ausencia>
{
    /// <summary>True when the employee has at least one absence recorded.</summary>
    Task<bool> IsEmployeeUsedAsync(Guid employeeId);
}
