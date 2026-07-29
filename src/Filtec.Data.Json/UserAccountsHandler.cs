using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class UserAccountsHandler(FolderJson confFolderJson)
    : Handler<UserAccount>(confFolderJson, "useraccounts.json"), IUserAccountsHandler
{
    public Task<UserAccount?> GetByEmployeeAsync(Guid employeeId)
        => Task.FromResult(Repo.FirstOrDefault(a => a.EmployeeId == employeeId));

    /// <summary>
    /// Case-insensitive, and refuses an ambiguous match. UserName has no UNIQUE constraint in either
    /// backend, and SQL's <c>QuerySingleOrDefault</c> already fails closed when two rows share a
    /// login — picking whichever one happened to be first here would let the same credentials sign in
    /// as a different person depending on file order.
    /// </summary>
    public Task<UserAccount?> GetByUserNameAsync(string userName)
    {
        var matches = Repo
            .Where(a => string.Equals(a.UserName, userName, StringComparison.OrdinalIgnoreCase))
            .Take(2)
            .ToList();

        return Task.FromResult(matches.Count == 1 ? matches[0] : null);
    }

    public Task<bool> RemoveByEmployeeAsync(Guid employeeId)
    {
        var removed = Repo.RemoveAll(a => a.EmployeeId == employeeId) > 0;
        if (removed) Save();
        return Task.FromResult(removed);
    }
}
