# LogicalIdNumber / ISupplier Cleanup Plan

> **Status: Planning — not yet implemented.**
> This doc captures the agreed design. No code changes until explicitly instructed.

---

## Implementation Order

1. Models — `[JsonIgnore]` on `LogicalIdNumber` + `LogicalId`; add `SupplierInfo` to `Supplier.cs`; delete `ISupplier`, `MaterialSupplier`, `ProductSupplier`, `PackingSupplier`
2. Data.Interface — update 6 `GetSuppliers` return types to `List<SupplierInfo>`
3. Services.Interface — same 6 return types
4. Data.Json — remove `Max+1` in `Add()`; rewrite `GetSuppliers()` for all 3 handlers
5. Data.Sql — remove `LogicalIdNumber` read-back in `Add()`; rewrite `SqlGetSuppliers` query; change `SqlSelectAll` from `ORDER BY LogicalIdNumber` → `ORDER BY Name`; update return types
6. Services — update return types (delegates straight to Handler)
7. ExportService — `CreateWorkSheetForSupplierAndItems` refactor + add Empaques to `ExportAllAsync`
8. JSON data files — remove `LogicalIdNumber` field from `materiales.json`, `productos.json`, `empaques.json`
9. SQL scripts — remove `LogicalIdNumber` column from 3 tables
10. Build + fix all errors
11. C# tests — update `doc/10-test-cases.md` + actual test files (`PackingSupplier` → `SupplierInfo`, `Name` → `SupplierName`)
12. Playwright tests — update `qa-excel.mjs`, `qa-materiales.mjs`, `qa-empaques.mjs`
13. ⬅ **Final step** — `CatalogoService` + `CatalogItem.Codigo` removal + `CatalogoList.razor` column removal

---

## What Changes

### 1. `LogicalIdNumber` — Remove from DB, Keep in Code

`LogicalIdNumber` is currently stored in the DB (SQL `IDENTITY(1,1)` column, JSON `Max+1` counter).
After this change it is **never stored anywhere** — it is computed at runtime (export time) as a simple sequential index.

**Affected models** — `Material`, `Product`, `Packing`:
```csharp
[JsonIgnore] public int LogicalIdNumber { get; set; }
```
`[JsonIgnore]` means it is never written to or read from JSON or SQL.

**What gets removed:**
- SQL column `LogicalIdNumber IDENTITY(1,1)` from `Materials`, `Products`, `Packings` tables
- JSON handler `Max+1` assignment on insert — all three handlers have `item.LogicalIdNumber = Repo.Max(...) + 1` in `Add()` → **delete that line**
- SQL `OUTPUT INSERTED.LogicalIdNumber` / read-back after insert

---

### 2. `LogicalId` — Remove from DB, Keep as `[JsonIgnore]`

`LogicalId` is the string version (e.g. `"M1"`, `"P3"`). Same treatment.

**Affected models** — `Material`, `Product`, `Packing`:
```csharp
[JsonIgnore] public string LogicalId { get; set; } = "";
```

**What gets removed:**
- Any DB column storing `LogicalId`
- Any handler logic setting `LogicalId` from DB

> `LogicalId` is set in code (e.g., `"M" + LogicalIdNumber`) — not stored anywhere.

---

### 3. `Data.Json` — `GetSuppliers()` Rewritten

All three JSON handlers (`MaterialsHandler`, `ProductsHandler`, `PackingHandler`) have the same pattern — rewrite to return `List<SupplierInfo>`:

```csharp
// Before (MaterialsHandler example)
public List<MaterialSupplier> GetSuppliers()
{
    var materials = GetList();
    var suppliers = suppliersHandler.GetList();

    return (from material in materials
            from supplier in suppliers
            where material.Suppliers.Contains(supplier.Id)
            orderby material.LogicalIdNumber, supplier.Name
            select new MaterialSupplier
            {
                Name            = supplier.Name,
                LogicalIdNumber = material.LogicalIdNumber
            }).ToList();
}

// After
public List<SupplierInfo> GetSuppliers()
{
    var items     = GetList();
    var suppliers = suppliersHandler.GetList();

    return (from item     in items
            from supplier in suppliers
            where item.Suppliers.Contains(supplier.Id)
            orderby item.Name, supplier.Name
            select new SupplierInfo
            {
                Id           = item.Id,
                Name         = item.Name,
                SupplierName = supplier.Name
                // LogicalIdNumber is set later at export time
            }).ToList();
}

public Task<List<SupplierInfo>> GetSuppliersAsync() => Task.FromResult(GetSuppliers());
```

Key changes:
- Return type: `List<MaterialSupplier>` → `List<SupplierInfo>` (same for Products and Packings)
- `orderby item.LogicalIdNumber` → `orderby item.Name` (LogicalIdNumber not available here)
- `Name = supplier.Name` → `SupplierName = supplier.Name`
- Add `Id = item.Id` and `Name = item.Name`
- Do **not** set `LogicalIdNumber` — that is assigned by ExportService

---

### 3b. `Data.Interface` + `Services.Interface` — Return Type Change

`GetSuppliers()` and `GetSuppliersAsync()` return types change in **6 interfaces** — all to `List<SupplierInfo>`:

| Interface | Before | After |
|-----------|--------|-------|
| `IMaterialsHandler` | `List<MaterialSupplier>` | `List<SupplierInfo>` |
| `IProductsHandler` | `List<ProductSupplier>` | `List<SupplierInfo>` |
| `IPackingHandler` | `List<PackingSupplier>` | `List<SupplierInfo>` |
| `IMaterialesService` | `List<MaterialSupplier>` | `List<SupplierInfo>` |
| `IProductosService` | `List<ProductSupplier>` | `List<SupplierInfo>` |
| `IPackingServices` | `List<PackingSupplier>` | `List<SupplierInfo>` |

Same change applies to the concrete service classes that implement them (`MaterialesService`, `ProductosService`, `PackingServices`).

---

### 4. `ISupplier` Interface — Removed

`ISupplier` and the three concrete supplier classes (`MaterialSupplier`, `ProductSupplier`, `PackingSupplier`) are **all deleted**.

They are replaced by a single common class:

```csharp
public class SupplierInfo
{
    public Guid   Id              { get; set; }
    public string Name            { get; set; } = "";  // item name (material/product/packing)
    public string SupplierName    { get; set; } = "";  // supplier name
    public int    LogicalIdNumber { get; set; }        // assigned at export time
}
```

---

### 4. SQL Queries for GetSuppliers — Simplified

All three handler queries change from returning `LogicalIdNumber` to returning `Id` and `Name`:

```sql
-- Materials (before)
SELECT m.LogicalIdNumber, s.Name
FROM Materials m JOIN Suppliers s ON ...

-- Materials (after)
SELECT m.Id, m.Name, s.Name AS SupplierName
FROM Materials m JOIN Suppliers s ON ...

-- Products (before)
SELECT p.LogicalIdNumber, s.Name
FROM Products p JOIN Suppliers s ON ...

-- Products (after)
SELECT p.Id, p.Name, s.Name AS SupplierName
FROM Products p JOIN Suppliers s ON ...

-- Packings (before)
SELECT pk.LogicalIdNumber, s.Name
FROM Packings pk JOIN Suppliers s ON ...

-- Packings (after)
SELECT pk.Id, pk.Name, s.Name AS SupplierName
FROM Packings pk JOIN Suppliers s ON ...
```

The `AS SupplierName` alias is required so the deserializer maps correctly to `SupplierInfo.SupplierName`. All three handlers return the same `SupplierInfo` shape.

---

### 5. ExportService — Sequential Assignment at Export Time

In `ExportAllAsync`, **after** fetching all lists, assign `LogicalIdNumber` sequentially:

```csharp
// Step 1 — assign LogicalIdNumber to items (1-based index)
for (var i = 0; i < productsTask.Result.Count; i++)
    productsTask.Result[i].LogicalIdNumber = i + 1;

// Step 2 — copy LogicalIdNumber from item → its SupplierInfo rows
foreach (var sup in productSuppTask.Result)
{
    var match = productsTask.Result.FirstOrDefault(p => p.Id == sup.Id);
    if (match is not null) sup.LogicalIdNumber = match.LogicalIdNumber;
}
```

Same pattern for Materials and Packings.

**`CreateWorkSheetForSupplierAndItems` becomes non-generic and receives an `entityLabel` parameter:**
```csharp
// Before
private void CreateWorkSheetForSupplierAndItems<TS>(ExportSheet<TS> configuration, XLWorkbook workbook)
    where TS : ISupplier

// After
private void CreateWorkSheetForSupplierAndItems(
    ExportSheet<SupplierInfo> configuration, XLWorkbook workbook, string entityLabel)
```

`entityLabel` is the display name for column 2 header — passed by each caller:
- Materials sheet → `"Material"`
- Products sheet  → `"Producto"`
- Packings sheet  → `"Empaque"`

**Column layout (3 columns):**
```csharp
worksheet.CreateCell(rowIndex, 1, "Codigo",     ActionHeader);
worksheet.CreateCell(rowIndex, 2, entityLabel,  ActionHeader);  // "Material" / "Producto" / "Empaque"
worksheet.CreateCell(rowIndex, 3, "Proveedores", ActionHeader);
```

The **"Codigo" header cell** (column 1) gets a tooltip:
```csharp
var codigoHeader = worksheet.Cell(rowIndex, 1);
var comment = codigoHeader.GetComment();
comment.AddText($"Código temporal — úselo para relacionar esta fila con su hoja de proveedores de {entityLabel.ToLower()}s.");
comment.Author = "Filtec";
```

**Data rows** (grouped by `LogicalIdNumber`):
```csharp
foreach (var group in configuration.Items.GroupBy(p => p.LogicalIdNumber))
{
    worksheet.CreateCell(rowIndex, 1, group.Key);                   // LogicalIdNumber
    worksheet.CreateCell(rowIndex, 2, group.First().Name);          // item name
    worksheet.CreateCell(rowIndex, 3, group.Count());               // supplier count

    // sub-header + collapsed supplier rows
    worksheet.CreateCell(rowIndex, 2, "Proveedor", ActionHeaderSecondHeader);
    foreach (var item in group)
        worksheet.CreateCell(rowIndex, 2, item.SupplierName);       // supplier name
}
```

---

### 6. Excel — "Codigo" Column Added to Item Sheets

`CreateWorkSheetForMaterials`, `CreateWorkSheetForProducts`, `CreateWorkSheetForPackings` all get a **"Codigo"** column (column 1) using `row.LogicalIdNumber`:

```csharp
worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);  // header row
worksheet.CreateCell(rowIndex, 1, row.LogicalIdNumber);     // data rows
```

The **"Codigo" header cell** gets a ClosedXML comment (tooltip) that is **dynamic** — each sheet passes its own entity name:

```csharp
// Called with entityName = "materiales" / "productos" / "empaques"
var codigoHeader = worksheet.Cell(headerRowIndex, 1);
var comment = codigoHeader.GetComment();
comment.AddText($"Código temporal — úselo para relacionar esta fila con su hoja de proveedores de {entityName}.");
comment.Author = "Filtec";
```

Results per sheet:
- **Materiales** → `"Código temporal — úselo para relacionar esta fila con su hoja de proveedores de materiales."`
- **Productos** → `"Código temporal — úselo para relacionar esta fila con su hoja de proveedores de productos."`
- **Empaques** → `"Código temporal — úselo para relacionar esta fila con su hoja de proveedores de empaques."`

The supplier sheets (`Materiales Proveedores`, `Productos Proveedores`, `Empaques Proveedores`) also carry the same `LogicalIdNumber` in column 1 so the user can VLOOKUP or manually match rows across sheets.

---

### 7. CatalogoService — `Codigo` Column Removed

`CatalogItem.Codigo` and the "Codigo" column are **removed** from CatalogoService and `CatalogoList.razor`. `LogicalIdNumber` is only meaningful at export time, not in the UI list.

---

### 8. ExportAllAsync — Add Missing Empaques Sheets

`ExportAllAsync` currently **does not export Empaques or Empaques Proveedores**. Both must be added:

```csharp
var packingsTask    = packingService.GetListAsync([]);
var packingSuppTask = packingService.GetSuppliersAsync();
// add to Task.WhenAll(...)

// inside Task.Run:
CreateWorkSheetForPackings(packingsTask.Result, workbook);
CreateWorkSheetForSupplierAndItems(
    new ExportSheet<SupplierInfo> { Name = "Empaques Proveedores", Items = packingSuppTask.Result },
    workbook, "Empaque");
```

---

## Files Touched (Summary)

| File | Change |
|------|--------|
| `src/Filtec.Models/Material.cs` | `[JsonIgnore]` on `LogicalIdNumber`, `LogicalId` |
| `src/Filtec.Models/Product.cs` | same |
| `src/Filtec.Models/Packing.cs` | same |
| `src/Filtec.Models/ISupplier.cs` | **deleted** |
| `src/Filtec.Models/Supplier.cs` | add `SupplierInfo` class here (alongside existing `Supplier`) — `MaterialSupplier`, `ProductSupplier`, `PackingSupplier` inner classes **deleted** |
| `src/Filtec.Admin/Models/CatalogItem.cs` | remove `Codigo` property |
| `src/Filtec.Admin/Services/CatalogoService.cs` | remove `Codigo` mapping |
| `src/Filtec.Admin/Components/Catalogo/CatalogoList.razor` | remove "Codigo" column |
| `src/Filtec.Data.Json/*Handler.cs` (3) | remove `Max+1` assignment, remove `LogicalIdNumber` from serialize/deserialize |
| `src/Filtec.Data.Sql/*Handler.cs` (3) | remove `IDENTITY` read-back, update `GetSuppliers` query → `Id, Name, SupplierName` |
| `SQL/SqlQuery.sql` | remove `LogicalIdNumber` columns from 3 tables |
| `DataBase/*.json` (materials, products, empaques) | remove `LogicalIdNumber` field from all entries |
| `src/Filtec.Admin/Services/ExportService.cs` | sequential assignment + `SupplierInfo` + add Empaques sheets |
| `src/Filtec.Admin/Components/*/List.razor` (3) | remove "Codigo" column |
| `doc/10-test-cases.md` | update C# test cases (see below) |
| `qa/qa-excel.mjs` | update supplier sheet header assertions (see below) |
| `qa/qa-materiales.mjs` | remove Codigo column check |
| `qa/qa-empaques.mjs` | remove Codigo column check |

---

## Test Updates

### C# Tests — `doc/10-test-cases.md` (PackingService section)

Three tests use `PackingSupplier` — replace with `SupplierInfo`:

```csharp
// Before
var suppliers = new List<PackingSupplier>
{
    new() { Name = "Envases S.A.",  LogicalIdNumber = 1 },
    new() { Name = "Tapas del Sur", LogicalIdNumber = 2 }
};
result.Should().Contain(s => s.Name == "Envases S.A.");
result.Single().Name.Should().Be("Envases S.A.");

// After
var suppliers = new List<SupplierInfo>
{
    new() { Id = Guid.NewGuid(), Name = "Botella PET 250ml", SupplierName = "Envases S.A."  },
    new() { Id = Guid.NewGuid(), Name = "Botella PET 500ml", SupplierName = "Tapas del Sur" }
};
result.Should().Contain(s => s.SupplierName == "Envases S.A.");
result.Single().SupplierName.Should().Be("Envases S.A.");
```

Same update applies to `MaterialesService` and `ProductosService` test sections if they have `GetSuppliers` tests.

---

### Playwright Tests

**`qa/qa-excel.mjs`** — Supplier sheet header checks gain a middle column:

```js
// Before
checkLevel2Headers('EXCEL_MAT', 'Materiales Proveedores', suppData, ['Codigo', 'Proveedores']);
checkLevel2Headers('EXCEL_PROD', 'Productos Proveedores', suppData, ['Codigo', 'Proveedores']);

// After
checkLevel2Headers('EXCEL_MAT', 'Materiales Proveedores', suppData, ['Codigo', 'Material',  'Proveedores']);
checkLevel2Headers('EXCEL_PROD', 'Productos Proveedores', suppData, ['Codigo', 'Producto',  'Proveedores']);
// New — Empaques Proveedores sheet:
checkLevel2Headers('EXCEL_EMP', 'Empaques Proveedores',  suppData, ['Codigo', 'Empaque',   'Proveedores']);
```

**`qa/qa-materiales.mjs`** and **`qa/qa-empaques.mjs`** — List rows no longer have a Codigo column:

```js
// Before — cell 0 = Codigo, cell 1 = Nombre
const codigo = (await cells.nth(0).innerText()).trim();
const nombre = (await cells.nth(1).innerText()).trim();

// After — cell 0 = Nombre (Codigo column removed)
const nombre = (await cells.nth(0).innerText()).trim();
// remove the Codigo assertion entirely
```
