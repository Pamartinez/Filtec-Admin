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

    // Blocked while the employee has absences. Ausencias FKs to Employees with no cascade, so without
    // this the DELETE fails at the database — after the account above is already gone, leaving an
    // employee who cannot sign in.
    internal override string SqlCanBeDeleted =>
        "SELECT COUNT(1) FROM Ausencias WHERE EmployeeId = @Id;";

    // Employee identity is the cédula, not the name — two people genuinely share a name. Compared on
    // digits only so "1-0479-0037" clashes with "104790037": a bare `=` would not, which is why this
    // check used to sit in EmpleadosService over the whole employee list.
    //
    // The REPLACEs make it non-SARGable, so no index helps. That is fine on a table of a handful of
    // employees, and it is still one COUNT instead of every row plus its account.
    internal override string SqlCanAddUpdate => @"SELECT COUNT(1) FROM Employees
WHERE REPLACE(REPLACE(Cedula, '-', ''), ' ', '') = REPLACE(REPLACE(@Cedula, '-', ''), ' ', '')
  AND Id <> @Id;";

    internal override string SqlGetAllTags => "";
    internal override string SqlGetAllFilterByTags => "";
}
