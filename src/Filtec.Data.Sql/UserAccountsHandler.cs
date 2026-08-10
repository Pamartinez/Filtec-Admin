using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class UserAccountsHandler(IDbContext applicationDbContext, ILogger<UserAccountsHandler> logger)
    : Handler<UserAccount>(applicationDbContext, logger), IUserAccountsHandler
{
    internal override string SqlSelectAll => "SELECT * FROM UserAccounts ORDER BY UserName;";
    internal override string SqlSelectSingle => "SELECT * FROM UserAccounts WHERE Id = @Id;";

    internal override string SqlAdd => @"INSERT INTO UserAccounts
    (Id, UserName, EmployeeId, Password, Access, CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @UserName, @EmployeeId, @Password, @Access, @CreateDateTime, @UpdateDateTime);";

    internal override string SqlUpdate => @"UPDATE UserAccounts
SET
    UserName = @UserName,
    EmployeeId = @EmployeeId,
    Password = @Password,
    Access = @Access,
    UpdateDateTime = @UpdateDateTime
WHERE Id = @Id;";

    internal override string SqlDelete => "DELETE FROM UserAccounts WHERE Id = @Id;";
    internal override string SqlDeleteSubQueries { get; }

    // No guards and no tags. IUserAccountsHandler does not declare ISaveGuardHandler: an account is
    // created, edited and removed only through EmpleadosService, alongside its employee.
    internal override string SqlCanAddUpdate => "";
    internal override string SqlCanBeDeleted => "";
    internal override string SqlGetAllTags => "";
    internal override string SqlGetAllFilterByTags => "";

    private const string SqlSelectByEmployee = "SELECT * FROM UserAccounts WHERE EmployeeId = @EmployeeId;";
    // UPPER on both sides rather than a bare `=`, so the comparison does not depend on the column's
    // collation: a case-sensitive one made login behave differently here than on the JSON backend.
    // UserAccounts holds one row per employee, so losing the index seek costs nothing.
    private const string SqlSelectByUserName =
        "SELECT * FROM UserAccounts WHERE UPPER(UserName) = UPPER(@UserName);";
    private const string SqlDeleteByEmployee = "DELETE FROM UserAccounts WHERE EmployeeId = @EmployeeId;";

    public async Task<UserAccount?> GetByEmployeeAsync(Guid employeeId)
        => await ExecuteAsync(async connection =>
            await connection.QuerySingleOrDefaultAsync<UserAccount>(SqlSelectByEmployee, new { EmployeeId = employeeId }));

    public async Task<UserAccount?> GetByUserNameAsync(string userName)
        => await ExecuteAsync(async connection =>
            await connection.QuerySingleOrDefaultAsync<UserAccount>(SqlSelectByUserName, new { UserName = userName }));

    public async Task<bool> RemoveByEmployeeAsync(Guid employeeId)
        => await ExecuteTransactionAsync(async transaction =>
            await transaction.ExecuteAsync(SqlDeleteByEmployee, new { EmployeeId = employeeId }));
}
