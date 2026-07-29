# Phase 5c — Presentaciones Module

> **Status:** Planning — not started.
> **Depends on:** Empaques (Phase 5b), Fórmulas (Phase 6)
> **Position in nav:** Proveedores → Materiales → Empaques → **Presentaciones** → Productos → Fórmulas → Search Tags

---

## Purpose

A Presentación joins a Formula with a Packing item to produce a fully-costed finished unit. It answers: *"How much does it cost to make one bottle of this formula, and what is the sale price?"*

> **Costo Total** = Costo Fórmula + Costo Empaque  
> **Precio Venta** = same calculation as Productos (Revenue + Tax + Rounding applied to Costo Total)

---

## Navigation

- **Tab icon:** `wwwroot/img/icons8-systems-64.png`
- **Tab label:** Presentaciones
- **Tab order:** after Empaques, before Productos

---

## Shared Interface — rename `IProduct` → `IPricedItem`

Both `Product` and `Presentacion` share the same pricing logic. Rename the existing `IProduct` interface to `IPricedItem` and remove `Amount` (which only applies to `Product`):

```csharp
public interface IPricedItem
{
    List<DiscountItem> Discounts          { get; set; }
    int                Round              { get; set; }
    double             Revenue            { get; set; }
    bool               IsProfitPercentage { get; set; }
    double             Tax                { get; set; }
}
```

`FormulaHelper.SetCalculatePrices()` is updated to accept `IPricedItem` instead of `IProduct` — no logic change. `Presentacion` uses `CostoTotal` as its `GrossPrice` input. Add a `GrossPrice` property to `IPricedItem` (computed by the caller before passing in) or pass it as a parameter — the simplest approach is to keep `SetCalculatePrices` unchanged and assign `presentacion.GrossPrice = presentacion.CostoTotal` before calling it.

**Alternative (zero-refactor):** Keep `IProduct` as-is and add `Amount = 1` + `GrossPrice = CostoTotal` to `Presentacion` so it satisfies the existing interface without renaming anything. This avoids touching every existing `IProduct` call site. Decide before implementing.

---

## Data Model

```csharp
public class Presentacion : BaseItemWithTags, IPricedItem
{
    public string  Name               { get; set; } = "";
    public string? Description        { get; set; }
    public Guid    FormulaId          { get; set; }
    public Guid    PackingId          { get; set; }

    // Pricing (same as Product, minus Amount)
    public double  Revenue            { get; set; }
    public bool    IsProfitPercentage { get; set; }
    public double  Tax                { get; set; }
    public int     Round              { get; set; }
    public List<DiscountItem> Discounts { get; set; } = [];

    // Computed — not persisted
    [JsonIgnore] public double CostoFormula  { get; set; }
    [JsonIgnore] public double CostoEmpaque  { get; set; }
    [JsonIgnore] public double CostoTotal    { get; set; }  // CostoFormula + CostoEmpaque
    [JsonIgnore] public double SalePrice     { get; set; }

    public int  LogicalIdNumber { get; set; }
    public string LogicalId => $"PR{LogicalIdNumber}";  // PR1, PR2, ...
}
```

**Code prefix:** `PR` (e.g. PR1, PR2)

---

## List View

| Column | Source | Notes |
|---|---|---|
| Codigo | `PR{LogicalIdNumber}` | e.g. PR1 |
| Nombre | `Name` | |
| Fórmula | linked Formula name | |
| Empaque | linked Packing name | |
| Costo Total | `CostoTotal` | ₡ formatted |
| Precio Venta | `SalePrice` | ₡ formatted |
| Creado | `CreateDateTime` | |
| Actualización | `UpdateDateTime` | |

**Toolbar:** Agregar, Actualizar (row required), Borrar (row required), Refrescar, Exportar

---

## Modal

**Title:** "Agregar Presentación" / "Actualizar Presentación"

**Form fields:**

| Field | Control | Notes |
|---|---|---|
| Nombre | `BaseInput` | Required, MaxLength 255 |
| Fórmula | `Select` (dropdown) | Required — picks from Fórmulas list |
| Empaque | `Select` (dropdown) | Required — picks from Empaques list |
| Descripción | `TextArea` | Optional, MaxLength 3000 |
| Ganancia | `PercentageInput` or `CurrencyInput` | Toggle via Porcentaje/Neto radio |
| Tipo | Radio: Porcentaje / Neto | Controls `IsProfitPercentage` |
| Impuesto | `IntegerInput` (%) | |
| Redondeo | `IntegerInput` | |
| Descuentos | `DiscountTable` | Same component as Productos |

**Computed stats (read-only, same style as Productos):**
- Costo Fórmula
- Costo Empaque
- Costo Total
- Precio de Venta

**Tabs:** Etiquetas de Búsqueda (TagSelector — no Proveedores tab, packing handles supply)

---

## Price Calculation

Uses `FormulaHelper.SetCalculatePrices(presentacion)` — same logic as Productos, with `GrossPrice` replaced by `CostoTotal`.

**Unit conversion is required** — the formula output unit (e.g. L) may differ from the Empaque capacity unit (e.g. ml). Uses `IConverterService` (same service used by IngredientModal) to convert Empaque.Capacidad into the formula's UnitOf before computing the per-unit cost.

```
// 1. Convert Empaque capacity to formula output unit
capacidadEnUnidadFormula = IConverterService.Convert(
    empaque.Capacidad, empaque.Unidad → formula.UnitOf)

// 2. Compute costs
CostoFormula = (formula.Cost / formula.Amount) × capacidadEnUnidadFormula
CostoEmpaque = empaque.Price
CostoTotal   = CostoFormula + CostoEmpaque

// 3. Apply pricing
SalePrice = FormulaHelper.SetCalculatePrices(CostoTotal, Revenue, IsProfitPercentage, Tax, Round)
```

`PresentacionesService` injects `IConverterService` alongside `IPresentacionesHandler`, `IFormulasHandler`, and `IPackingHandler`.

---

## Delete Protection

`CanBeDeleted(Guid id)` — returns `true` always today. Hook ready for when Catálogo references Presentaciones.

---

## Excel Export

| Sheet | Columns |
|---|---|
| `Presentaciones` | Codigo, Nombre, Fórmula, Empaque, Costo Total, Precio Venta |

---

## Service Layer

| File | Name |
|---|---|
| Interface (data) | `IPresentacionesHandler` |
| JSON implementation | `PresentacionesHandler` |
| Interface (service) | `IPresentacionesService` |
| Service implementation | `PresentacionesService` |
| JSON data file | `presentaciones.json` |
| QA data file | `DataBase/qa/presentaciones.json` (empty `[]`) |

---

## C# Model (`Filtec.Models/Presentacion.cs`)

```csharp
using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Presentacion : BaseItemWithTags, IPricedItem
{
    public string  Name               { get; set; } = "";
    public string? Description        { get; set; }
    public Guid    FormulaId          { get; set; }
    public Guid    PackingId          { get; set; }

    // Pricing — same as IPricedItem
    public double  Revenue            { get; set; }
    public bool    IsProfitPercentage { get; set; } = true;
    public double  Tax                { get; set; }
    public int     Round              { get; set; }
    public List<DiscountItem> Discounts { get; set; } = [];

    // Computed — not persisted
    [JsonIgnore] public double CostoFormula  { get; set; }
    [JsonIgnore] public double CostoEmpaque  { get; set; }
    [JsonIgnore] public double CostoTotal    { get; set; }
    [JsonIgnore] public double SalePrice     { get; set; }

    public string LogicalId       => $"PR{LogicalIdNumber}";
    public int    LogicalIdNumber { get; set; }
}
```

> **Note:** `IPricedItem` is the renamed `IProduct` interface (minus `Amount`). Rename is part of this phase's implementation. See `doc/35-presentaciones.md` — Shared Interface section.

---

## Handler Interface (`Filtec.Data.Interface/IPresentacionesHandler.cs`)

```csharp
using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IPresentacionesHandler : IHandlerWitTags<Presentacion>
{
    bool CanBeDeleted(Guid presentacionId);
    Task<bool> CanBeDeletedAsync(Guid presentacionId);
}
```

---

## JSON Handler (`Filtec.Data.Json/PresentacionesHandler.cs`)

```csharp
using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class PresentacionesHandler(FolderJson confFolderJson)
    : HandlerWitTags<Presentacion>(confFolderJson, "presentaciones.json"), IPresentacionesHandler
{
    public bool CanBeDeleted(Guid presentacionId)
    {
        // Always true for now — hook ready for Catálogo module
        return true;
    }

    public Task<bool> CanBeDeletedAsync(Guid presentacionId) => Task.FromResult(CanBeDeleted(presentacionId));
}
```

---

## Component Files

| File | Role |
|---|---|
| `Components/Presentaciones/PresentacionesList.razor` | List page — BaseTable + tag filter + toolbar + footer totals |
| `Components/Presentaciones/PresentacionesList.razor.css` | Page layout |
| `Components/Presentaciones/PresentacionModal.razor` | Add/edit modal (Width=760) |
| `Components/Presentaciones/PresentacionModal.razor.css` | Modal layout |

Sub-components reused inside `PresentacionModal`:

| Component | Tab | Doc |
|---|---|---|
| `DiscountTable` | Embedded below pricing fields | `doc/ui-screenshots/13-volume-discount.md` |
| `TagSelector` | Tab 1 — Etiquetas de Búsqueda | `doc/14-tag-selector.md` |

---

## Form Model (`PresentacionFormModel`)

```csharp
public class PresentacionFormModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    [MaxLength(255)]
    public string Name { get; set; } = "";

    [MaxLength(3000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "La fórmula es requerida.")]
    public Guid? FormulaId { get; set; }

    [Required(ErrorMessage = "El empaque es requerido.")]
    public Guid? PackingId { get; set; }

    public double Revenue            { get; set; }
    public bool   IsProfitPercentage { get; set; } = true;
    public int    Tax                { get; set; }
    public int    Round              { get; set; }
}
```

---

## Modal: Formula + Packing Selectors

Both are searchable `<Select>` components loaded on modal open:

```csharp
protected override async Task OnOpenAdd()
{
    _formulas = await _formulasService.GetListWithPricesAsync([]);  // need GrossPrice
    _empaques = await _packingService.GetListAsync();
    _costoFormula = _costoEmpaque = _costoTotal = _salePrice = 0;
}

protected override async Task OnOpenEdit(Presentacion item)
{
    // same load, then:
    _model = PresentacionFormModel.From(item);
    await RecalculatePrices();
}
```

**Display text in selectors:**
- Formula → `$"{f.Name}  ₡{FormatHelper.AsCRC(f.GrossPrice)}"`
- Empaque → `$"{e.Name} — {e.Capacidad} {e.UnitSymbol}"`

**On Formula change** (`OnFormulaChanged`):
1. Look up the selected formula in `_formulas`
2. Compute `_costoFormula` via unit conversion (see Price Calculation)
3. Call `RecalculatePrices()`

**On Empaque change** (`OnEmpaqueChanged`):
1. Look up the selected empaque in `_empaques`
2. Set `_costoEmpaque = empaque.Price`
3. Call `RecalculatePrices()`

`RecalculatePrices()` is sync (same rule as Productos — no `Task.Run`):

```csharp
private void RecalculatePrices()
{
    _costoTotal = _costoFormula + _costoEmpaque;
    if (_costoTotal == 0) { _salePrice = 0; return; }
    var tmp = new Presentacion
    {
        CostoTotal         = _costoTotal,
        Revenue            = _model.Revenue,
        IsProfitPercentage = _model.IsProfitPercentage,
        Tax                = _model.Tax / 100.0,
        Round              = _model.Round,
        Discounts          = _discounts,
    };
    tmp.SetCalculatePrices();
    _salePrice = tmp.SalePrice;
    _discountTable?.UpdatePrices(tmp);
}
```

---

## Add Another Behaviour

On **"Sí"** (add another), reset:
- Nombre, Descripción
- FormulaId, PackingId (clear selections)
- `_costoFormula`, `_costoEmpaque`, `_costoTotal`, `_salePrice` → 0
- Discounts, Tags

Keep (same pattern as Productos):
- Revenue, IsProfitPercentage, Tax, Round

---

## Open Questions

1. **CostoFormula source** — ✅ **Resolved: `Formula.GrossPrice`** (raw ingredient cost, before the formula's own markup). The Presentación controls its own margin independently; compounding two markups (Formula + Presentación) would distort the price.

2. **Formula cost freshness** — `CostoFormula` is re-computed from the live formula each time the modal opens (since `_formulas` is loaded fresh). The stored `Presentacion` entity only keeps `FormulaId`; `CostoFormula` is not persisted.
   - The list view must reload via `GetListWithPricesAsync` which re-fetches formulas and recomputes. If ingredient prices change, every Presentación's displayed cost updates automatically on the next refresh.

3. **Unit conversion** — the formula cost is computed per the *formula's output unit*, but the packing capacity is in a *packing unit*. Conversion via `IConverterService` is required (see Price Calculation). Ensure IConverterService handles volume ↔ volume and mass ↔ mass; if units are incompatible, log a warning and fall back to using `Formula.Amount` directly.

4. **Tabs layout** — `DiscountTable` could live in a tab like Productos ("Descuento por volumen") or be placed directly below the pricing fields without a tab. Recommendation: keep it in a tab for consistency with Productos; it keeps the modal cleaner.

---

## SQL Handler (`Filtec.Data.Sql/PresentacionesHandler.cs`)

Follows `ProductsHandler` pattern (has Discounts sub-table, no Suppliers):

```csharp
internal class PresentacionesHandler(IDbContext applicationDbContext, ILogger<PresentacionesHandler> logger)
    : HandlerWithTags<Presentacion>(applicationDbContext, logger), IPresentacionesHandler
{
    internal override string SqlSelectAll    => "SELECT * FROM Presentaciones ORDER BY LogicalIdNumber;";
    internal override string SqlSelectSingle  => $"SELECT * FROM Presentaciones WHERE Id = @Id;{SelectSubTables}";
    private string SelectSubTables = @"
SELECT SearchTagId   FROM Presentaciones_SearchTags WHERE PresentacionId = @Id;
SELECT FromQuantity, ToQuantity, Discount FROM Presentaciones_Discounts WHERE PresentacionId = @Id;";
    internal override string SqlAdd => @"INSERT INTO Presentaciones
    (Id, Name, Description, FormulaId, PackingId, Revenue, IsProfitPercentage, Tax, Round,
     CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @Name, @Description, @FormulaId, @PackingId, @Revenue, @IsProfitPercentage, @Tax, @Round,
     @CreateDateTime, @UpdateDateTime);";
    internal override string SqlUpdate => @"UPDATE Presentaciones SET
    Name=@Name, Description=@Description, FormulaId=@FormulaId, PackingId=@PackingId,
    Revenue=@Revenue, IsProfitPercentage=@IsProfitPercentage, Tax=@Tax, Round=@Round,
    UpdateDateTime=@UpdateDateTime
WHERE Id=@Id;";
    internal override string SqlDelete => $"{SqlDeleteSubQueries}\r\nDELETE FROM Presentaciones WHERE Id=@Id;";
    internal override string SqlDeleteSubQueries => @"
DELETE FROM Presentaciones_SearchTags WHERE PresentacionId = @Id;
DELETE FROM Presentaciones_Discounts  WHERE PresentacionId = @Id;";
    internal override string SqlGetAllTags => @"SELECT st.Id FROM SearchTags AS st
INNER JOIN Presentaciones_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => @"SELECT p.* FROM Presentaciones AS p
INNER JOIN Presentaciones_SearchTags AS pst ON p.Id = pst.PresentacionId
WHERE pst.SearchTagId IN @ids ORDER BY p.Name";
    internal string CanDelete => "SELECT COUNT(*) FROM Catalogo WHERE PresentacionId = @Id";

    // GetList loads SearchTagsIds + Discounts via SelectSubTables (no Suppliers).
    // AddRows inserts into Presentaciones_Discounts and Presentaciones_SearchTags.
    // CanBeDeleted queries CanDelete (always 0 until Catálogo is built).
}
```

---

## SQL Tables (`SqlQuery.sql` — add after `Packings_SearchTags`)

```sql
-- ── Presentaciones ────────────────────────────────────────────────────────────

CREATE TABLE Presentaciones (
    Id                 UNIQUEIDENTIFIER PRIMARY KEY,
    Name               NVARCHAR(255)    NOT NULL,
    Description        NVARCHAR(3000)   NULL,
    LogicalIdNumber    INT              IDENTITY(1,1) NOT NULL,
    FormulaId          UNIQUEIDENTIFIER NOT NULL,
    PackingId          UNIQUEIDENTIFIER NOT NULL,
    Round              INT              NOT NULL DEFAULT 0,
    Revenue            FLOAT            NOT NULL DEFAULT 0,
    IsProfitPercentage BIT              NOT NULL DEFAULT 1,
    Tax                FLOAT            NOT NULL DEFAULT 0,
    CreateDateTime     DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime     DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (FormulaId) REFERENCES Formulas(Id),
    FOREIGN KEY (PackingId) REFERENCES Packings(Id)
);
GO

CREATE TABLE Presentaciones_Discounts (
    PresentacionId UNIQUEIDENTIFIER NOT NULL,
    FromQuantity   INT,
    ToQuantity     INT,
    Discount       FLOAT,
    FOREIGN KEY (PresentacionId) REFERENCES Presentaciones(Id)
);
GO

CREATE TABLE Presentaciones_SearchTags (
    PresentacionId UNIQUEIDENTIFIER NOT NULL,
    SearchTagId    UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (PresentacionId) REFERENCES Presentaciones(Id),
    FOREIGN KEY (SearchTagId)    REFERENCES SearchTags(Id)
);
GO
```
