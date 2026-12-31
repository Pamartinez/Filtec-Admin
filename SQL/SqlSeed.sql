-- ============================================================
-- Filtec — minimum seed to be able to log in
--
-- One employee and one account, nothing else. Every catalogue starts empty by
-- design: an empty Materiales / Proveedores / Search Tags list is what proves
-- the app is really talking to SQL, because the JSON backend has data in all
-- three. If you seed those tables too, you lose that signal.
--
-- Values are ported from DataBase/empleados.json and DataBase/useraccounts.json
-- so the same credentials work on either backend.
--
-- Hardcoded to Filtec on purpose — no DbName variable. Filtec_QA belongs to the
-- Playwright harness, which wipes and reseeds it on every run, so seeding it
-- from here would either be pointless or fight the suite.
--
-- Run with -f 65001, or the accents in "Pablo Andrés" arrive mangled:
--   sqlcmd -S localhost -U sa -P '...' -C -f 65001 -i SqlSeed.sql
--
-- Idempotent: both inserts are guarded, so re-running is a no-op.
-- ============================================================

:on error exit

USE Filtec;
GO

-- No longer strictly required, kept because it is free and correct. It was mandatory
-- while Employees carried the FILTERED index UX_Employees_Cedula: SQL Server refuses
-- any INSERT/UPDATE/DELETE against such a table unless QUOTED_IDENTIFIER is ON, and
-- sqlcmd connects with it OFF, so the seed died on Msg 1934 — whose text lists indexed
-- views and spatial indexes and never mentions the real cause. That index was dropped
-- with SECTION 2c on 2026-08-03 (see doc/40 — constraints in C#, performance in SQL).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Employees first — UserAccounts.EmployeeId has an FK to it.
-- The JSON record also carries a "Name" field; there is no such column here
-- because the full name is derived from the three parts.
IF NOT EXISTS (SELECT 1 FROM Employees WHERE Id = 'e1000000-0000-0000-0000-000000000002')
BEGIN
    INSERT INTO Employees
        (Id, FirstName, LastName, SecondLastName, Salary, IsActive, ReducedCcss,
         Cedula, Celular, HireDate, ExitDate)
    VALUES
        ('e1000000-0000-0000-0000-000000000002',
         N'Pablo Andrés', N'Martinez', N'Barrantes',
         450000.00, 1, 0,
         N'1-1166-0384', N'6141-6929', '2025-09-12T00:00:00', NULL);

    PRINT 'Employee inserted.';
END
ELSE
    PRINT 'Employee already present, skipping.';
GO

-- Access = 1 is AccessLevel.Admin (Filtec.Models/AccessLevel.cs) — full access
-- to every module including Administración, so one account exercises every
-- screen. Password is plaintext, matching the JSON backend; hashing is still
-- open (doc/archive/30-code-improvements.md item 14).
IF NOT EXISTS (SELECT 1 FROM UserAccounts WHERE Id = 'c3333333-3333-3333-3333-333333333333')
BEGIN
    INSERT INTO UserAccounts
        (Id, UserName, EmployeeId, Password, Access)
    VALUES
        ('c3333333-3333-3333-3333-333333333333',
         N'pmartinez',
         'e1000000-0000-0000-0000-000000000002',
         N'pmartinez',
         1);

    PRINT 'UserAccount inserted.';
END
ELSE
    PRINT 'UserAccount already present, skipping.';
GO

-- Login resolves with UPPER(UserName) = UPPER(@UserName), so casing does not
-- matter at the prompt.
SELECT e.FirstName + N' ' + e.LastName + N' ' + e.SecondLastName AS Employee,
       u.UserName, u.Access
FROM   Employees e
JOIN   UserAccounts u ON u.EmployeeId = e.Id;
GO
