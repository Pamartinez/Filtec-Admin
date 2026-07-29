# Formula Rework — Simplification Decision

**Date:** 2026-05-29
**Branch:** `feature/web-migration`
**Status:** Approved — ready to implement

---

## Decision Summary

The original Formula design included revenue markup, tax, volume discounts, and three computed price stats. After reviewing the actual business need, a Formula is a **named recipe with a raw material cost**. There is no markup, no tax, no rounding, and no volume discounts. The form is simplified significantly.

---

## FormulaModal — What Changes

### Removed (crossed out in screenshot)
| Removed element | Was |
|---|---|
| Ganancia input | Revenue markup field |
| Tipo precio radio (Porcentaje / Neto) | Controls IsProfitPercentage |
| Impuesto (%) input | Tax field |
| Redondeo input | Rounding decimal places |
| **Precio Venta** stat card | Sale price (gross + markup + tax) |
| **Precio Unidad** stat card | Unit price (SalePrice / Amount) |
| Tab: Descuento por volumen | DiscountTable + DiscountModal |

### Stays
| Element | Notes |
|---|---|
| Nombre | Required, unchanged |
| Cantidad + Tipo + Medida row | Output quantity/unit — stays as-is |
| **Precio Bruto** stat card | Renamed to **Costo** — shows sum of ingredient prices |
| Tab: Materiales | Ingredient table — unchanged |
| Tab: Etiquetas de búsqueda | TagSelector — unchanged |

### FormulaModal after simplification
```
[ Nombre* ]

[ Cantidad ]  [ Tipo: Peso ▾ ]  [ Medida: Kilogramos ▾ ]

┌─────────────────┐
│  COSTO          │
│  ₡14.000        │
└─────────────────┘

Tabs: [ Materiales ]  [ Etiquetas de búsqueda ]
```

---

## Formula Model (`Filtec.Models/Formula.cs`)

### Fields Removed
- `Revenue`
- `Tax`
- `IsProfitPercentage`
- `Round`
- `GrossPrice`
- `SalePrice`
- `UnitPrice`
- `Discounts` (`List<DiscountItem>`)

### Formula Leaves `IProduct`
Formula no longer implements `IProduct`. `SetCalculatePrices()` does not apply to Formula.
`Product` is the only `IProduct` implementor.

### Fields Kept / Renamed
```csharp
public Guid               Id            { get; set; }
public string             Name          { get; set; }
public double             Amount        { get; set; }   // output quantity
public string             UnitOf        { get; set; }   // unit type (Mass, Volume…)
public string             UnitSymbol    { get; set; }   // unit symbol (KG, L…)
public double             Cost          { get; set; }   // computed — sum of ingredient prices
public List<MaterialItem> Materials     { get; set; } = [];
public List<Guid>         SearchTagsIds { get; set; } = [];
public DateTime           CreateDateTime { get; set; }
public DateTime           UpdateDateTime { get; set; }
```

> `Cost` replaces `GrossPrice`. It is the raw material cost — no markup, no tax.

---

## FormulasList Column Changes

| Before | After |
|---|---|
| Nombre | Nombre |
| Cantidad (output amount + unit, via IUnitOfTypesService) | Cantidad (same — `Amount` + unit display name) |
| Ganancia (% or ₡) | *(removed)* |
| Precio Bruto | *(removed)* |
| Precio Venta | *(removed)* |
| *(none)* | **Costo** (`f.Cost.AsCRC()`) |
| Creado | Creado |
| Actualización | Actualización |

---

## `FormulaFormModel` Changes

### Remove
- `Revenue`, `Tax`, `IsProfitPercentage`, `Round`

### Keep
- `Name`, `Amount`, `UnitOf`, `UnitSymbol`

### Add
- `Cost` (double, read-only — set by `RecalculatePrices()`)

---

## Service Layer (`Filtec.Services` / `Filtec.Services.Interface`)

### `IFormulasService` + `FormulasService`
- `GetListWithPricesAsync` → renamed **`GetListAsync`**
- Still enriches each `MaterialItem` with its computed `Price` via `IConverterService`
- Sets `formula.Cost = formula.Materials.Sum(m => m.Price)` — no `SetCalculatePrices()` call
- `GrossPrice`, `SalePrice`, `UnitPrice` no longer written

### `RecalculatePrices()` in FormulaModal
Simplified — only computes `Cost = _ingredients.Sum(i => i.Price)`. No markup, no tax.

### `FormulaHelper`
- `SetCalculatePrices()` on Formula removed
- Method stays intact for `Product`

---

## SQL Changes

> DB is empty — safe to change queries directly, no migration risk.

### `SQL/SqlQuery.sql` — `Formulas` table

**Remove columns:** `Round`, `Revenue`, `IsProfitPercentage`, `Tax`  
**Add column:** `Cost FLOAT NOT NULL DEFAULT 0`  
**Remove:** the `Formulas_Discounts` `CREATE TABLE` block from the script (DB is empty — no DROP needed)

```sql
CREATE TABLE Formulas (
    Id             UNIQUEIDENTIFIER PRIMARY KEY,
    Name           NVARCHAR(255) NOT NULL,
    Amount         FLOAT NOT NULL,
    UnitSymbol     VARCHAR(10) NOT NULL,
    UnitOf         VARCHAR(10) NOT NULL,
    Cost           FLOAT NOT NULL DEFAULT 0,
    CreateDateTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
```

---

### `Filtec.Data.Sql/FormulasHandler.cs`

#### `SqlAdd` — remove 4 fields, add `Cost`
```sql
INSERT INTO Formulas (Id, Name, Amount, UnitSymbol, UnitOf, Cost, CreateDateTime, UpdateDateTime)
VALUES (@Id, @Name, @Amount, @UnitSymbol, @UnitOf, @Cost, @CreateDateTime, @UpdateDateTime)
```

#### `SqlUpdate` — remove 4 fields, add `Cost`
```sql
UPDATE Formulas SET
    Name           = @Name,
    Amount         = @Amount,
    UnitSymbol     = @UnitSymbol,
    UnitOf         = @UnitOf,
    Cost           = @Cost,
    UpdateDateTime = @UpdateDateTime
WHERE Id = @Id
```

#### `SelectSubTables` — remove `Formulas_Discounts` line
```sql
SELECT * FROM Formulas_Materials where FormulaId = @Id;
SELECT SearchTagId FROM Formulas_SearchTags where FormulaId = @Id
```

#### `SqlDeleteSubQueries` — remove `Formulas_Discounts` line
```sql
DELETE FROM Formulas_Materials WHERE FormulaId = @Id;
DELETE FROM Formulas_SearchTags WHERE FormulaId = @Id;
```

#### `GetList()` / `GetListAsync()` — remove `Discounts` read
```csharp
item.Materials     = multi.Read<MaterialItem>().ToList();
// item.Discounts  = multi.Read<DiscountItem>().ToList();  ← remove
item.SearchTagsIds = multi.Read<Guid>().ToList();
```

#### `Get()` / `GetAsync()` — same removal
```csharp
formula.Materials     = multi.Read<MaterialItem>().ToList();
// formula.Discounts  = multi.Read<DiscountItem>().ToList();  ← remove
formula.SearchTagsIds = multi.Read<Guid>().ToList();
```

#### `AddRows()` / `AddRowsAsync()` — remove discounts insert block
```csharp
// Remove entirely:
// var discounts = item.Discounts.Select(...);
// transaction.Execute("INSERT INTO Formulas_Discounts...", discounts);
```

### What Stays in SQL
- `Formulas_Materials`: `FormulaId`, `MaterialId`, `UnitSymbol`, `Amount`, `Round` (unchanged)
- `Formulas_SearchTags`: `FormulaId`, `SearchTagId` (unchanged)
- `Formulas_Discounts`: **removed from schema script** (DB is empty — no DROP needed)

---

## FormulaModal Internal Cleanup

### Fields / methods to remove from `@code`
- `_computedGrossPrice`, `_computedSalePrice`, `_computedUnitPrice` → replaced by single `_cost`
- `_previewFormula` (Formula temp object used to call SetCalculatePrices)
- `ProfitIsPercentage` property
- `DiscountTable` ref + `_discountTable` + `OnDiscountsChanged()`

### `RecalculatePrices()` simplified
```csharp
private void RecalculatePrices()
{
    _cost = _ingredients.Sum(i => i.Price);
}
```

### Still needed
- `_unitTypesList`, `_unitSymbols`, `IUnitOfTypesService` — Tipo/Medida selects still in form
- `InitUnitType()`, `OnUnitTypeChanged()`, `GetUnitSymbols()` — still needed for cascading

---

## Export Changes (`ExportServices`)

### `/api/export/formulas`
Remove columns: Ganancia, Precio Venta, Precio Unidad, Descuentos.
Keep: Formula Name, Cantidad, Unidad, Costo, ingredient Name, Medida, Cantidad, Precio.

### `/api/export/formulas/detail`
Same — remove pricing columns. Each sheet = one formula, showing ingredients with unit, quantity, and cost.

---

## `formulas.json` (JSON data source)

Remove from every formula entry:
- `Revenue`, `Tax`, `IsProfitPercentage`, `Round`
- `Discounts` array

Rename/add:
- `GrossPrice` → `Cost` (or remove and let service compute it on load)

---

## Tests to Update

| Test file | Change |
|---|---|
| `FormulasServiceTests.cs` | Method renamed to `GetListAsync`; remove Revenue/Tax/Discount assertions; keep ingredient price chain and Cost sum tests |
| `FormulaHelperTests.cs` | Remove formula-specific `SetCalculatePrices` test (GrossPrice = sum of ingredients); keep Product tests |

---

## Files Touched

| File | Change |
|---|---|
| `Filtec.Models/Formula.cs` | Remove 8 fields, leave IProduct, rename GrossPrice → Cost |
| `Filtec.Services.Interface/IFormulasService.cs` | Rename method |
| `Filtec.Services/FormulasService.cs` | Rename, remove SetCalculatePrices, set Cost |
| `Filtec.Data.Sql/FormulasHandler.cs` | Remove columns + Formulas_Discounts queries |
| `Filtec.Admin/Components/Formulas/FormulaModal.razor` | Remove pricing row + Descuentos tab + 2 stat cards; simplify RecalculatePrices |
| `Filtec.Admin/Components/Formulas/FormulaModal.razor.css` | Remove price/revenue-row styles |
| `Filtec.Admin/Components/Formulas/FormulasList.razor` | New column set; inject IUnitOfTypesService stays |
| `Filtec.Admin/DataBase/formulas.json` | Remove pricing fields |
| `ExportServices.cs` | Remove pricing columns from formula exports |
| `Filtec.Admin.Tests/FormulasServiceTests.cs` | Update tests |
| `Filtec.Admin.Tests/FormulaHelperTests.cs` | Remove formula-price test |

---

## Out of Scope

- `IngredientModal` — no changes needed
- `DiscountTable` — stays as-is, used by ProductoModal (Phase 7)
- `SetCalculatePrices()` on `Product` — untouched
- `IProduct` interface itself — untouched
- Cantidad + Tipo + Medida in FormulaModal — **stays**
