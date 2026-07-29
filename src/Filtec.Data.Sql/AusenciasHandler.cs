using Dapper;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class AusenciasHandler(IDbContext applicationDbContext, ILogger<AusenciasHandler> logger)
    : Handler<Ausencia>(applicationDbContext, logger), IAusenciasHandler
{
    internal override string SqlSelectAll => "SELECT * FROM Ausencias ORDER BY Date DESC;";
    internal override string SqlSelectSingle => "SELECT * FROM Ausencias WHERE Id = @Id;";

    internal override string SqlAdd => @"INSERT INTO Ausencias
    (Id, EmployeeId, Days, Date, CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @EmployeeId, @Days, @Date, @CreateDateTime, @UpdateDateTime);";

    internal override string SqlUpdate => @"UPDATE Ausencias
SET
    EmployeeId = @EmployeeId,
    Days = @Days,
    Date = @Date,
    UpdateDateTime = @UpdateDateTime
WHERE Id = @Id;";

    internal override string SqlDelete => "DELETE FROM Ausencias WHERE Id = @Id;";
    internal override string SqlDeleteSubQueries { get; }

    public Task<bool> IsEmployeeUsedAsync(Guid employeeId) => ExecuteAsync(async c =>
        await c.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Ausencias WHERE EmployeeId = @employeeId", new { employeeId }) > 0);
}
