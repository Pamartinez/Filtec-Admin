-- ============================================================
-- DAILY AUTO-BACKUP — Every day at 08:00 AM
--
-- Writes to /var/opt/mssql/backups/Filtec_YYYYMMDD.bak, which is bind-mounted to the host in
-- both environments: BACKUPS_PATH by docker-compose.yml, C:\filtec\backups by the local
-- `docker run` container. A container without that mount keeps the .bak inside the sqldata
-- volume instead — get them out with:
--   docker cp sqlserver:/var/opt/mssql/backups D:\SqlBackups
--
-- Lives in its own file rather than in SqlQuery.sql because the msdb stored
-- procedures each need their own batch, and an IF cannot span GO — so there is
-- no way to conditionally skip this for Filtec_QA from inside that script.
-- Deliberately not registered for Filtec_QA: the QA database is wiped and
-- reseeded on every run, so backing it up is pointless.
--
-- Requires MSSQL_AGENT_ENABLED=true on the container, or the job is created
-- but never fires.
--
--   sqlcmd -S localhost -U sa -P '...' -C -i SqlBackupJob.sql
--
-- Idempotent: drops the job and its schedule first.
-- ============================================================

:on error exit

USE msdb;
GO

-- @delete_unused_schedule = 1 matters. Dropping the job leaves DailyAt8AM
-- orphaned but still present, and sp_add_schedule below would then fail with
-- "already exists" — so a second run of this file would break without it.
IF EXISTS (
    SELECT 1 FROM msdb.dbo.sysjobs WHERE name = N'Filtec_DailyBackup'
)
BEGIN
    EXEC msdb.dbo.sp_delete_job
        @job_name                = N'Filtec_DailyBackup',
        @delete_unused_schedule  = 1;
END
GO

-- Create the job
EXEC msdb.dbo.sp_add_job
    @job_name              = N'Filtec_DailyBackup',
    @enabled               = 1,
    @description           = N'Daily full backup of Filtec at 08:00 AM to /var/opt/mssql/backups/, bind-mounted to BACKUPS_PATH on the host by docker-compose.yml.',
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
-- Done. Filtec_DailyBackup runs daily at 08:00 and writes
--   /var/opt/mssql/backups/Filtec_YYYYMMDD.bak
--
-- FORMAT, INIT plus a YYYYMMDD name means one file per day, overwritten only if
-- the job runs twice the same day. Nothing prunes old files and there is no
-- CHECKSUM verify — retention is unsolved (doc/40-sql-server-docker.md).
--
-- Run it on demand with:
--   EXEC msdb.dbo.sp_start_job @job_name = N'Filtec_DailyBackup';
-- ============================================================