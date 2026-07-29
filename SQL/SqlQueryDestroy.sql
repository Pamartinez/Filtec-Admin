-- ============================================================
-- Filtec Database DESTROY Script
-- ⚠️  THIS IS IRREVERSIBLE — ALL DATA WILL BE LOST
-- ============================================================
 
 
-- STEP 1: Remove the backup job & schedule
USE msdb;
GO
 
IF EXISTS (
    SELECT 1 FROM msdb.dbo.sysjobs WHERE name = N'Filtec_DailyBackup'
)
BEGIN
    EXEC msdb.dbo.sp_delete_job
        @job_name                = N'Filtec_DailyBackup',
        @delete_unused_schedule  = 1;
    PRINT 'Backup job [Filtec_DailyBackup] dropped.';
END
ELSE
    PRINT 'Backup job not found, skipping.';
GO
 
 
-- STEP 2: Drop the database (takes everything with it — tables, users, data)
USE master;
GO
 
IF EXISTS (
    SELECT 1 FROM sys.databases WHERE name = N'Filtec'
)
BEGIN
    ALTER DATABASE Filtec SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Filtec;
    PRINT 'Database [Filtec] dropped.';
END
ELSE
    PRINT 'Database [Filtec] not found, skipping.';
GO
 
 
-- STEP 3: Drop the server-level login
IF EXISTS (
    SELECT 1 FROM sys.server_principals WHERE name = N'Filtec'
)
BEGIN
    DROP LOGIN Filtec;
    PRINT 'Login [Filtec] dropped.';
END
ELSE
    PRINT 'Login [Filtec] not found, skipping.';
GO
 
-- ============================================================
-- Done.
-- ============================================================