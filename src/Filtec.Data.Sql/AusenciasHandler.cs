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

    // One absence per employee per day. The key is (EmployeeId, Date), not Name — an absence has no
    // name at all. Entering the same date twice makes the Planilla export count it twice, and the list
    // shows nothing that would tell the two rows apart.
    //
    // CAST(@Date AS DATE) is load-bearing: the column is DATE, the model is DateTime, and the picker can
    // carry a time. Without the cast a value of 08/07/2026 14:30 does not equal the stored 08/07/2026
    // midnight, so the guard would pass and the duplicate would be written.
    internal override string SqlCanAddUpdate => @"SELECT COUNT(1) FROM Ausencias
WHERE EmployeeId = @EmployeeId
  AND Date       = CAST(@Date AS DATE)
  AND Id        <> @Id;";

    // Nothing references an absence, so the delete half stays open — "" means always permitted.
    internal override string SqlCanBeDeleted => "";
    internal override string SqlGetAllTags => "";
    internal override string SqlGetAllFilterByTags => "";
}
