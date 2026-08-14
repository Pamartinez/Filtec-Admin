# SQL Server in Docker — local setup and deployment requirements

How the local SQL Server container is set up, how the two databases are provisioned, and what a future
containerised deployment has to satisfy.

> **No YAML here, deliberately.** Writing the compose files is a separate planning task. This file is
> the written spec that work should build from, so the requirements don't have to be re-derived from a
> running container. Everything below was verified against the live container, not copied from
> documentation.

---

## 1. The container as it exists

Created by a bare `docker run` — there is no compose file and no labels.

| | |
|---|---|
| Image | `mcr.microsoft.com/mssql/server:2022-latest` |
| Version | 16.0.4260.1, SQL Server 2022 RTM-CU25-GDR, **Developer Edition**, Ubuntu 22.04.5 LTS |
| Container name | `sqlserver` |
| Port | `1433:1433`, bound on `0.0.0.0` and `::` |
| Volume | named volume `sqldata` → `/var/opt/mssql` (read-write) |
| Bind mount | `C:/filtec/backups` → `/var/opt/mssql/backups` (added 2026-08-12) |
| Restart policy | `always` |
| Server collation | `SQL_Latin1_General_CP1_CI_AS` |

Four environment variables are user-set:

```
ACCEPT_EULA=Y
MSSQL_SA_PASSWORD=Admin@1234
MSSQL_PID=developer
MSSQL_AGENT_ENABLED=true
```

`MSSQL_RPC_PORT=135` and `CONFIG_EDGE_BUILD=` also appear in `docker inspect` — those come from the
image, not from the run command, so a deployment does not need to set them.

### Recreating it (the only way to change a mount)

A bind mount cannot be added to an existing container, so the backups mount required a full
stop/remove/recreate on 2026-08-12. **No data is lost** — the databases live in the `sqldata` volume,
not in the container. Copy the existing `.bak` files out first: the bind mount *shadows*
`/var/opt/mssql/backups` in the volume, so anything already there disappears from view and looks
deleted.

```powershell
docker cp sqlserver:/var/opt/mssql/backups/. C:\filtec\backups
docker stop sqlserver; docker rm sqlserver
docker run -d --name sqlserver --restart always -p 1433:1433 `
    -v sqldata:/var/opt/mssql `
    -v C:/filtec/backups:/var/opt/mssql/backups `
    -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=Admin@1234 `
    -e MSSQL_PID=developer -e MSSQL_AGENT_ENABLED=true `
    mcr.microsoft.com/mssql/server:2022-latest
```

Forward slashes in the Windows path — `C:\filtec\backups` is parsed as a volume name, not a path.

**On the deploy machine this is never run by hand.** `docker-compose.yml` declares the same mount from
the first `up`, and `scripts/init-infra.ps1` creates `C:\filtec\backups`. The shadowing trap still
applies there if the mount is ever *changed* later: `docker compose up -d` recreates the container when
the spec changes, so copy the volume-side files out before editing that line.

**The container clock is UTC; Windows here is UTC−6.** This is not cosmetic — see §5 for what it does
to the backup schedule.

### Logins

| Login | Password | Used by |
|---|---|---|
| `sa` | `Admin@1234` | provisioning scripts only |
| `Filtec` | `MyPass@word` | the app and the QA harness, `db_owner` in both databases |

`Filtec` is created at server level by `SqlQuery.sql` and mapped into whichever database that run
targets.

---

## 2. The two databases

| Database | Owner | Contents |
|---|---|---|
| `Filtec` | dev / manual use | one employee + one login from `SqlSeed.sql`; every catalogue empty |
| `Filtec_QA` | the Playwright suite | wiped and reseeded on **every** run |

**Never point the harness at `Filtec`.** It truncates everything at the start of each run, so a
misconfigured connection string destroys dev data. This mirrors the isolated `qa/.run/db` folder the
JSON harness already uses — same isolation principle, different backend.

Both were built from the same DDL and verified to match: **23 tables and 25 `IX_` indexes each, and no
`UX_` unique indexes** (there were 4; they were removed on 2026-08-03 — see below).

Counting the indexes needs care. A naive `WHERE name LIKE 'IX_%'` returns **27**, because SQL Server's
own `backup_metadata_store` carries two indexes that happen to follow the same naming convention
(`IX_backup_metadata_uuid`, `IX_backup_metadata_type_finish_date`). The name prefix does not distinguish
them — `is_ms_shipped` does:

```sql
SELECT COUNT(*)
FROM   sys.indexes i
JOIN   sys.objects o ON o.object_id = i.object_id
WHERE  i.name LIKE 'IX_%' AND o.is_ms_shipped = 0;   -- 25

SELECT name FROM sys.indexes WHERE name LIKE 'UX[_]%' ORDER BY name;   -- 0
```

### Uniqueness: SECTION 2c removed 2026-08-03 — constraints in C#, performance in SQL

`UX_Materials_Name`, `UX_SearchTags_Name`, `UX_UserAccounts_UserName` and `UX_Employees_Cedula` existed
from 2026-07-29 as a backstop under the service-layer checks. Six more (`Suppliers`, `Packings`,
`Products`, `Formulas`, `Presentaciones` names and `Ausencias(EmployeeId, Date)`) were briefly added on
2026-08-03 to make that coverage consistent, then **all ten were dropped the same day.**

The backstop rested on two arguments and neither survived review:

- **The race** — two saves passing the check and both inserting. But the app is single-user, and §15.9
  already refuses optimistic concurrency on exactly that basis. Arguing a race here while rejecting
  concurrency control elsewhere was incoherent.
- **Direct database writes** bypassing the app. Real, but it means a hand-written `INSERT` in SSMS or a
  bug in `SqlSeed.sql` — deliberate operator actions in a controlled environment, with no import feature
  in the product.

Against that, keeping them cost a genuine thing: one rule (uniqueness) enforced in two layers, so every
change had to be made twice and kept in step. Uniqueness is now **only** in
`BaseService.DuplicateNameAsync` and `EmpleadosService`.

The 25 `IX_` indexes are untouched and are **not** the same decision. They enforce nothing — they exist
so tag-filter joins and FK checks seek instead of scan, which no amount of C# can substitute for.

What removal also cleaned up: `UX_Employees_Cedula` was a **filtered** index (`WHERE Cedula IS NOT NULL`,
because `Cedula` is nullable and SQL Server treats `NULL` as a value, so a plain unique index would have
allowed exactly one employee without a cédula). Filtered indexes need `SET QUOTED_IDENTIFIER ON` — which
sqlcmd connects with OFF — both to create *and* to INSERT into the table afterwards, failing with
`Msg 1934` whose text names indexed views and spatial indexes and never the real cause. With the index
gone that requirement is gone. `SqlSeed.sql` keeps the `SET` anyway, since it is free and correct.

**Do not add a `UNIQUE` index to back up a service check.** If a uniqueness rule changes, it changes in
C# and nowhere else.
  **The app and the QA harness are unaffected:** SqlClient sets it ON by default, and the Node `mssql`
  driver was verified to report `SESSIONPROPERTY('QUOTED_IDENTIFIER') = 1` and to insert into `Employees`
  successfully. This is a sqlcmd-only quirk, so it bites scripts and nothing else.

The collation is `SQL_Latin1_General_CP1_CI_AS` — case-**in**sensitive, which matches the services'
`StringComparison.OrdinalIgnoreCase`. Verified: an insert differing only in case is rejected. Moving the
database to a CS collation would put the two layers out of step.

**Changing the schema: add a migration. `SqlQuery.sql` is frozen.**

The old rule here was "destroy and recreate, do not append", and it rested on an explicit premise:
*the database exists nowhere but this machine — no client, no deployment*. **That premise expired on
2026-08-13**, when the deployment machine went live. Destroying and recreating is data loss now, and
`Deploy DB` could not do it anyway: it skips the schema step whenever `Filtec` exists, because
`SqlQuery.sql` has no guard on its `CREATE DATABASE`.

So the truth is no longer `SqlQuery.sql` alone. **It is the baseline plus the migrations**, and a fresh
database is built by replaying both. That is deliberate: it makes drift between the two impossible by
construction, which the previous arrangement — a hand-written `ALTER` in production and a `CREATE` in
`SqlQuery.sql`, with nothing comparing them — did not.

| Piece | Role |
|---|---|
| `SqlQuery.sql` | Baseline, version **0**. Frozen; not edited for a schema change |
| `SqlSchemaVersion.sql` | Creates `dbo.SchemaVersion` and records the baseline. **Idempotent**, so databases that predate migrations get the table without being recreated |
| `SQL/migrations/NNN-*.sql` | One file per change, applied in numeric order, recorded once. Conventions in `SQL/migrations/README.md` |

`db-init` now runs six steps: baseline (skipped if the database exists) → version table → migrations →
login password → seed → backup job.

**Two implementation details worth keeping:**

- **The loop checks each version individually, not `MAX(Version)`.** With `MAX`, a migration added later
  with a *lower* number than one already applied would be skipped forever and in silence. Verified: with
  `MAX = 3` and version 2 missing, the per-version check re-applies exactly `002` and nothing else.
- **`-d Filtec`, never `USE Filtec` inside the query.** `USE` prints `Changed database context to...`,
  which lands in the captured output, so the comparison against `"0"` was always unequal and the loop
  skipped **every** migration while reporting success. This was a real bug, caught in testing.

**Migrations must be idempotent.** A migration that fails halfway does not get its version recorded, so
the next run re-applies it from the top. Guard everything with `IF COL_LENGTH(...) IS NULL` /
`IF OBJECT_ID(...) IS NULL`. Verified: a deliberately broken migration aborts with exit 1 and leaves the
recorded version untouched.

**The code deploy refuses to run against a stale schema.** `deploy.yml` compares the highest migration
number in the commit against `MAX(Version)` in the database and fails with a clear message if the database
is behind — because that failure is otherwise silent: green deploy, then `Invalid column name` on the first
page that touches the change.

**Re-baselining** — regenerating `SqlQuery.sql` from a live database and emptying `migrations/` — is a
deliberate act, never automatic, and requires every machine to be up to date first. See the README.

```
SqlQueryDestroy.sql -v DbName=Filtec_QA      # DbName is REQUIRED, no default
SqlQueryDestroy.sql -v DbName=Filtec
SqlQuery.sql        -v DbName=Filtec         # the same DDL builds both
SqlQuery.sql        -v DbName=Filtec_QA
SqlSeed.sql                                  # NO -v: hardcoded to Filtec on purpose
SqlBackupJob.sql                             # Filtec only
```

`SqlQueryDestroy.sql` keeps the shared `Filtec` login alive until the last database is gone, and only
removes the backup job when `DbName = 'Filtec'`. Both were verified end to end on 2026-07-30.

**Test the build against a throwaway name first.** `SqlQuery.sql -v DbName=Filtec_Probe` proves the script
works while the real databases still exist — worth the 10 seconds, because a broken script after a
teardown leaves nothing to fall back on.

**Never write `$(` inside a string literal.** sqlcmd expands variables in a **text pass before the batch
is parsed**, and does not care that the text sits inside quotes. Both scripts carried an unexpanded-variable
guard written as:

```sql
IF '$(DbName)' LIKE '%$(%'      -- Sqlcmd: Error: Syntax error ... near command '%'
```

which made `SqlQuery.sql` and `SqlQueryDestroy.sql` **fail to run at all** from `833ced3` until
2026-07-30 — the guard was added after the last time either script was executed, so nothing caught it.
Both now build the pattern from `CHAR(36) + CHAR(40)`. Do not "simplify" that back.

The real protection against a forgotten `-v` is not that guard anyway: it is `:on error exit` plus the
deliberate absence of a `:setvar DbName` default. Verified — no `-v` gives
`'DbName' scripting variable not defined.` and exit 1 before any batch runs, so nothing is dropped.

---

## 3. Provisioning order

`SqlQuery.sql` is **not** re-runnable — it creates tables unconditionally. Run `SqlQueryDestroy.sql`
first if the database already exists. Only the index section (§2b), `SqlSeed.sql` and
`SqlBackupJob.sql` are idempotent.

Teardown takes the same required `-v DbName`, and is safe to point at one database without disturbing
the other:

```powershell
docker exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Admin@1234' `
    -C -f 65001 -i /tmp/SqlQueryDestroy.sql -v DbName=Filtec_QA
```

Two things it deliberately does not do. It only removes the backup job when `DbName = Filtec`, since
that job never exists for the QA database. And it keeps the server-level `Filtec` login as long as
*either* database still exists — dropping it on the first teardown would leave the surviving database
with an orphaned user and lock the app out. Verified: tearing down `Filtec_QA` left `Filtec`, the job
and the login all intact.

```powershell
docker cp "SQL\SqlQuery.sql" sqlserver:/tmp/SqlQuery.sql

# primary database
docker exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Admin@1234' `
    -C -f 65001 -i /tmp/SqlQuery.sql -v DbName=Filtec

# QA database, same DDL
docker exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Admin@1234' `
    -C -f 65001 -i /tmp/SqlQuery.sql -v DbName=Filtec_QA
```

Then the seed (`Filtec` only — it hardcodes `USE Filtec`), and the backup job (`Filtec` only):

```powershell
docker exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Admin@1234' -C -f 65001 -i /tmp/SqlSeed.sql
docker exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Admin@1234' -C -f 65001 -i /tmp/SqlBackupJob.sql
```

### Three sqlcmd flags that are not optional

**`-f 65001`.** Without it `Pablo Andrés` is stored as `Pablo Andr?s`. The `N'…'` literals are not
enough on their own; the codepage has to be right too.

**`-i`, not piped stdin.** `:setvar` and `:on error exit` are only honoured when sqlcmd reads a file.
`Get-Content x.sql | sqlcmd` silently ignores them.

**`-v DbName=…`, and there is no default.** `SqlQuery.sql` deliberately contains no `:setvar DbName`,
because **sqlcmd gives an in-script `:setvar` precedence over `-v`** — a default would silently swallow
`-v DbName=Filtec_QA` and re-target the primary database instead. That happened; every statement then
failed as "already exists" (Msg 1801/2714), which is loud but only by luck.

Forgetting `-v` entirely is worse, because sqlcmd only *warns* about an undefined variable and carries
on — and `CREATE DATABASE [$(DbName)]` is perfectly legal, so you get a database literally named
`$(DbName)`.

**`:on error exit` is what prevents that**, and it is the only thing that does:

```sql
:on error exit
```

With it set, sqlcmd reports `'DbName' scripting variable not defined.` and exits 1 **before any batch
runs**. Verified: exit code 1, no database created, both existing databases untouched.

Both scripts also carry an `IF '$(DbName)' LIKE '%$(%' THROW …` guard, but treat it as defence in depth
rather than the mechanism: because `:on error exit` aborts first, that batch never executes in the
forgotten-`-v` case and its friendlier message is never printed. It earns its keep only for a variable
that *is* defined but whose value still contains `$(`.

---

## 4. Why the scripts are split three ways

| File | Why it is separate |
|---|---|
| `SqlQuery.sql` | schema + login + indexes; parameterised by `DbName`, so one file builds both databases |
| `SqlSeed.sql` | seeding is independent of provisioning, and applies to `Filtec` only |
| `SqlBackupJob.sql` | **the msdb procedures each need their own batch, and an `IF` cannot span `GO`** — so there is no way to conditionally skip the job for `Filtec_QA` from inside `SqlQuery.sql` |
| `SqlQueryDestroy.sql` | teardown; also parameterised by `DbName`, so either database can be rebuilt independently |

That last one is the non-obvious constraint. It is the whole reason the job was extracted rather than
wrapped in `IF '$(DbName)' = 'Filtec'`.

---

## 5. The backups folder

The job hardcodes `/var/opt/mssql/backups/Filtec_YYYYMMDD.bak`. Since 2026-08-12 that path is a bind
mount to **`C:\filtec\backups`**, so the `.bak` files are visible live from Windows and no `docker cp`
is needed. Docker creates the target directory itself, and the mount presents as `drwxrwxrwx`, so uid
10001 can write to it — there is nothing to `mkdir` or `chown`.

Before the mount existed the directory had to be created inside the volume, without `-u root` and
without `chown`: `docker exec` defaults to user `mssql` (uid 10001) and `/var/opt/mssql` is
`drwxrwx--- root:mssql`, so it came out owned by the right account. That still applies to any container
running **without** the mount, where the only way out is a copy:

```powershell
docker cp sqlserver:/var/opt/mssql/backups D:\SqlBackups
```

### The schedule fires at 02:00 local, not 08:00

`Filtec_DailyBackup` is registered with `@active_start_time = 080000` and `@freq_type = 4` (daily).
That 08:00 is **container time, which is UTC** — so on a UTC−6 machine the backup actually runs at
**02:00 local**. The `YYYYMMDD` in the filename comes from `GETDATE()`, also UTC, so a backup taken
after 18:00 local carries the *next* day's date. Set `TZ` on the container if that matters; it is
currently unset.

> Unrelated but easy to confuse with the above: `CreateDateTime` / `UpdateDateTime` on entities are set
> by the **app**, via `DateTime.UtcNow` in `Filtec.Data.Sql/Handlers/Handler.cs` — not by the container
> clock, and not by the columns' `DEFAULT GETUTCDATE()`. Every `SqlAdd` passes both values explicitly, so
> the default only fires for a manual INSERT that omits them (`SqlSeed.sql` does). `SearchTagsHandler` used
> to omit them too, which let the server clock win there and only there — see `doc/30` item 5. The UI
> renders these UTC values without converting to local, which predates this work.

### Verified end to end

Re-verified 2026-08-12 through the bind mount: `Filtec_20260812.bak` was deleted from Windows,
`sp_start_job` recreated it at `C:\filtec\backups\Filtec_20260812.bak` (573,440 bytes), job history
reports `run_status = 1`, and `RESTORE VERIFYONLY` reports *"The backup set on file 1 is valid."*

**Always check `run_status`, never the file's existence or size** — and be aware that on the 2025 image
not even `RESTORE VERIFYONLY` is a reliable signal (see §5c).

`RESTORE HEADERONLY` reports `HasBackupChecksums = 0`, i.e. no checksum verification — see §7. Backups
are **not** compressed; that was dropped when the deployment moved to Express, which rejects
`COMPRESSION` outright — see §5b.

No equivalent job exists for `Filtec_QA`, confirmed: `sysjobs` holds exactly one row, and its step
hardcodes `BACKUP DATABASE [Filtec]`.

### Retention: 30 days, step 2 of the job

`PurgeOldBackups` runs after every successful backup and deletes `Filtec_YYYYMMDD.bak` files whose
**filename date** is older than `@RetentionDays` (30). Filename, not the file's mtime, so a `.bak`
copied or restored into the folder keeps the age its name claims. Files not matching
`Filtec_<8 digits>.bak` are never touched.

**Subfolders are safe, but only because of an explicit `level = 0`.** Passing a search pattern makes
`sys.dm_os_enumerate_filesystem` **recurse**, and `full_filesystem_path` is the item's full path, so
without that predicate a `.bak` moved into `C:\filtec\backups\archive\` — the obvious way to keep one
past the cutoff — would be deleted right there. Confirmed on the live container: a file in a subfolder
comes back at `level = 1` alongside the flat ones. That is also why archiving belongs *outside* the
backups folder anyway; the subfolder guard is a safety net, not the recommended workflow.

Three things about `xp_delete_file` that the implementation depends on, all verified on this image:

- **It works on Linux and on the Windows bind mount.** Both were probed before the step was written,
  since the bind mount is a different filesystem and is where the 2025 image failed.
- **Its failures cannot be trapped.** On a refusal, `TRY/CATCH` never fires and `@@ERROR` stays `0` —
  the error goes straight to the message stream. A first version wrapped it in `TRY/CATCH` and reported
  `deleted 3` when it had deleted 2. So the step re-lists the folder afterwards and derives the count
  from what is actually gone; **never infer success from the absence of an error here.**
- **It refuses any file whose header is not a SQL Server backup**, which is a useful second guard on top
  of the name pattern — a hand-made `Filtec_20260101.bak` containing text was left in place.

That last point has a consequence worth knowing before it happens at 02:00: a corpse `.bak` from a
failed backup matches the name pattern, cannot be deleted, and therefore **fails the job every night
until someone removes it by hand.** The step raises that explicitly rather than leaving the cryptic
`Error 22049`:

```
Retention 30 days, cutoff 2026-07-13, candidates 1, deleted 0
1 file(s) past the cutoff could not be deleted. xp_delete_file refuses anything whose header is not
a SQL Server backup, so this is normally a corpse left by a failed BACKUP. Remove it by hand.
```

Step 1 still reports `run_status = 1` in that case — the backup itself is fine, only the purge is stuck.

Verified 2026-08-12 with dated fixtures: files at `-72d` and `-31d` deleted, the file exactly *at* the
cutoff kept (the comparison is strict `<`), `Filtec_manual.bak` ignored for not matching the pattern,
and the non-backup file refused and reported. Happy path: `candidates 1, deleted 1`, job `run_status = 1`.

### If `Jobs` is empty in SSMS

The job lives in `msdb`, which is inside the `sqldata` volume — but it is only there if
`SqlBackupJob.sql` was actually run against *that* container. On 2026-08-12 this container had
`MSSQL_AGENT_ENABLED=true`, the Agent running, and still zero jobs, because the script had never been
applied; the `.bak` files present were from manual `BACKUP DATABASE` runs. Check before assuming a
scheduling problem, and connect as `sa` — the `Filtec` login has no rights in `msdb`, so under that
account SSMS shows the Agent node with no jobs under it.

```sql
SELECT name, enabled FROM msdb.dbo.sysjobs;
```

---

## 5b. Edition: Express for the deployment

`docker-compose.yml` sets `MSSQL_PID: express`, decided 2026-08-12. **Developer Edition is licensed for
development and test only**, so it cannot back the business running on this app — nothing enforces that
technically (no timer, no nag, no disabled feature; Developer is functionally identical to Enterprise),
but the terms are the terms. Express is free *and* licensed for production.

**Express in this Linux container has a working SQL Server Agent.** This contradicts the well-known
Windows behaviour and was verified rather than assumed, because the whole backup design depends on it:

```
sys.dm_server_services  →  SQL Server Agent (MSSQLSERVER) = Running
sp_add_job / sp_add_jobstep / sp_add_jobserver  →  all succeed
sp_start_job                                   →  run_status = 1
attached schedule, left to fire on its own     →  "The Job was invoked by Schedule 8 (Sch1)", run_status = 1
```

Manual start and scheduled start are different subsystems, so both were tested. `SqlQuery.sql`,
`SqlSeed.sql` and `SqlBackupJob.sql` all provision cleanly, and both job steps run green — including the
purge, since `sys.dm_os_enumerate_filesystem` and `xp_delete_file` are both available.

**The one real loss is backup compression:**

```
Msg 1844: BACKUP DATABASE WITH COMPRESSION is not supported on Express Edition (64-bit).
Msg 3013: BACKUP DATABASE is terminating abnormally.
```

Note it *fails the whole backup* rather than silently ignoring the option, so `COMPRESSION` had to come
out of `SqlBackupJob.sql`. Cost: roughly 5–7x the file size (552 KB → 2.9 MB on the same database),
so ~90 MB for 30 days of retention. Irrelevant here.

The other Express limits are far from binding: 10 GB per database against a 4 MB one, and 1 socket /
1410 MB against a single-user app. Nothing else in `SQL/` uses an edition-gated feature — checked.

**The local container is still Developer**, which is correct for a development machine and harmless now
that the script no longer compresses. The divergence is worth remembering only in one direction: an
Enterprise-only feature added locally would pass here and fail on the deployment.

---

## 5c. Why the image is pinned to `2022-latest`

`mcr.microsoft.com/mssql/server:2025-latest` was evaluated twice, on 2026-08-11 in an isolated project
and again on 2026-08-12 against the real `sqldata` volume and bind mount. **It cannot back up to a
Windows bind mount.** Every attempt ends:

```
The operating system returned the error '31(A device attached to the system is not functioning.)'
while attempting 'DiskChangeFileSize' on '/var/opt/mssql/backups/Filtec_20260812.bak'. (Error 3634)
BACKUP DATABASE is terminating abnormally. (Error 3013)
```

Backing up to the named volume (`/var/opt/mssql/data/`) succeeds every time; the same command to the
bind mount fails every time. 2022 does neither — it succeeds in both. Ruled out along the way:

- **Not `COMPRESSION`.** The plausible theory was that compression pre-allocates and then trims the file,
  and that the trim *is* `DiskChangeFileSize`. Tested: `WITH FORMAT, INIT` alone fails identically.
- **Not the upgrade path.** Both databases came up `ONLINE` on the existing volume, 23 tables, compat
  level unchanged at 160, and the Agent job survived.
- **Not a stale volume.** A completely fresh volume with an empty backups folder and a database built
  from `SqlQuery.sql` fails on its very first backup. Starting from zero does not help — the failure is
  in the write operation, not in inherited state.
- **Not this laptop.** The deploy machine is the same Docker Desktop / WSL2 / Windows bind-mount stack,
  so it would fail there too.

**What makes it dangerous rather than merely broken:** the file left behind is not corrupt. It restores
completely — `RESTORE DATABASE` succeeded, row counts matched the source, `DBCC CHECKDB` came back clean
— `RESTORE VERIFYONLY` reports *"The backup set on file 1 is valid"*, and `msdb.dbo.backupset` records it
as a finished backup. The failure happens at the very end, after all data is written, while resizing the
file. So every signal an operator would normally trust says the backup is fine, and only the job's
`run_status` says otherwise.

**And the decisive part:** step 1 fails with `@on_fail_action = 2`, so **step 2 never runs.** On 2025 the
30-day retention would never execute — files accumulate forever while the job goes red nightly.

Do not change the tag. Reconsidering it needs a CU that fixes `DiskChangeFileSize` on Docker Desktop
bind mounts; note also that the engine upgrade is one-way, since 2022 cannot reopen data files 2025 has
touched.

**It is not impossible, only not worth it.** `BACKUP` to a folder inside the volume works, and a `cp`
from there to the bind mount works (verified from inside the container). So 2025 could be made to work
with a `CmdExec` job step doing the copy — at the price of writing every backup twice, a retention pass
in two locations with two different criteria, and a job subsystem this project uses nowhere else.

---

## 6. Requirements for a future containerised deployment

The handoff to the compose planning. In rough order of risk.

**1 — Re-attach the existing `sqldata` volume as external.** Highest-risk item by a wide margin. If a
deploy tool creates its own volume instead, SQL Server comes up with an empty data directory and it
looks exactly like the databases vanished. The volume must be declared external and named `sqldata`.

**2 — `MSSQL_SA_PASSWORD` is read only when a fresh data directory is initialised.** On this instance it
is inert: the password is already baked into the existing volume. So the deployment must carry
`Admin@1234` to match reality, and changing that variable will *not* change the password. Use
`ALTER LOGIN` for that.

**3 — A bind mount cannot be added to a running container — done 2026-08-12.** Nesting a bind mount
under the `sqldata` mount point is supported and Docker creates the target directory, but the container
must be stopped, removed and recreated; see §1 for the command and the shadowing trap. The deploy path
carries the same mount in `docker-compose.yml` from the first `up`, so it is never a manual step there.

**4 — Bind mount permissions: resolved 2026-08-11.** SQL Server writes as uid 10001 (`mssql`), and the
bind mount presents as `drwxrwxrwx`, so it is writable. Verified end to end against
`docker-compose.yml`: the mount was writable from inside the container, `Filtec_DailyBackup` ran with
`run_status = 1`, and the `.bak` appeared on the Windows side. If `BACKUP` ever does fail with
`Access is denied`, probe with `touch` before assuming the DDL is at fault.

**5 — `MSSQL_AGENT_ENABLED=true` is required**, or the job is created successfully and then never fires.

**6 — Provisioning order** must be: `SqlQuery.sql` (per database) → `SqlSeed.sql` → `SqlBackupJob.sql`,
as `sa`, with `-f 65001` and `-i`. `SqlQueryDestroy.sql` first if a database already exists.

**7 — `restart: always`** matches the current container.

**8 — HTTPS does not survive containerisation as configured.** The app resolves its certificate from the
*Windows* store by Subject, which does not exist in a Linux container, and the mkcert root CA is trusted
only for the current user. Both, plus the `extra_hosts` mapping the hostname needs inside a container, are
worked through in `doc/41-https-local-certificate.md` §8 — read it before wiring certificates into an
image, since terminating TLS at a proxy instead removes most of the work.

---

## 7. Known gaps, not addressed here

- **Passwords are in the repo, deliberately, for the local container only** — `sa` / `Admin@1234` in
  this file and in every provisioning command, `Filtec` / `MyPass@word` in `appsettings.json`. These
  are throwaway credentials for a container on one developer's machine, and the committed value is what
  makes `dotnet run` and the QA harness work with no setup. **Anything shared must override them
  instead of editing the tracked file** — see SECTION 9.
- **`CHECKSUM` is not used**, so corruption is only caught at restore time. Retention *is* solved as of
  2026-08-12 — see §5.
- **`Filtec_QA` is unprotected by anything but convention** — a wrong connection string is all it takes
  to point the wiping harness at `Filtec`.
- Schema-level issues still open (money as `FLOAT`, `UnitOf`/`UnitSymbol` declared three different ways)
  are tracked in `doc/30-code-improvements.md`, not here. The missing `UNIQUE` on
  `UserAccounts.UserName` that used to be listed here is **fixed** — see SECTION 2c above.

---

## 8. Confirming the app is really on SQL

There is no backend switch any more. `Filtec.Data.Json`, the `"DataSource"` config key and the JSON
fallback branch in `Program.cs` were all deleted on 2026-07-30 — SQL Server is the only backend, so the
handlers cannot silently be anything else. What remains worth checking is that the app connected at all:

```sql
SELECT session_id, login_name, DB_NAME(database_id), program_name
FROM   sys.dm_exec_sessions WHERE login_name = 'Filtec';
```

A row with `program_name = 'Core Microsoft SqlClient Data Provider'` means the app is talking to this
server, and `DB_NAME` tells you **which database** — the one thing still easy to get wrong, since
`Filtec_QA` is one connection string away from `Filtec`. Nothing appears until the app issues its first
query, so log in first; the login itself is the query.

---

## 9. Overriding the connection string outside source control

Configuration is layered, so the committed `appsettings.json` value is a default, not a mandate. Two
ways to override it, neither of which touches a tracked file:

**Locally** — user secrets (`Filtec.Admin.csproj` declares a `UserSecretsId`; the Development
environment loads them automatically):

```bash
dotnet user-secrets --project src/Filtec.Admin   set "SqlConfiguration:ConnectionStrings:SqlServerConnection"   "Server=localhost,1433;Database=Filtec;User Id=Filtec;Password=<real>;TrustServerCertificate=True;"
```

**Anywhere else** — environment variables. `__` (double underscore) is the nesting separator:

```bash
SqlConfiguration__ConnectionStrings__SqlServerConnection="Server=...;Password=...;"
AllowedHosts="filtec.example.com"
```

`AllowedHosts` is `"*"` in the **root** `appsettings.json` because a wildcard is correct for localhost
and for the QA harness — and it has to stay that way. The production hostnames are pinned one layer up,
in `appsettings.Production.json` (both `filtectcr.admin.com` and `www.filtectcr.admin.com`), with the env
var above still winning over it.

That file also sets **`CanonicalHost`** (`www.filtectcr.admin.com`, 2026-08-12). Any allowed host that is
not the canonical one gets a 301 to it, preserving path and query, because the auth cookie is host-only —
without it each hostname would be its own login session. The key is deliberately **absent** outside
Production, so `localhost` and the QA harness never redirect.

⚠ **Do not move that hostname into the root `appsettings.json`.** Every environment inherits the root
file, and only *Development* loads `appsettings.https.json` — the one file that lists `localhost`
(`Program.cs:20-22`). `appsettings.QA.json` has no `AllowedHosts` of its own, so a real hostname in the
root file makes the QA harness 400 on **every** request to `localhost:7100`, while plain `dotnet run`
keeps working because Development *does* load `https.json`. That asymmetry is what makes the mistake
survive local testing; it has been made once already. `Production` is also the environment ASP.NET Core
assumes when `ASPNETCORE_ENVIRONMENT` is unset, so the Production file is picked up by a bare deploy
without extra wiring.

One thing the value itself must respect: it is a **bare hostname** — port and scheme are ignored, so
`host:443` and `https://host` are both wrong.

**There is no reverse proxy** (confirmed 2026-08-03): Kestrel is reached directly, which is why
`Program.cs` wires no `UseForwardedHeaders`. That absence is deliberate — on a directly-exposed Kestrel,
trusting `X-Forwarded-*` means trusting headers any client can send, letting a caller forge the very host
that filtering then approves. If a proxy is ever introduced, the middleware becomes necessary instead of
harmful, and the proxy must preserve the original `Host` (nginx: `proxy_set_header Host $host`); a proxy
that rewrites it produces the same blanket 400 as naming the wrong hostname.
