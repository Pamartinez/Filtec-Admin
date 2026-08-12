-- ============================================================
-- DAILY AUTO-BACKUP — Every day at 08:00 AM, keeping the last 30 days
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

-- No COMPRESSION: Express rejects it outright with Msg 1844 and the whole BACKUP fails.
-- Costs about 5x the file size (552 KB -> 2.9 MB when measured), which at 30 days is ~88 MB.
BACKUP DATABASE [Filtec]
TO DISK = @BackupPath
WITH
    FORMAT,
    INIT,
    NAME        = N''Filtec Full Backup'',
    STATS       = 10;
',
    @on_success_action = 3,  -- Go to the next step (retention)
    @on_fail_action    = 2;  -- Quit with failure
GO

-- Retention: keep 30 days, delete older
--
-- Deletes by the YYYYMMDD in the filename, not by the file's mtime, so a .bak copied or restored
-- into the folder keeps the age its name claims. Only Filtec_<8 digits>.bak directly in the folder
-- is ever considered — other names, and subfolders, are left alone.
--
-- xp_delete_file is undocumented but verified on this image (2022-latest, Linux) and, importantly,
-- on the Windows bind mount. It refuses files whose header is not a backup, which is a second
-- guard on top of the name pattern. It needs sysadmin, which the Agent account has.
--
-- Its failures cannot be trapped: on a refusal TRY/CATCH does not fire and @@ERROR stays 0,
-- because the error goes straight to the message stream. So success is measured by re-listing the
-- folder afterwards, never by the absence of an error.
EXEC msdb.dbo.sp_add_jobstep
    @job_name          = N'Filtec_DailyBackup',
    @step_name         = N'PurgeOldBackups',
    @step_id           = 2,
    @subsystem         = N'TSQL',
    @command           = N'
DECLARE @RetentionDays INT = 30;

DECLARE @Cutoff DATE = CAST(DATEADD(DAY, -@RetentionDays, GETDATE()) AS DATE);
DECLARE @Path   NVARCHAR(500);
DECLARE @Name   NVARCHAR(260);

CREATE TABLE #Viejos (RutaCompleta NVARCHAR(500), Nombre NVARCHAR(260));

INSERT INTO #Viejos (RutaCompleta, Nombre)
SELECT full_filesystem_path, file_or_directory_name
FROM   sys.dm_os_enumerate_filesystem(N''/var/opt/mssql/backups'', N''Filtec_*.bak'')
WHERE  is_directory = 0
  -- Passing a pattern makes dm_os_enumerate_filesystem recurse. Without level = 0 a .bak moved
  -- into a subfolder to keep it past the cutoff gets deleted there.
  AND  level = 0
  AND  file_or_directory_name LIKE ''Filtec[_][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9].bak''
  AND  TRY_CONVERT(DATE, SUBSTRING(file_or_directory_name, 8, 8), 112) < @Cutoff;

DECLARE @Candidatos INT = (SELECT COUNT(*) FROM #Viejos);

DECLARE archivos CURSOR LOCAL FAST_FORWARD FOR SELECT RutaCompleta, Nombre FROM #Viejos;
OPEN archivos;
FETCH NEXT FROM archivos INTO @Path, @Name;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT ''Deleting '' + @Name;
    EXEC master.sys.xp_delete_file 0, @Path;
    FETCH NEXT FROM archivos INTO @Path, @Name;
END

CLOSE archivos;
DEALLOCATE archivos;
DROP TABLE #Viejos;

DECLARE @Quedan INT = (
    SELECT COUNT(*)
    FROM   sys.dm_os_enumerate_filesystem(N''/var/opt/mssql/backups'', N''Filtec_*.bak'')
    WHERE  is_directory = 0
      AND  level = 0
      AND  file_or_directory_name LIKE ''Filtec[_][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9].bak''
      AND  TRY_CONVERT(DATE, SUBSTRING(file_or_directory_name, 8, 8), 112) < @Cutoff);

PRINT ''Retention '' + CAST(@RetentionDays AS VARCHAR(10)) + '' days, cutoff ''
    + CONVERT(VARCHAR(10), @Cutoff, 120) + '', candidates '' + CAST(@Candidatos AS VARCHAR(10))
    + '', deleted '' + CAST(@Candidatos - @Quedan AS VARCHAR(10));

IF @Quedan > 0
    RAISERROR(N''%d file(s) past the cutoff could not be deleted. xp_delete_file refuses anything whose header is not a SQL Server backup, so this is normally a corpse left by a failed BACKUP. Remove it by hand from the backups folder.'', 16, 1, @Quedan);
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
-- the job runs twice the same day. Step 2 keeps the last 30. There is still no
-- CHECKSUM verify (doc/40-sql-server-docker.md).
--
-- Run it on demand with:
--   EXEC msdb.dbo.sp_start_job @job_name = N'Filtec_DailyBackup';
-- ============================================================