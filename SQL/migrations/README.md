# Migraciones del esquema

Cada cambio de esquema es **un archivo nuevo** aquí. `db-init` los aplica en orden numérico,
una sola vez cada uno, y registra el número aplicado en `dbo.SchemaVersion`.

```
NNN-descripcion-en-kebab.sql        001-materiales-densidad.sql
```

`NNN` son tres dígitos con ceros a la izquierda, consecutivos, empezando en `001`. La versión `0`
está reservada para la línea base (`SqlQuery.sql`).

## Las cuatro reglas

**1. Una migración aplicada no se edita nunca.** Si ya corrió en cualquier máquina —la tuya
incluida— el cambio va en un archivo nuevo. Editarla deja tu base bien y las demás mal, para
siempre, y nada lo detecta porque el número ya está registrado como aplicado.

**2. Tienen que ser idempotentes.** Si una migración falla a mitad de camino, el número **no** se
registra, así que el siguiente intento la vuelve a correr desde el principio. Envuelva todo en
guardas:

```sql
IF COL_LENGTH('dbo.Materiales', 'Densidad') IS NULL
    ALTER TABLE dbo.Materiales ADD Densidad DECIMAL(18,4) NULL;
```

```sql
IF OBJECT_ID('dbo.Lotes', 'U') IS NULL
    CREATE TABLE dbo.Lotes ( ... );
```

**3. `SqlQuery.sql` está congelado.** No se toca al agregar una migración. Una base nueva se
construye con la línea base **más** todas las migraciones, así que el esquema no puede existir en
dos lugares que se contradigan. La verdad es *línea base + migraciones*, no `SqlQuery.sql` solo.

**4. Aditivas siempre que se pueda.** Una columna nueva `NULL`, o `NOT NULL` con `DEFAULT`, se
aplica sin ventana de caída y sin romper la versión anterior de la aplicación. Renombrar o borrar
una columna sí rompe la app vieja: eso exige dos despliegues (primero agregar y empezar a escribir
en la nueva, después borrar la vieja).

## Lo que NO va aquí

- **Datos de arranque** → `SqlSeed.sql`, que es idempotente y corre en cada provisión.
- **El job de respaldo** → `SqlBackupJob.sql`.
- **La tabla de versiones** → `SqlSchemaVersion.sql`, que corre antes de las migraciones.

## Re-basificar

Cada tanto conviene regenerar `SqlQuery.sql` desde una base real y vaciar esta carpeta, para que un
entorno nuevo no tenga que reproducir cincuenta migraciones. Es un **acto deliberado**, nunca
automático, y hay que hacerlo con todas las máquinas al día: la línea base nueva pasa a ser la
versión 0, así que cualquier base que quedara atrasada no tendría cómo alcanzarla.
