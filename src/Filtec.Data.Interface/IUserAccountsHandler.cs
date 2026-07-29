using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IUserAccountsHandler : IHandler<UserAccount>
{
    /// <summary>Returns the account linked to the given employee, or <c>null</c>.</summary>
    Task<UserAccount?> GetByEmployeeAsync(Guid employeeId);

    /// <summary>Returns the account with the given username (case-insensitive), or <c>null</c>.</summary>
    Task<UserAccount?> GetByUserNameAsync(string userName);

    /// <summary>Deletes the account linked to the given employee, if any.</summary>
    Task<bool> RemoveByEmployeeAsync(Guid employeeId);
}
