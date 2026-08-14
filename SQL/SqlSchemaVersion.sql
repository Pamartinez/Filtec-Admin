-- ============================================================
-- Filtec — tabla de versiones del esquema
--
-- Idempotente a proposito: corre en cada provision, tanto en una base recien
-- creada por SqlQuery.sql como en una que ya existia desde antes de que las
-- migraciones existieran. Por eso NO vive dentro de SqlQuery.sql: si viviera
-- ahi, las bases ya creadas nunca la tendrian y habria que recrearlas.
--
--   sqlcmd ... -f 65001 -i SqlSchemaVersion.sql -v DbName=Filtec
--
-- La version 0 es la linea base: significa "esta base salio de SqlQuery.sql y
-- todavia no tiene ninguna migracion aplicada". Se registra sola la primera vez.
-- ============================================================

:on error exit

-- Sin esto, un -v olvidado no es un error: sqlcmd solo advierte y sigue con el
-- texto literal, que es un nombre de base perfectamente valido. CHAR(36)+CHAR(40)
-- y no el texto tal cual, porque sqlcmd expande variables en una pasada de texto
-- previa al parseo y no le importa que esten dentro de comillas.
IF '$(DbName)' LIKE '%' + CHAR(36) + CHAR(40) + '%'
    THROW 50000, 'DbName looks unexpanded. Re-run with -v DbName=Filtec', 1;
GO

USE [$(DbName)];
GO

IF OBJECT_ID('dbo.SchemaVersion', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SchemaVersion
    (
        Version    INT            NOT NULL CONSTRAINT PK_SchemaVersion PRIMARY KEY,
        Script     NVARCHAR(260)  NOT NULL,
        AppliedUtc DATETIME2(0)   NOT NULL CONSTRAINT DF_SchemaVersion_AppliedUtc DEFAULT SYSUTCDATETIME()
    );

    PRINT 'SchemaVersion: tabla creada.';
END
ELSE
BEGIN
    PRINT 'SchemaVersion: ya existia.';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SchemaVersion WHERE Version = 0)
BEGIN
    INSERT dbo.SchemaVersion (Version, Script) VALUES (0, N'SqlQuery.sql');
    PRINT 'SchemaVersion: linea base registrada como version 0.';
END
GO

SELECT [Version actual del esquema] = MAX(Version) FROM dbo.SchemaVersion;
GO
