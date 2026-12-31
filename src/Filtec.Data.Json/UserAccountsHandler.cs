using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class UserAccountsHandler(JsonStore store) : Handler<UserAccount>(store), IUserAccountsHandler
{
    public Task<UserAccount?> GetByEmployeeAsync(Guid employeeId)
        => Task.FromResult(Store.Load<UserAccount>().FirstOrDefault(a => a.EmployeeId == employeeId));

    // Refuses an ambiguous match: nothing makes UserName unique, and the file order must not pick who signs in.
    public Task<UserAccount?> GetByUserNameAsync(string userName)
    {
        var matches = Store.Load<UserAccount>()
            .Where(a => string.Equals(a.UserName, userName, StringComparison.OrdinalIgnoreCase))
            .Take(2)
            .ToList();

        return Task.FromResult(matches.Count == 1 ? matches[0] : null);
    }

    public Task<bool> RemoveByEmployeeAsync(Guid employeeId)
        => Task.FromResult(Store.Write(session =>
            session.Modify<UserAccount>().RemoveAll(a => a.EmployeeId == employeeId)));

    protected override IEnumerable<UserAccount> Sort(IEnumerable<UserAccount> items)
        => items.OrderBy(a => a.UserName, NameComparer);

    protected override bool Clashes(UserAccount existing, UserAccount item) => false;
}
