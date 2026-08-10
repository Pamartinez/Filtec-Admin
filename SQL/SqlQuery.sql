-- ============================================================
-- Filtec Database Setup
-- Includes: Database, Login, Tables, Indexes
--
-- DbName is REQUIRED and has no default. Pass it with -v, and use -i rather
-- than piped stdin:
--   sqlcmd -S localhost -U sa -P '...' -C -f 65001 -i SqlQuery.sql -v DbName=Filtec
--
-- The QA suite gets its own database from this same script, so the schema has
-- one source of truth and cannot drift between the two:
--   sqlcmd ... -i SqlQuery.sql -v DbName=Filtec_QA
--
-- There is deliberately no ":setvar DbName" default here. sqlcmd gives an
-- in-script :setvar precedence OVER -v, so a default would silently swallow
-- -v DbName=Filtec_QA and re-target the primary database instead.
--
-- The nightly backup job is NOT here — see SqlBackupJob.sql. It only ever
-- applies to the primary database, and an IF cannot span the GO batches the
-- msdb stored procedures need.
--
-- NOT re-runnable: CREATE DATABASE has no guard. Run SqlQueryDestroy.sql first
-- if the database already exists. The index section at the end IS guarded.
-- ============================================================

-- Abort on the first error rather than ploughing on through 23 CREATE TABLEs.
--
-- This line is also what protects against a forgotten -v. On its own, sqlcmd only
-- *warns* about an undefined variable and carries on with the literal text
-- "$(DbName)" in place — and that is a perfectly legal database name, so you end
-- up with a database called $(DbName) rather than an error. With ":on error exit"
-- set, sqlcmd instead reports "'DbName' scripting variable not defined." and
-- exits 1 before any batch runs. Verified: exit code 1, no database created.
:on error exit

-- Defence in depth only — do NOT rely on this for the forgotten--v case. Because
-- ":on error exit" aborts first, this batch never executes when the variable is
-- undefined, so the friendlier message below is never actually printed. It still
-- covers a variable that IS defined but whose value contains a dollar-paren, which
-- sqlcmd passes through without complaint.
--
-- Built with CHAR(36) + CHAR(40) instead of writing those two characters literally:
-- sqlcmd expands variables in a TEXT pass BEFORE the batch is parsed, and does not
-- care that the text sits inside a string literal. The literal form made sqlcmd try
-- to expand it and die with "Syntax error ... near command '%'" — which meant this
-- script could not run at all from 833ced3 until 2026-07-30. Do not "simplify" it back.
IF '$(DbName)' LIKE '%' + CHAR(36) + CHAR(40) + '%'
    THROW 50000, 'DbName looks unexpanded. Re-run with -v DbName=Filtec', 1;
GO


-- ============================================================
-- SECTION 1: CREATE DATABASE & LOGIN
-- ============================================================

-- Create the database
CREATE DATABASE [$(DbName)];
GO

-- Create the login (server level). Shared by both databases, so it may already
-- exist when provisioning the second one.
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'Filtec')
    CREATE LOGIN Filtec WITH PASSWORD = 'MyPass@word';
GO

-- Switch to the new database
USE [$(DbName)];
GO

-- Create the user mapped to the login
CREATE USER Filtec FOR LOGIN Filtec;
GO

-- Give full permissions on the database
ALTER ROLE db_owner ADD MEMBER Filtec;
GO


-- ============================================================
-- SECTION 2: CREATE TABLES
-- ============================================================

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE Materials (
    Id              UNIQUEIDENTIFIER PRIMARY KEY,
    Name            NVARCHAR(255)   NOT NULL,
    UnitOf          VARCHAR(10)     NOT NULL,
    UnitSymbol      VARCHAR(10)     NOT NULL,
    Amount          FLOAT           NOT NULL,
    Price           FLOAT           NOT NULL,
    CreateDateTime  DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime  DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE TABLE SearchTags (
    Id             UNIQUEIDENTIFIER PRIMARY KEY,
    Name           NVARCHAR(255)   NOT NULL,
    CreateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE TABLE Materials_SearchTags (
    MaterialId  UNIQUEIDENTIFIER NOT NULL,
    SearchTagId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (MaterialId)  REFERENCES Materials(Id),
    FOREIGN KEY (SearchTagId) REFERENCES SearchTags(Id)
);
GO

CREATE TABLE Suppliers (
    Id                UNIQUEIDENTIFIER PRIMARY KEY,
    Name              NVARCHAR(255)   NOT NULL,
    StartWorkingHours TIME            NOT NULL,
    EndWorkingHours   TIME            NOT NULL,
    DaysOfWeek        NVARCHAR(255)   NOT NULL,
    Description       NVARCHAR(3000)  NULL,
    CreateDateTime    DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime    DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE TABLE Suppliers_Contact (
    SupplierId     UNIQUEIDENTIFIER NOT NULL,
    Name           NVARCHAR(255)   NOT NULL,
    Email          NVARCHAR(255),
    Phone          NVARCHAR(20),
    CreateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);
GO

CREATE TABLE Suppliers_SearchTags (
    SupplierId  UNIQUEIDENTIFIER NOT NULL,
    SearchTagId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (SupplierId)  REFERENCES Suppliers(Id),
    FOREIGN KEY (SearchTagId) REFERENCES SearchTags(Id)
);
GO

CREATE TABLE Materials_Suppliers (
    MaterialId UNIQUEIDENTIFIER NOT NULL,
    SupplierId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (MaterialId) REFERENCES Materials(Id),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);
GO

CREATE TABLE Formulas (
    Id             UNIQUEIDENTIFIER PRIMARY KEY,
    Name           NVARCHAR(255)   NOT NULL,
    Description    NVARCHAR(3000)  NULL,
    Amount         FLOAT           NOT NULL,
    UnitSymbol     VARCHAR(10)     NOT NULL,
    UnitOf         VARCHAR(10)     NOT NULL,
    Cost           FLOAT           NOT NULL DEFAULT 0,
    CreateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE TABLE Formulas_Materials (
    MaterialId UNIQUEIDENTIFIER NOT NULL,
    FormulaId  UNIQUEIDENTIFIER NOT NULL,
    UnitSymbol NVARCHAR(50)     NOT NULL,
    Amount     FLOAT            NOT NULL,
    Round      INT,
    FOREIGN KEY (FormulaId)  REFERENCES Formulas(Id),
    FOREIGN KEY (MaterialId) REFERENCES Materials(Id)
);
GO

CREATE TABLE Formulas_SearchTags (
    FormulaId   UNIQUEIDENTIFIER NOT NULL,
    SearchTagId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (FormulaId)   REFERENCES Formulas(Id),
    FOREIGN KEY (SearchTagId) REFERENCES SearchTags(Id)
);
GO

CREATE TABLE Products (
    Id                 UNIQUEIDENTIFIER PRIMARY KEY,
    Name               NVARCHAR(255)   NOT NULL,
    Description        NVARCHAR(3000)  NULL,
    Round              INT             NOT NULL,
    Revenue            FLOAT           NOT NULL,
    IsProfitPercentage BIT             NOT NULL,
    Amount             FLOAT           NOT NULL,
    Tax                FLOAT           NOT NULL,
    UnitSymbol         VARCHAR(10)     NOT NULL,
    UnitOf             VARCHAR(10)     NOT NULL,
    GrossPrice         FLOAT           NOT NULL,
    CreateDateTime     DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime     DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE TABLE Products_Suppliers (
    ProductId  UNIQUEIDENTIFIER NOT NULL,
    SupplierId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (ProductId)  REFERENCES Products(Id),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);
GO

CREATE TABLE Products_Discounts (
    ProductId    UNIQUEIDENTIFIER NOT NULL,
    FromQuantity INT,
    ToQuantity   INT,
    Discount     FLOAT,
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
GO

CREATE TABLE Products_SearchTags (
    ProductId   UNIQUEIDENTIFIER NOT NULL,
    SearchTagId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (ProductId)   REFERENCES Products(Id),
    FOREIGN KEY (SearchTagId) REFERENCES SearchTags(Id)
);
GO


-- ── Empaques (Packings) ───────────────────────────────────────────────────────

CREATE TABLE Packings (
    Id              UNIQUEIDENTIFIER PRIMARY KEY,
    Name            NVARCHAR(255)   NOT NULL,
    Description     NVARCHAR(3000)  NULL,
    UnitOf          NVARCHAR(50)    NOT NULL DEFAULT '',
    UnitSymbol      NVARCHAR(50)    NOT NULL DEFAULT '',
    Capacidad       FLOAT           NOT NULL DEFAULT 0,
    Price           FLOAT           NOT NULL DEFAULT 0,
    CreateDateTime  DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime  DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE TABLE Packings_Suppliers (
    PackingId  UNIQUEIDENTIFIER NOT NULL,
    SupplierId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (PackingId)  REFERENCES Packings(Id),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);
GO

CREATE TABLE Packings_SearchTags (
    PackingId   UNIQUEIDENTIFIER NOT NULL,
    SearchTagId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (PackingId)   REFERENCES Packings(Id),
    FOREIGN KEY (SearchTagId) REFERENCES SearchTags(Id)
);
GO

-- ── Presentaciones ────────────────────────────────────────────────────────────

CREATE TABLE Presentaciones (
    Id                 UNIQUEIDENTIFIER PRIMARY KEY,
    Name               NVARCHAR(255)    NOT NULL,
    Description        NVARCHAR(3000)   NULL,
    FormulaId          UNIQUEIDENTIFIER NOT NULL,
    PackingId          UNIQUEIDENTIFIER NOT NULL,
    Revenue            FLOAT            NOT NULL DEFAULT 0,
    IsProfitPercentage BIT              NOT NULL DEFAULT 1,
    Tax                FLOAT            NOT NULL DEFAULT 0,
    Round              INT              NOT NULL DEFAULT 0,
    CreateDateTime     DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime     DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (FormulaId) REFERENCES Formulas(Id),
    FOREIGN KEY (PackingId) REFERENCES Packings(Id)
);
GO

CREATE TABLE Presentaciones_Discounts (
    PresentacionId UNIQUEIDENTIFIER NOT NULL,
    FromQuantity   INT              NOT NULL,
    ToQuantity     INT              NULL,
    Discount       FLOAT            NOT NULL DEFAULT 0,
    FOREIGN KEY (PresentacionId) REFERENCES Presentaciones(Id)
);
GO

CREATE TABLE Presentaciones_SearchTags (
    PresentacionId UNIQUEIDENTIFIER NOT NULL,
    SearchTagId    UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (PresentacionId) REFERENCES Presentaciones(Id),
    FOREIGN KEY (SearchTagId)    REFERENCES SearchTags(Id)
);
GO

-- ── Administración (Empleados / UserAccounts) ─────────────────────────────────

CREATE TABLE Employees (
    Id             UNIQUEIDENTIFIER PRIMARY KEY,
    FirstName      NVARCHAR(100)   NOT NULL,
    LastName       NVARCHAR(100)   NOT NULL,
    SecondLastName NVARCHAR(100)   NOT NULL,
    Salary         DECIMAL(18,2)   NOT NULL DEFAULT 0,
    IsActive       BIT             NOT NULL DEFAULT 1,
    ReducedCcss    BIT             NOT NULL DEFAULT 0,
    Cedula         NVARCHAR(20)    NULL,
    Celular        NVARCHAR(20)    NULL,
    HireDate       DATETIME2       NULL,
    ExitDate       DATETIME2       NULL,
    CreateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);
GO

-- One account per employee (1:1). Access stores the AccessLevel enum as an int.
CREATE TABLE UserAccounts (
    Id             UNIQUEIDENTIFIER PRIMARY KEY,
    UserName       NVARCHAR(100)    NOT NULL,
    EmployeeId     UNIQUEIDENTIFIER NOT NULL UNIQUE,
    Password       NVARCHAR(50)     NULL,
    Access         INT              NOT NULL,
    CreateDateTime DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
);
GO

-- Employee absences (1:many — many absences per employee).
CREATE TABLE Ausencias (
    Id             UNIQUEIDENTIFIER PRIMARY KEY,
    EmployeeId     UNIQUEIDENTIFIER NOT NULL,
    Days           DECIMAL(18,2)    NOT NULL DEFAULT 0,
    Date           DATE             NOT NULL,
    CreateDateTime DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
);
GO


-- ============================================================
-- SECTION 2b: INDEXES
--
-- Every junction table was a heap with no index at all. Both of their
-- columns are filtered in both directions, and GetListAsync runs the
-- sub-table SELECT once per row (ParallelRequestAsync), so loading a list
-- scanned each link table N times.
--
-- Nonclustered only. On the junction tables specifically, no PRIMARY KEY
-- and no UNIQUE, deliberately: the handlers DELETE every child row and
-- re-INSERT it inside one transaction (AddRowsAsync), so a uniqueness
-- constraint would add nothing and a PK would change the physical layout.
--
-- Guarded individually so this section can be re-run on its own, or
-- against a database that already has some of them. Unqualified table
-- names per the no-dbo rule in .github/CODE_STANDARDS.md.
--
-- ------------------------------------------------------------
-- CONSTRAINTS IN C#. PERFORMANCE IN SQL.
--
-- Every index in this file exists for speed, never to enforce a rule.
-- Uniqueness -- supplier/material/packing/product/formula/presentacion
-- names, UserName, cedula, one ausencia per employee per date -- is
-- enforced ONLY in the service layer: BaseService.DuplicateNameAsync and
-- EmpleadosService. Decided 2026-08-03.
--
-- A SECTION 2c used to add UNIQUE indexes underneath those checks as a
-- backstop. It was removed: the app is single-user (doc/39 §15.9), so the
-- race it guarded cannot happen, and duplicating one rule across two
-- layers meant two places to read and keep in step.
--
-- So do NOT add a UNIQUE index here to "back up" a service check. If a
-- uniqueness rule needs to change, it changes in C# and nowhere else.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Materials_SearchTags_MaterialId'
                 AND object_id = OBJECT_ID('Materials_SearchTags'))
    CREATE INDEX IX_Materials_SearchTags_MaterialId
        ON Materials_SearchTags (MaterialId, SearchTagId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Materials_SearchTags_SearchTagId'
                 AND object_id = OBJECT_ID('Materials_SearchTags'))
    CREATE INDEX IX_Materials_SearchTags_SearchTagId
        ON Materials_SearchTags (SearchTagId, MaterialId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Materials_Suppliers_MaterialId'
                 AND object_id = OBJECT_ID('Materials_Suppliers'))
    CREATE INDEX IX_Materials_Suppliers_MaterialId
        ON Materials_Suppliers (MaterialId, SupplierId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Materials_Suppliers_SupplierId'
                 AND object_id = OBJECT_ID('Materials_Suppliers'))
    CREATE INDEX IX_Materials_Suppliers_SupplierId
        ON Materials_Suppliers (SupplierId, MaterialId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Suppliers_SearchTags_SupplierId'
                 AND object_id = OBJECT_ID('Suppliers_SearchTags'))
    CREATE INDEX IX_Suppliers_SearchTags_SupplierId
        ON Suppliers_SearchTags (SupplierId, SearchTagId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Suppliers_SearchTags_SearchTagId'
                 AND object_id = OBJECT_ID('Suppliers_SearchTags'))
    CREATE INDEX IX_Suppliers_SearchTags_SearchTagId
        ON Suppliers_SearchTags (SearchTagId, SupplierId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Formulas_SearchTags_FormulaId'
                 AND object_id = OBJECT_ID('Formulas_SearchTags'))
    CREATE INDEX IX_Formulas_SearchTags_FormulaId
        ON Formulas_SearchTags (FormulaId, SearchTagId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Formulas_SearchTags_SearchTagId'
                 AND object_id = OBJECT_ID('Formulas_SearchTags'))
    CREATE INDEX IX_Formulas_SearchTags_SearchTagId
        ON Formulas_SearchTags (SearchTagId, FormulaId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Products_Suppliers_ProductId'
                 AND object_id = OBJECT_ID('Products_Suppliers'))
    CREATE INDEX IX_Products_Suppliers_ProductId
        ON Products_Suppliers (ProductId, SupplierId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Products_Suppliers_SupplierId'
                 AND object_id = OBJECT_ID('Products_Suppliers'))
    CREATE INDEX IX_Products_Suppliers_SupplierId
        ON Products_Suppliers (SupplierId, ProductId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Products_SearchTags_ProductId'
                 AND object_id = OBJECT_ID('Products_SearchTags'))
    CREATE INDEX IX_Products_SearchTags_ProductId
        ON Products_SearchTags (ProductId, SearchTagId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Products_SearchTags_SearchTagId'
                 AND object_id = OBJECT_ID('Products_SearchTags'))
    CREATE INDEX IX_Products_SearchTags_SearchTagId
        ON Products_SearchTags (SearchTagId, ProductId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Packings_Suppliers_PackingId'
                 AND object_id = OBJECT_ID('Packings_Suppliers'))
    CREATE INDEX IX_Packings_Suppliers_PackingId
        ON Packings_Suppliers (PackingId, SupplierId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Packings_Suppliers_SupplierId'
                 AND object_id = OBJECT_ID('Packings_Suppliers'))
    CREATE INDEX IX_Packings_Suppliers_SupplierId
        ON Packings_Suppliers (SupplierId, PackingId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Packings_SearchTags_PackingId'
                 AND object_id = OBJECT_ID('Packings_SearchTags'))
    CREATE INDEX IX_Packings_SearchTags_PackingId
        ON Packings_SearchTags (PackingId, SearchTagId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Packings_SearchTags_SearchTagId'
                 AND object_id = OBJECT_ID('Packings_SearchTags'))
    CREATE INDEX IX_Packings_SearchTags_SearchTagId
        ON Packings_SearchTags (SearchTagId, PackingId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Presentaciones_SearchTags_PresentacionId'
                 AND object_id = OBJECT_ID('Presentaciones_SearchTags'))
    CREATE INDEX IX_Presentaciones_SearchTags_PresentacionId
        ON Presentaciones_SearchTags (PresentacionId, SearchTagId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Presentaciones_SearchTags_SearchTagId'
                 AND object_id = OBJECT_ID('Presentaciones_SearchTags'))
    CREATE INDEX IX_Presentaciones_SearchTags_SearchTagId
        ON Presentaciones_SearchTags (SearchTagId, PresentacionId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Formulas_Materials_FormulaId'
                 AND object_id = OBJECT_ID('Formulas_Materials'))
    CREATE INDEX IX_Formulas_Materials_FormulaId
        ON Formulas_Materials (FormulaId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Formulas_Materials_MaterialId'
                 AND object_id = OBJECT_ID('Formulas_Materials'))
    CREATE INDEX IX_Formulas_Materials_MaterialId
        ON Formulas_Materials (MaterialId, FormulaId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Suppliers_Contact_SupplierId'
                 AND object_id = OBJECT_ID('Suppliers_Contact'))
    CREATE INDEX IX_Suppliers_Contact_SupplierId
        ON Suppliers_Contact (SupplierId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Products_Discounts_ProductId'
                 AND object_id = OBJECT_ID('Products_Discounts'))
    CREATE INDEX IX_Products_Discounts_ProductId
        ON Products_Discounts (ProductId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Presentaciones_Discounts_PresentacionId'
                 AND object_id = OBJECT_ID('Presentaciones_Discounts'))
    CREATE INDEX IX_Presentaciones_Discounts_PresentacionId
        ON Presentaciones_Discounts (PresentacionId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Presentaciones_FormulaId'
                 AND object_id = OBJECT_ID('Presentaciones'))
    CREATE INDEX IX_Presentaciones_FormulaId
        ON Presentaciones (FormulaId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Presentaciones_PackingId'
                 AND object_id = OBJECT_ID('Presentaciones'))
    CREATE INDEX IX_Presentaciones_PackingId
        ON Presentaciones (PackingId);
GO
