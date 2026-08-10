-- ============================================================
-- Filtec Database DESTROY Script
-- ⚠️  THIS IS IRREVERSIBLE — ALL DATA WILL BE LOST
--
-- DbName is REQUIRED and has no default, for the same reason SqlQuery.sql has
-- none: an in-script :setvar takes precedence OVER -v, so a default here would
-- silently ignore "-v DbName=Filtec_QA" and drop the DEV database instead.
-- There is no undo.
--
--   sqlcmd -S localhost -U sa -P '...' -C -i SqlQueryDestroy.sql -v DbName=Filtec_QA
--
-- Use -i rather than piped stdin, or :setvar and :on error exit are ignored.
-- ============================================================

-- ":on error exit" is what actually catches a forgotten -v: sqlcmd reports
-- "'DbName' scripting variable not defined." and exits 1 before any batch runs.
-- Without it, sqlcmd merely warns and carries on, and the script would look for a
-- database literally named $(DbName), print "not found, skipping" for every step,
-- and exit 0 — looking like a success. Verified: exit 1, both databases untouched.
:on error exit

-- Defence in depth only; unreachable for the undefined case (see above). Covers a
-- variable that is defined but whose value still contains a dollar-paren.
--
-- Built with CHAR(36) + CHAR(40) instead of writing those two characters literally:
-- sqlcmd expands variables in a TEXT pass BEFORE the batch is parsed, and does not
-- care that the text sits inside a string literal. The literal form made sqlcmd try
-- to expand it and die with "Syntax error ... near command '%'" — which broke this
-- entire script from 833ced3 until 2026-07-30. Do not "simplify" this back.
IF '$(DbName)' LIKE '%' + CHAR(36) + CHAR(40) + '%'
    THROW 50000, 'DbName looks unexpanded. Re-run with -v DbName=Filtec', 1;
GO


-- STEP 1: Remove the backup job & schedule
--
-- Only the primary database has one (SqlBackupJob.sql is never run for the QA
-- database), so tearing down Filtec_QA must not delete the dev backup job.
USE msdb;
GO

IF '$(DbName)' = 'Filtec' AND EXISTS (
    SELECT 1 FROM msdb.dbo.sysjobs WHERE name = N'Filtec_DailyBackup'
)
BEGIN
    EXEC msdb.dbo.sp_delete_job
        @job_name                = N'Filtec_DailyBackup',
        @delete_unused_schedule  = 1;
    PRINT 'Backup job [Filtec_DailyBackup] dropped.';
END
ELSE
    PRINT 'No backup job to drop for [$(DbName)], skipping.';
GO


-- STEP 2: Drop the database (takes everything with it — tables, users, data)
USE master;
GO

IF EXISTS (
    SELECT 1 FROM sys.databases WHERE name = N'$(DbName)'
)
BEGIN
    -- SINGLE_USER WITH ROLLBACK IMMEDIATE kicks off any open connection; DROP
    -- fails outright while the app or the QA harness still holds one.
    ALTER DATABASE [$(DbName)] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [$(DbName)];
    PRINT 'Database [$(DbName)] dropped.';
END
ELSE
    PRINT 'Database [$(DbName)] not found, skipping.';
GO


-- STEP 3: Drop the server-level login
--
-- The login is shared by both databases, so it must outlive the first teardown.
-- Dropping it while the other database still exists would leave that database
-- with an orphaned user and lock the app out of it.
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'Filtec')
BEGIN
    IF EXISTS (SELECT 1 FROM sys.databases WHERE name IN (N'Filtec', N'Filtec_QA'))
        PRINT 'Login [Filtec] kept — still used by a remaining database.';
    ELSE
    BEGIN
        DROP LOGIN Filtec;
        PRINT 'Login [Filtec] dropped (last database is gone).';
    END
END
ELSE
    PRINT 'Login [Filtec] not found, skipping.';
GO

-- ============================================================
-- Done. Rebuild with:
--   sqlcmd ... -f 65001 -i SqlQuery.sql -v DbName=$(DbName)
-- ============================================================
