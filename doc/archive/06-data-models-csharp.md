# C# Data Models — Filtec.Models

> **Note:** This document replaces `06-data-models-typescript.md`. There are no TypeScript models. Blazor components use the existing C# classes from `Filtec.Models` directly.

---

## Overview

All domain models live in `Filtec.Models` and are used unchanged throughout the stack:
- **Filtec.Data.Sql** — Dapper maps SQL rows to these classes
- **Filtec.Services** — business logic operates on these classes
- **Filtec.Admin** — Blazor components bind directly to these classes

No model duplication. No serialization layer for CRUD (Blazor Server calls services in-process).

---

## Existing Classes (do not modify unless necessary)

### BaseItem / BaseItemWithTags

```
BaseItem
  Id: Guid
  Name: string
  CreateDateTime: DateTime
  UpdateDateTime: DateTime

BaseItemWithTags : BaseItem
  SearchTagsIds: List<Guid>
```

Audit trail (who created/updated) is tracked in the shared `History` table — not on each domain model. See History Table section below.

### Formula

```
Formula : BaseItemWithTags
  Round: int
  Revenue: double
  IsProfitPercentage: bool
  Amount: double
  Tax: double
  UnitSymbol: string
  UnitOf: string (enum name)
  GrossPrice: double         ← calculated by FormulaHelper.SetCalculatePrices()
  SalePrice: double          ← calculated
  UnitPrice: double          ← calculated
  Materials: List<MaterialItem>
  Discounts: List<DiscountItem>
```

### MaterialItem (formula ingredient)

```
MaterialItem
  MaterialId: Guid
  UnitSymbol: string
  Amount: double
  Round: int
  Price: double              ← calculated (ingredient cost contribution)
  Name: string?              ← enriched by service
  UnitOf: string?            ← enriched by service
```

### DiscountItem (volume discount tier)

```
DiscountItem
  FromQuantity: int
  ToQuantity: int?           ← null = open-ended (no upper bound)
  Discount: double           ← percentage value (e.g. 15 = 15%); 0 = full price tier (valid)
  Price: double              ← [JsonIgnore] calculated: basePrice × (1 - Discount/100)
```

### Material

```
Material : BaseItemWithTags
  LogicalIdNumber: int       ← auto-generated; LogicalId = "M{LogicalIdNumber}" (computed)
  Amount: double
  UnitSymbol: string
  UnitOf: string
  Price: double
  PriceByUnit: double        ← [JsonIgnore] computed property: Price / Amount — no setter
  Suppliers: List<Guid>      ← supplier IDs linked to this material
```

### Product

```
Product : BaseItemWithTags, IProduct
  LogicalIdNumber: int
  Round: int
  Revenue: double
  IsProfitPercentage: bool
  Amount: double
  Tax: double
  UnitSymbol: string
  UnitOf: string
  GrossPrice: double              ← stored in DB
  [JsonIgnore] SalePrice: double  ← NOT stored; computed by GetListWithPrices
  [JsonIgnore] UnitPrice: double  ← NOT stored; computed by GetListWithPrices
  Discounts: List<DiscountItem>
  Suppliers: List<Guid>           ← supplier IDs linked to this product
  [JsonIgnore] SupplierCount: int ← computed: Suppliers.Count
```

**Key difference from Formula:** `SalePrice` and `UnitPrice` are `[JsonIgnore]` — not stored in DB. They must be recomputed before display via `SetCalculatePrices()`. Formula stores all three price fields.

### IProduct (shared interface)

Both `Formula` and `Product` implement `IProduct`. Used by `FormulaHelper.SetCalculatePrices()` and `DiscountTable.UpdateDiscounts()` so those helpers work on either type without casting.

```csharp
// Filtec.Models/IProduct.cs
public interface IProduct
{
    string Name              { get; set; }
    double GrossPrice        { get; set; }
    double SalePrice         { get; set; }
    double UnitPrice         { get; set; }
    double Revenue           { get; set; }
    bool   IsProfitPercentage { get; set; }
    double Tax               { get; set; }
    double Amount            { get; set; }
    string UnitSymbol        { get; set; }
    string UnitOf            { get; set; }
    int    Round             { get; set; }
    List<DiscountItem> Discounts { get; set; }
}
```

---

### Supplier

```
Supplier : BaseItemWithTags
  Description: string
  StartWorkingHours: TimeSpan
  EndWorkingHours: TimeSpan
  DaysOfWeek: string         ← comma-separated English enum names: "Monday,Tuesday,..."
  SupplierContact: List<SupplierContact>
  ContactsCount: int         ← [JsonIgnore] computed: SupplierContact.Count
```

### SupplierContact

```
SupplierContact
  SupplierId: Guid           ← [JsonIgnore] — parent supplier's ID (set by handler)
  Name: string
  Phone: string
  Email: string
  CreateDateTime: DateTime
  UpdateDateTime: DateTime
  IsUpdate: bool             ← [JsonIgnore] — false = new; true = existing (used by service layer)
```

### SearchTag

```
SearchTag : BaseItem
  (no additional fields)
```

---

## History Table

A single shared audit table tracks all create/update/delete operations across every main data table. No audit columns on domain models — `BaseItem` stays clean.

### Schema

```
History
  Id:         Guid        PRIMARY KEY
  TableName:  string      — name of the affected table (e.g. "Materials", "Formulas")
  ForeignKey: Guid        — Id of the affected record in that table
  Date:       DateTime    — UTC timestamp of the operation
  UserId:     string?     — AspNetUsers.Id of the acting user (null = system/seed)
  Note:       string?     — human-readable description (e.g. "Created", "Updated name", "Deleted")
```

### SQL — SQL Server

```sql
CREATE TABLE History (
    Id          UNIQUEIDENTIFIER  PRIMARY KEY DEFAULT NEWID(),
    TableName   NVARCHAR(100)     NOT NULL,
    ForeignKey  UNIQUEIDENTIFIER  NOT NULL,
    Date        DATETIME2         NOT NULL DEFAULT GETUTCDATE(),
    UserId      NVARCHAR(450)     NULL,
    Note        NVARCHAR(1000)    NULL,
    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id)
);
```

### SQL — PostgreSQL

```sql
CREATE TABLE IF NOT EXISTS History (
    Id          UUID            PRIMARY KEY DEFAULT gen_random_uuid(),
    TableName   VARCHAR(100)    NOT NULL,
    ForeignKey  UUID            NOT NULL,
    Date        TIMESTAMPTZ     NOT NULL DEFAULT NOW(),
    UserId      VARCHAR(450)    NULL,
    Note        VARCHAR(1000)   NULL,
    FOREIGN KEY (UserId) REFERENCES "AspNetUsers"("Id")
);
```

### C# Model

```csharp
// Filtec.Models/History.cs
public class History
{
    public Guid Id { get; set; }
    public string TableName { get; set; } = "";
    public Guid ForeignKey { get; set; }
    public DateTime Date { get; set; }
    public string? UserId { get; set; }
    public string? Note { get; set; }
}
```

### Usage pattern

```csharp
// Called from service layer after each write operation
await _historyHandler.AddAsync(new History
{
    TableName = "Materials",
    ForeignKey = material.Id,
    Date = DateTime.UtcNow,
    UserId = currentUserId,
    Note = "Created"
});
```

### Notes

- `UserId` is `string?` to match `IdentityUser.Id` (Identity's default key type is `string`).
- `ForeignKey` is not a database-level FK — it points into different tables depending on `TableName`. The relationship is resolved in application code only.
- No index on `ForeignKey` by default; add one if "show history for this record" becomes a common UI feature.

---

### IHistoryHandler — Interface

`History` does not extend `BaseItem`, so it does **not** use the base `Handler<T>`. It gets a dedicated interface and implementation.

```csharp
// Filtec.Data.Interface/IHistoryHandler.cs
public interface IHistoryHandler
{
    // Sync — WinForms backward compat
    bool Add(History entry);
    List<History> GetByForeignKey(Guid foreignKey);

    // Async — web (Blazor Server)
    Task<bool> AddAsync(History entry);
    Task<List<History>> GetByForeignKeyAsync(Guid foreignKey);
}
```

Operations are **write + read only** — no Update, no Remove. History is immutable.

---

### HistoryHandler — SQL Implementation

```csharp
// Filtec.Data.Sql/HistoryHandler.cs
internal class HistoryHandler(IDbContext applicationDbContext, ILogger<HistoryHandler> logger)
    : IHistoryHandler
{
    private const string SqlAdd = @"
        INSERT INTO History (Id, TableName, ForeignKey, Date, UserId, Note)
        VALUES (@Id, @TableName, @ForeignKey, @Date, @UserId, @Note);";

    private const string SqlGetByForeignKey = @"
        SELECT * FROM History
        WHERE ForeignKey = @ForeignKey
        ORDER BY Date DESC;";

    public bool Add(History entry)
    {
        entry.Id = Guid.NewGuid();
        entry.Date = DateTime.UtcNow;
        try
        {
            using var connection = applicationDbContext.GetConnection();
            return connection.Execute(SqlAdd, entry) == 1;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "History write failed for {TableName} {ForeignKey}", entry.TableName, entry.ForeignKey);
            return false;
        }
    }

    public async Task<bool> AddAsync(History entry)
    {
        entry.Id = Guid.NewGuid();
        entry.Date = DateTime.UtcNow;
        try
        {
            using var connection = applicationDbContext.GetConnection();
            return await connection.ExecuteAsync(SqlAdd, entry) == 1;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "History write failed for {TableName} {ForeignKey}", entry.TableName, entry.ForeignKey);
            return false;
        }
    }

    public List<History> GetByForeignKey(Guid foreignKey)
    {
        try
        {
            using var connection = applicationDbContext.GetConnection();
            return connection.Query<History>(SqlGetByForeignKey, new { ForeignKey = foreignKey }).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "History read failed for {ForeignKey}", foreignKey);
            return [];
        }
    }

    public async Task<List<History>> GetByForeignKeyAsync(Guid foreignKey)
    {
        try
        {
            using var connection = applicationDbContext.GetConnection();
            var results = await connection.QueryAsync<History>(SqlGetByForeignKey, new { ForeignKey = foreignKey });
            return results.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "History read failed for {ForeignKey}", foreignKey);
            return [];
        }
    }
}
```

**Key design decisions:**
- Does **not** extend `Handler<T>` — `History` has no `Name`, `CreateDateTime`, `UpdateDateTime` from `BaseItem`
- History writes happen **outside** the domain handler transaction — if history write fails, the main operation is not rolled back
- `Date` and `Id` are always set by the handler, never by the caller
- Errors are swallowed + logged — a failed audit write must never crash a business operation

---

### Registration — ServicesRegistry

```csharp
// Add alongside the other handlers in RegistryHandlers()
services.AddSingleton<IHistoryHandler, HistoryHandler>();
```

---

### Usage pattern — from service layer

```csharp
// After a successful domain operation:
await _historyHandler.AddAsync(new History
{
    TableName = "Formulas",
    ForeignKey = formula.Id,
    UserId = currentUserId,   // from AuthenticationStateProvider
    Note = "Created"
});
```

---

## View-Model Classes (NEW — to create in Filtec.Admin)

When a form needs fields that differ from the domain model (e.g., separate Type + Symbol selects), create a view-model in `Filtec.Admin/Models/`:

```
Filtec/Filtec.Admin/Models/
├── MaterialFormModel.cs
├── FormulaFormModel.cs
├── ProductFormModel.cs
├── SupplierFormModel.cs
└── SearchTagFormModel.cs
```

These are simple POCOs with data annotations for Blazor `EditForm` validation. They are mapped to/from domain models at the component level.

### Example — MaterialFormModel

```csharp
public class MaterialFormModel
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(200)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "El tipo de unidad es requerido")]
    public string? UnitOf { get; set; }

    [Required(ErrorMessage = "El símbolo es requerido")]
    public string? UnitSymbol { get; set; }

    [Required]
    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public decimal Amount { get; set; }

    [Required]
    [Range(0.001, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal Price { get; set; }

    public List<Guid> SupplierIds { get; set; } = [];
    public List<Guid> SearchTagsIds { get; set; } = [];
}
```

---

## Unit Types

Unit types and symbols come from the `UnitOf` and `Converters` projects (already in solution).

The Blazor app loads these at startup and caches them in a singleton service (unit types don't change at runtime). The `UnitSelect` shared component reads from this cached service.

---

## Currency Formatting

Use `CultureInfo` for consistent currency display:

```csharp
// Filtec.Admin/Helpers/FormatHelper.cs
public static class FormatHelper
{
    public static readonly CultureInfo CRC  = new("es-CR");
    public static readonly CultureInfo USD  = new("en-US");
    private static readonly CultureInfo _esCR = new("es-CR");

    // Currency
    public static string AsCRC(double value)  => value.ToString("C3", CRC);   // ₡1.234,567
    public static string AsUSD(double value)  => value.ToString("C3", USD);   // $1,234.567
    public static string AsDash(double? value) => value.HasValue ? AsCRC(value.Value) : "—";

    // Percentage — canonical name is AsPercentage (matches WinForms .ToPercentage() semantics)
    public static string AsPercentage(double value) => value.ToString("P2", CRC);  // 18,50%

    // Time — format TimeSpan as "HH:mm"
    public static string AsTime(TimeSpan t) => $"{(int)t.TotalHours:D2}:{t.Minutes:D2}";

    // Days of week — "5 dias" count from CSV string "Monday,Tuesday,..."
    public static string FormatDays(string csv)
    {
        var days = csv.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return $"{days.Length} dia{(days.Length != 1 ? "s" : "")}";
    }

    // Amount + unit symbol — "500 Grams" for Product list Cantidad column
    public static string FormatAmount(Product p)
    {
        var symbol = _unitService?.GetDisplayName(p.UnitOf, p.UnitSymbol) ?? p.UnitSymbol;
        return $"{p.Amount} {symbol}";
    }
}
```

> `FormatAmount` requires `IUnitOfTypesService` injected at the component level — pass the display name from the component's cached unit service rather than calling `FormatAmount(product)` with a static helper. The table column uses `GetValue = p => $"{p.Amount} {_unitService.GetDisplayName(p.UnitOf, p.UnitSymbol)}"` directly.

Used in Blazor components: `@FormatHelper.AsCRC(material.Price)`, `@FormatHelper.AsTime(supplier.StartWorkingHours)`

---

## Orphan Class — SuppliersContact ✅ DELETED

`Filtec.Models/SuppliersContact.cs` defined a class `SuppliersContact : BaseItem` with `Description`, `StartWorkingHours`, `EndWorkingHours`. It was **not the same** as `SupplierContact` (the nested contact model inside `Supplier.cs`), and was referenced nowhere.

**Deleted** in the dead-code pass, confirmed by a repo-wide search that found only its own declaration. `SupplierContact` (singular) is the live type — don't confuse the two if you read older docs.
