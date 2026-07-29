# Phase 5b — Packing Module

> **Status:** Planning — not started.
> **Position in nav:** Proveedores → Materiales → **Packing** → Productos → Fórmulas → Search Tags

---

## Purpose

Packing items are the physical containers used to package finished products — bottles, boxes, bags, cans, etc. Each item has a unit cost. When the Catalog module is built, a Catalog item will be defined as:

> **Formula** (recipe cost) + **Packing** (container cost) = **Total cost of a finished product unit**

Packing is a pure catalog module today — no dependency on Fórmulas or Productos.

---

## Navigation

- **Tab icon:** `wwwroot/img/icons8-package-96.png` (copy from `C:\Users\PMARTINEZ8\Downloads\icon\icons8-package-96.png`)
- **Tab label:** Empaques
- **Tab order:** after Materiales, before Productos

---

## Data Model

```csharp
public class Packing
{
    public Guid          Id                { get; set; }
    public int           LogicalIdNumber   { get; set; }  // display code: P1, P2, ...
    public string        Nombre            { get; set; } = "";
    public string        Tipo              { get; set; } = "";  // see enum below
    public decimal       Capacidad         { get; set; }
    public string        Unidad            { get; set; } = "";  // ml, L, g, kg, unidades
    public decimal       Precio            { get; set; }
    public string        Descripcion       { get; set; } = "";
    public List<Guid>    Suppliers         { get; set; } = [];
    public List<Guid>    SearchTagsIds     { get; set; } = [];
    public DateTime      CreateDateTime    { get; set; }
    public DateTime      UpdateDateTime    { get; set; }
}
```

### Tipo enum values
`Botella`, `Caja`, `Bolsa`, `Lata`, `Otro`

### Unidad values
`ml`, `L`, `g`, `kg`, `unidades`

---

## List View

| Column | Source | Notes |
|---|---|---|
| Codigo | `E{LogicalIdNumber}` | e.g. E1, E2 |
| Nombre | `Nombre` | |
| Tipo | `Tipo` | |
| Capacidad | `Capacidad Unidad` | e.g. "500 ml" |
| Precio | `Precio` | Formatted ₡ |
| Proveedoras | count of `Suppliers` | |
| Creado | `CreateDateTime` | |
| Actualización | `UpdateDateTime` | |

**Toolbar buttons:** Agregar, Actualizar (disabled until row selected), Borrar (disabled until row selected), Refrescar, Exportar

---

## Modal

**Title:** "Agregar Empaque" / "Actualizar Empaque"

**Main form fields:**

| Field | Control | Validation |
|---|---|---|
| Nombre | `BaseInput` | Required, MaxLength 255 |
| Tipo | `Select` (enum) | Required |
| Capacidad | `DoubleInput` or `NumberInput` | Required, > 0 |
| Unidad | `Select` (string list) | Required |
| Precio | `CurrencyInput` | Required, ≥ 0 |
| Descripción | `TextArea` | Optional, MaxLength 3000 |

**Tabs:**
- **Proveedores** — `BaseTable<PackingSupplier>` with Agregar/Borrar, same pattern as Materiales
- **Etiquetas de Búsqueda** — `TagSelector` component, same as Materiales

**Validation errors block save:**
- Nombre required
- Tipo required
- Capacidad > 0
- At least one Proveedor (matches Materiales pattern — TBD whether this is required)

---

## Delete Protection

Service layer exposes `CanBeDeleted(Guid packingId)`:
- Returns `true` always today (no Catalog module referencing Packing yet)
- Hook is ready — when Catalog is built, implement the real check without UI changes

Same UI pattern as Materiales: if `CanBeDeleted` returns `false`, show blocking notification and abort.

---

## Excel Export

Same structure as Materiales export. Two sheets:

| Sheet | Columns |
|---|---|
| `Empaques` | Codigo, Nombre, Tipo, Capacidad, Precio, Proveedores |
| `Empaques Proveedores` | Codigo, Proveedores |

---

## Service Layer

Follow the exact same pattern as `IMaterialsHandler` / `MaterialsHandler` / `IMaterialsServices` / `MaterialsServices`:

| File | Name |
|---|---|
| Interface (data) | `IPackingHandler` |
| JSON implementation | `PackingHandler` |
| Interface (service) | `IPackingServices` |
| Service implementation | `PackingService` |
| JSON data file | `empaques.json` |
| QA data file | `DataBase/qa/empaques.json` (empty `[]`) |

---

## Future — Catalog Integration

When the Catalog module is built:
- A Catalog item links one `Formula` + one `Packing` item
- Cost = Formula cost + Packing unit `Precio`
- `PackingHandler.CanBeDeleted` checks that no Catalog item references the Packing item

---

## Code Prefix

`E` prefix on `LogicalIdNumber` → displayed as `E1`, `E2`, `E3` in the Codigo column.
(`P` is already taken by Productos.)
Same generation logic as Materiales (`Max(LogicalIdNumber) + 1` on insert).

---

## C# Model (`Filtec.Models/Packing.cs`)

```csharp
using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Packing : BaseItemWithTags
{
    public string  Name            { get; set; } = "";
    public string? Description     { get; set; }
    public string  Tipo            { get; set; } = "";   // Botella|Caja|Bolsa|Lata|Otro
    public double  Capacidad       { get; set; }
    public string  Unidad          { get; set; } = "";   // ml|L|g|kg|unidades
    public double  Price           { get; set; }

    [JsonIgnore] public int SupplierCount => Suppliers.Count;

    public string  LogicalId       => $"{SupplierITem.Packing}{LogicalIdNumber}";
    public int     LogicalIdNumber { get; set; }
    public List<Guid> Suppliers    { get; set; } = [];
}

public class PackingSupplier : ISupplier
{
    public string Name            { get; set; } = "";
    public string LogicalId       => $"{SupplierITem.Packing}{LogicalIdNumber}";
    public int    LogicalIdNumber { get; set; }
}
```

**Add to `SupplierITem` static class (`Supplier.cs`):**
```csharp
public static string Packing => "E";
```

---

## Handler Interface (`Filtec.Data.Interface/IPackingHandler.cs`)

```csharp
using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IPackingHandler : IHandlerWitTags<Packing>
{
    bool CanBeDeleted(Guid packingId);
    List<PackingSupplier> GetSuppliers();

    Task<bool> CanBeDeletedAsync(Guid packingId);
    Task<List<PackingSupplier>> GetSuppliersAsync();
}
```

---

## JSON Handler (`Filtec.Data.Json/PackingHandler.cs`)

```csharp
using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class PackingHandler(FolderJson confFolderJson, ISuppliersHandler suppliersHandler)
    : HandlerWitTags<Packing>(confFolderJson, "empaques.json"), IPackingHandler
{
    public bool CanBeDeleted(Guid packingId)
    {
        // Always true for now — hook ready for Catalog module
        return true;
    }

    public List<PackingSupplier> GetSuppliers()
    {
        var packings  = GetList();
        var suppliers = suppliersHandler.GetList();

        return (from packing  in packings
                from supplier in suppliers
                where packing.Suppliers.Contains(supplier.Id)
                orderby packing.LogicalIdNumber, supplier.Name
                select new PackingSupplier
                {
                    Name            = supplier.Name,
                    LogicalIdNumber = packing.LogicalIdNumber
                }).ToList();
    }

    public Task<bool> CanBeDeletedAsync(Guid packingId)             => Task.FromResult(CanBeDeleted(packingId));
    public Task<List<PackingSupplier>> GetSuppliersAsync()           => Task.FromResult(GetSuppliers());
}
```

---

## SQL Handler (`Filtec.Data.Sql/PackingHandler.cs`)

Same structure as `MaterialsHandler.cs`. Key differences — table names and columns:

```csharp
internal class PackingHandler(IDbContext applicationDbContext, ILogger<PackingHandler> logger)
    : HandlerWithTags<Packing>(applicationDbContext, logger), IPackingHandler
{
    internal override string SqlSelectAll   => "SELECT * FROM Packings ORDER BY LogicalIdNumber;";
    internal override string SqlSelectSingle => $"SELECT * FROM Packings WHERE Id = @Id;{SelectSubTables}";
    private string SelectSubTables = @"
SELECT SearchTagId FROM Packings_SearchTags WHERE PackingId = @Id;
SELECT SupplierId  FROM Packings_Suppliers  WHERE PackingId = @Id;";
    internal override string SqlAdd => @"INSERT INTO Packings
    (Id, Name, Tipo, Capacidad, Unidad, Price, Description, CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @Name, @Tipo, @Capacidad, @Unidad, @Price, @Description, @CreateDateTime, @UpdateDateTime);";
    internal override string SqlUpdate => @"UPDATE Packings SET
    Name=@Name, Tipo=@Tipo, Capacidad=@Capacidad, Unidad=@Unidad,
    Price=@Price, Description=@Description, UpdateDateTime=@UpdateDateTime
WHERE Id=@Id;";
    internal override string SqlDelete => $"{SqlDeleteSubQueries}\r\nDELETE FROM Packings WHERE Id=@Id;";
    internal override string SqlDeleteSubQueries => @"
DELETE FROM Packings_SearchTags WHERE PackingId = @Id;
DELETE FROM Packings_Suppliers  WHERE PackingId = @Id;";
    internal override string SqlGetAllTags => @"SELECT st.Id FROM SearchTags AS st
INNER JOIN Packings_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => @"SELECT p.* FROM Packings AS p
INNER JOIN Packings_SearchTags AS pst ON p.Id = pst.PackingId
WHERE pst.SearchTagId IN @ids ORDER BY p.Name";
    private const string SqlGetPackingsSuppliers = @"SELECT p.LogicalIdNumber, s.Name
FROM Packings AS p
INNER JOIN Packings_Suppliers AS ps ON p.Id = ps.PackingId
INNER JOIN Suppliers AS s ON ps.SupplierId = s.Id
ORDER BY p.LogicalIdNumber, s.Name";
    internal string CanDelete => "SELECT COUNT(*) FROM Presentaciones WHERE PackingId = @Id";

    // GetList, Get, Add, GetListAsync, GetAsync, AddAsync follow the exact same
    // pattern as MaterialsHandler — load SearchTagsIds + Suppliers in parallel via SelectSubTables.
    // AddRows inserts into Packings_Suppliers and Packings_SearchTags.
    // CanBeDeleted queries CanDelete.
    // GetSuppliers queries SqlGetPackingsSuppliers.
}
```

---

## SQL Tables (`SqlQuery.sql` — add after `Products_SearchTags`)

```sql
-- ── Empaques ──────────────────────────────────────────────────────────────────

CREATE TABLE Packings (
    Id              UNIQUEIDENTIFIER PRIMARY KEY,
    Name            NVARCHAR(255)   NOT NULL,
    LogicalIdNumber INT             IDENTITY(1,1) NOT NULL,
    Tipo            NVARCHAR(50)    NOT NULL,
    Capacidad       FLOAT           NOT NULL,
    Unidad          NVARCHAR(20)    NOT NULL,
    Price           FLOAT           NOT NULL,
    Description     NVARCHAR(3000)  NULL,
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
```
