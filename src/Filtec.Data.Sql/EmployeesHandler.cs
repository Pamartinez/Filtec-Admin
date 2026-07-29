using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class EmployeesHandler(IDbContext applicationDbContext, ILogger<EmployeesHandler> logger)
    : Handler<Employee>(applicationDbContext, logger), IEmployeesHandler
{
    internal override string SqlSelectAll => "SELECT * FROM Employees ORDER BY FirstName, LastName;";
    internal override string SqlSelectSingle => "SELECT * FROM Employees WHERE Id = @Id;";

    internal override string SqlAdd => @"INSERT INTO Employees
    (Id, FirstName, LastName, SecondLastName, Salary, IsActive, ReducedCcss, Cedula, Celular, HireDate, ExitDate, CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @FirstName, @LastName, @SecondLastName, @Salary, @IsActive, @ReducedCcss, @Cedula, @Celular, @HireDate, @ExitDate, @CreateDateTime, @UpdateDateTime);";

    internal override string SqlUpdate => @"UPDATE Employees
SET
    FirstName = @FirstName,
    LastName = @LastName,
    SecondLastName = @SecondLastName,
    Salary = @Salary,
    IsActive = @IsActive,
    ReducedCcss = @ReducedCcss,
    Cedula = @Cedula,
    Celular = @Celular,
    HireDate = @HireDate,
    ExitDate = @ExitDate,
    UpdateDateTime = @UpdateDateTime
WHERE Id = @Id;";

    // The 1:1 account goes in the same transaction as the employee. It must NOT live in
    // SqlDeleteSubQueries: UpdateAsync runs those and there is no AddRows to put the account back.
    internal override string SqlDelete => @"
DELETE FROM UserAccounts WHERE EmployeeId = @Id;
DELETE FROM Employees    WHERE Id = @Id;";

    internal override string SqlDeleteSubQueries { get; }
}
