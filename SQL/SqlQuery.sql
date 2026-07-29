-- ============================================================
-- Filtec Database Setup
-- Includes: Database, Login, Tables, Daily Backup at 8:00 AM
-- ============================================================


-- ============================================================
-- SECTION 1: CREATE DATABASE & LOGIN
-- ============================================================

-- Create the database
CREATE DATABASE Filtec;
GO

-- Create the login (server level)
CREATE LOGIN Filtec WITH PASSWORD = 'MyPass@word';
GO

-- Switch to the new database
USE Filtec;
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
-- SECTION 3: DAILY AUTO-BACKUP — Every day at 08:00 AM
-- Docker path : /var/opt/mssql/backups/Filtec_YYYYMMDD.bak
-- Windows path: C:\SqlBackups\Filtec_YYYYMMDD.bak
-- ============================================================

USE msdb;
GO

-- Remove existing job if it already exists (for re-runs)
IF EXISTS (
    SELECT 1 FROM msdb.dbo.sysjobs WHERE name = N'Filtec_DailyBackup'
)
BEGIN
    EXEC msdb.dbo.sp_delete_job @job_name = N'Filtec_DailyBackup';
END
GO

-- Create the job
EXEC msdb.dbo.sp_add_job
    @job_name              = N'Filtec_DailyBackup',
    @enabled               = 1,
    @description           = N'Daily full backup of Filtec at 08:00 AM. Docker: /var/opt/mssql/backups/ | Windows: C:\SqlBackups\',
    @notify_level_eventlog = 2;  -- Log on failure
GO

-- Add the backup step
EXEC msdb.dbo.sp_add_jobstep
    @job_name          = N'Filtec_DailyBackup',
    @step_name         = N'BackupFiltecDB',
    @step_id           = 1,
    @subsystem         = N'TSQL',
    @command           = N'
DECLARE @BackupPath NVARCHAR(500);
SET @BackupPath = N''/var/opt/mssql/backups/Filtec_''
    + CONVERT(NVARCHAR(8), GETDATE(), 112)   -- YYYYMMDD
    + N''.bak'';

BACKUP DATABASE [Filtec]
TO DISK = @BackupPath
WITH
    FORMAT,
    INIT,
    NAME        = N''Filtec Full Backup'',
    COMPRESSION,
    STATS       = 10;
',
    @on_success_action = 1,  -- Quit with success
    @on_fail_action    = 2;  -- Quit with failure
GO

-- Create the daily schedule at 08:00 AM
EXEC msdb.dbo.sp_add_schedule
    @schedule_name     = N'DailyAt8AM',
    @freq_type         = 4,       -- Daily
    @freq_interval     = 1,       -- Every 1 day
    @active_start_time = 080000;  -- 08:00:00 AM
GO

-- Attach the schedule to the job
EXEC msdb.dbo.sp_attach_schedule
    @job_name      = N'Filtec_DailyBackup',
    @schedule_name = N'DailyAt8AM';
GO

-- Assign job to the local server
EXEC msdb.dbo.sp_add_jobserver
    @job_name    = N'Filtec_DailyBackup',
    @server_name = N'(local)';
GO

-- ============================================================
-- Done! The job "Filtec_DailyBackup" will run every day at
-- 08:00 AM and save to:
--   Docker path : /var/opt/mssql/backups/Filtec_YYYYMMDD.bak
--   Windows path: C:\SqlBackups\Filtec_YYYYMMDD.bak
-- ============================================================