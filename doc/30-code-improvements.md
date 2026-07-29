# Code Improvements — Backlog

Identified during the third audit pass (2026-05-22). Split into **bugs** (wrong behavior today) and **design improvements** (correctness/consistency).

---

## Bugs — Fix First

### 0. `TagSelector` shows (and can save) the previous record's tags — ✅ FIXED 2026-07-27

**Files:** `src/Filtec.Admin/Components/TagSelector/TagSelector.razor:83-96`, `Components/BaseModal/BaseModal.razor:14`

`BaseModal` renders `@ChildContent` unconditionally — AntDesign's `Modal` only toggles `Visible`, so the
modal's contents are **never disposed**. `TagSelector` therefore keeps its `_selected` list for the whole
circuit, and it only ever populates that list when it is empty:

```csharp
protected override void OnParametersSet()
{
    if (_selected.Count == 0 && (SelectedIds.Count > 0 || NewNames.Count > 0))
    { /* build _selected from SelectedIds */ }
}
```

Once `_selected` is non-empty it is never re-synced, so `OnOpenEdit`'s fresh `_selectedTagIds` is ignored.
Edit record A (tags X, Y) → close → edit record B: B's Etiquetas tab shows X and Y, and **saving B writes
X and Y to B**, because `SaveAsync` takes its ids from `_tagSelector.ResolveAsync()` (i.e. from `_selected`).

Affects every modal with a TagSelector: Materiales, Empaques, Fórmulas, Presentaciones, Productos,
Proveedores. Found while writing the tag-cascade QA test — that test asserts the persisted JSON precisely
because the modal's chips cannot be trusted.

**Fixed** by re-syncing on every change of the bound values instead of only when `_selected` is empty:
the component tracks what it last built from (`_syncedIds` / `_syncedNames`) and rebuilds when either
differs. Lossless because all six modals two-way bind **both** `SelectedIds` and `NewNames`, so a
half-typed purple chip survives the rebuild. An id the `AllTags` snapshot does not know is kept as the
chip already on screen rather than dropped — dropping it would have stripped the tag from the record on
the next save.

Guarded by `qa/specs/tag-propagation.spec.mjs` → *"a modal reopened on another record shows that
record's tags…"*. That test was verified against the **unfixed** component first: it fails with
`Expected: 0, Received: 1` on the untagged record's chips, so it genuinely pins the bug.

---

### 1. `CanByDeleted` logic inverted — `MaterialsHandler.cs` (JSON)

**File:** `src/Filtec.Data.Json/MaterialsHandler.cs`

```csharp
// ❌ Current — returns true when material IS used (cannot be deleted)
var results = formulasHandler.GetList().Any(p => p.Materials.Any(f => f.MaterialId == materialId));
return results;

// ✅ Fix
return !results;
```

---

### 2. `Handler.Update()` crashes when item not found — `Handler.cs` (JSON)

**File:** `src/Filtec.Data.Json/Handlers/Handler.cs`

`FindIndex` returns -1 when the item does not exist. `Repo[-1]` throws `IndexOutOfRangeException`.

```csharp
// ❌ Current
var index = Repo.FindIndex(p => p.Id == item.Id);
Repo[index] = item;

// ✅ Fix
var index = Repo.FindIndex(p => p.Id == item.Id);
if (index < 0) return false;
Repo[index] = item;
```

---

### 3. `LogicalIdNumber` reassigned on every Update — `MaterialsHandler.cs` + `ProductsHandler.cs` (JSON)

**Files:** `src/Filtec.Data.Json/MaterialsHandler.cs`, `src/Filtec.Data.Json/ProductsHandler.cs`

Every `Update()` call generates a new `LogicalIdNumber` (max+1), breaking the stable logical ID. Should only be assigned once during `Add`.

```csharp
// ❌ Current — runs on Update too
public override bool Update(Material item)
{
    item.LogicalIdNumber = GetList().Max(p => p.LogicalIdNumber) + 1;
    return base.Update(item);
}

// ✅ Fix — move to Add only, remove from Update
public override bool Add(Material item)
{
    item.LogicalIdNumber = (GetList().Max(p => (int?)p.LogicalIdNumber) ?? 0) + 1;
    return base.Add(item);
}

public override bool Update(Material item) => base.Update(item);
```

Same fix applies to `ProductsHandler`.

> Note: SQL handler is not affected — `SqlUpdate` does not include `LogicalIdNumber`.

---

### 4. Null dereference in `Get()` — `ProductosService.cs` + `FormulasService.cs`

**Files:** `src/Filtec.Services/ProductosService.cs`, `src/Filtec.Services/FormulasService.cs`

`Handler.Get(id)` returns `null` when the id does not exist. Calling methods on the result without a null check crashes.

```csharp
// ❌ ProductosService — crashes if id not found
var item = Handler.Get(id);
item.SetCalculatePrices();

// ✅ Fix
var item = Handler.Get(id);
if (item == null) return null;
item.SetCalculatePrices();
```

```csharp
// ❌ FormulasService — crashes if id not found
var recipe = base.Get(id);
SetMoreInformation(recipe, cache, products);

// ✅ Fix
var recipe = base.Get(id);
if (recipe == null) return null;
SetMoreInformation(recipe, cache, products);
```

---

### 5. `SearchTagsHandler.SqlAdd` missing timestamp columns

**File:** `src/Filtec.Data.Sql/SearchTagsHandler.cs`

`SearchTag` extends `BaseItem` which has `CreateDateTime` and `UpdateDateTime`, but `SqlAdd` omits them — timestamps are never saved.

```sql
-- ❌ Current
INSERT INTO SearchTags (Id, Name) VALUES (@Id, @Name)

-- ✅ Fix
INSERT INTO SearchTags (Id, Name, CreateDateTime, UpdateDateTime)
VALUES (@Id, @Name, @CreateDateTime, @UpdateDateTime)
```

---

### 6. `SearchTagsHandler.SqlDelete` — missing link tables — ✅ FIXED

**File:** `src/Filtec.Data.Sql/SearchTagsHandler.cs`

The table name was corrected earlier, but two link tables were still missing: `Packings_SearchTags` and
`Presentaciones_SearchTags`, both added with the newer modules. Deleting a tag carried by an empaque or
a presentación raised an FK violation that `ExecuteTransactionAsync` swallowed into a bare
"Error al eliminar el registro."

All six link tables are now listed. `src/Filtec.Data.Json/SearchTagsHandler` overrides `Remove` to do the
same scrub, since the JSON store has no FKs and instead kept dangling ids in `SearchTagsIds`. Guarded by
`qa/specs/searchtags.spec.mjs`.

---

### 7. `SuppliersHandler.SqlDelete` — wrong statement order + missing table — ✅ FIXED

**File:** `src/Filtec.Data.Sql/SuppliersHandler.cs`

`SqlDelete` ran `DELETE FROM Suppliers` **before** `Materials_Suppliers` / `Products_Suppliers`, so the
parent delete FK-violated whenever a link row existed, and `Packings_Suppliers` was never cleaned at
all. Now every referencing row goes first, `Packings_Suppliers` included.

> ⚠ **The fix originally proposed here — moving those deletes into `SqlDeleteSubQueries` — would have
> introduced a worse bug.** `Handler.UpdateAsync` runs `SqlDeleteSubQueries` and then `AddRowsAsync`,
> and `AddRows` only re-inserts contacts and tags. Listing `Materials_Suppliers` / `Products_Suppliers`
> there would silently unlink every material and product from the supplier on each edit. Cross-module
> link rows belong in `SqlDelete` only.

---

## Design Improvements

### 8. `IBaseService.Get()` should return `T?`

**File:** `src/Filtec.Services.Interface/BaseServices/IBaseService.cs`

Interface declares `T Get(Guid id)` (non-nullable) but the handler implementation returns `T?`. Callers assume the return is never null — a contract lie that hides bugs.

```csharp
// ❌ Current
T Get(Guid id);

// ✅ Fix
T? Get(Guid id);
```

---

### 9. `SuppliersHandler.Add()` timestamp logic inverted — JSON handler

**File:** `src/Filtec.Data.Json/SuppliersHandler.cs`

When adding a brand-new supplier, all contacts are new (`IsUpdate = false`). The current `if (c.IsUpdate)` condition means timestamps are **never set** on Add. The SQL handler correctly uses `c.IsUpdate ? c.CreateDateTime : date`.

```csharp
// ❌ Current — condition is backwards for Add
public override bool Add(Supplier item)
{
    item.SupplierContact.ForEach(c =>
    {
        if (c.IsUpdate)
            c.CreateDateTime = c.UpdateDateTime = DateTime.UtcNow;
    });
    return base.Add(item);
}

// ✅ Fix
public override bool Add(Supplier item)
{
    item.SupplierContact.ForEach(c =>
    {
        if (!c.IsUpdate)
            c.CreateDateTime = c.UpdateDateTime = DateTime.UtcNow;
    });
    return base.Add(item);
}
```

---

### 10. CS9107 warning — `handler` captured twice in service constructors

**Files:** `src/Filtec.Services/SuppliersServices.cs`, `src/Filtec.Services/SearchTagsServices.cs`

The primary constructor parameter `handler` is both passed to the base class and stored as a field by the compiler, triggering CS9107. Use the base class `Handler` property instead of re-capturing the parameter.

```csharp
// ❌ Current — handler captured twice
internal class SuppliersServices(ISuppliersHandler handler)
    : BaseServiceWitTags<Supplier, ISuppliersHandler>(handler), ISuppliersServices
{
    public List<Supplier> GetByIds(List<Guid> ids)
        => !ids.Any() ? [] : handler.GetByIds(ids);  // references the parameter
}

// ✅ Fix — use Handler (base property) instead
public List<Supplier> GetByIds(List<Guid> ids)
    => !ids.Any() ? [] : Handler.GetByIds(ids);
```

---

### 11. `dbo.` prefix in `ProductsHandler.SqlGetMaterialsSuppliers`

**File:** `src/Filtec.Data.Sql/ProductsHandler.cs`

Hard-coded `dbo.` schema prefix breaks PostgreSQL (which uses `public` schema by default).

```sql
-- ❌ Current
SELECT p.LogicalIdNumber, s.Name FROM dbo.Products AS p
INNER JOIN dbo.Products_Suppliers AS ps ON p.Id = ps.ProductId
INNER JOIN dbo.Suppliers AS s ON ps.SupplierId = s.Id

-- ✅ Fix — remove dbo. prefix (matches all other SQL in the project)
SELECT p.LogicalIdNumber, s.Name FROM Products AS p
INNER JOIN Products_Suppliers AS ps ON p.Id = ps.ProductId
INNER JOIN Suppliers AS s ON ps.SupplierId = s.Id
```

---

### 12. Remove the dead sync service/handler overloads — ✅ DONE

The async migration had been deliberately *additive*: every sync method was kept alongside its async
counterpart for a caller that no longer exists. The public surface of both layers is now async-only.

**Removed:** the five sync members of `IHandler<T>` / `IBaseService<T>`, the two of
`IHandlerWitTags<T>` / `IBaseServiceWitTags<T>`, and every sync sibling of an async method on the
concrete handlers and services (`CanByDeleted`, `CanBeDeleted`, `IsSupplierUsed`, `IsPackingUsed`,
`IsFormulaUsed`, `GetSuppliers`, `GetByIds`, `GetByMaterialId`, `GetList(ids)`, `GetListWithPrices`,
plus every `GetList`/`Get`/`Add`/`AddRows` override in `Filtec.Data.Sql`). In `Filtec.Data.Sql` that
also retired the now-unreachable `Execute`, `ExecuteTransaction` and `ParallelRequest` helpers.

**Two things worth knowing for anyone reading the diff:**

- **`Filtec.Data.Json` keeps synchronous bodies — as `protected`.** Its store is a file-backed
  `List<T>`, so the work genuinely is synchronous; the async members wrap it in `Task.FromResult`.
  What changed is visibility: the sync methods are implementation detail of the JSON handlers, not
  public API. Two JSON handlers had reached *across* to another handler's sync API
  (`MaterialsHandler` → `formulasHandler.GetList()`, `ProductsHandler`/`PackingHandler` →
  `suppliersHandler.GetList()`); those calls are now awaited.
- **`SupplierLinker.razor` was the only component still on the sync path** (`GetList()` in
  `OnInitialized`, `GetByIds()` in `ApplySelection`). Now `OnInitializedAsync` + `GetByIdsAsync`.
  Everything else in `Filtec.Admin` was already async — the 26 remaining sync call sites were all in
  `Filtec.Admin.Tests`, and they were converted with their `Moq` setups.

This also resolves item **8** (`IBaseService.Get()` should return `T?`) — the offending sync `Get` is gone.

Verified with `dotnet build` (0 warnings, 0 errors), `dotnet test` (199 passed) and a full headed
Playwright pass against the JSON data source.

---

### 13. `NpgsqlDbContext` is implemented but never registered

**Priority: Low** — `src/Filtec.Data.Sql/Database/NpgsqlDbContext.cs` implements `IDbContext`, but `Dependency/ServicesRegistry.cs:21` only ever registers `SqlClientDbContext`:

```csharp
services.AddSingleton<IDbContext, SqlClientDbContext>();   // Npgsql variant never wired
```

So PostgreSQL support is **unreachable at runtime today**.

**The "drop it" path is now partly taken:** `SQL/SqlCreateDB.postgresql.sql` and `SQL/SqlQuery.postgresql.sql` are deleted, along with their `Formula.Calculator.slnx` entries and the `doc/24-solution-structure.md` listing. PostgreSQL is explicitly out of scope.

Still to remove to finish the job: `NpgsqlDbContext.cs`, the `Npgsql` package reference, and the `PostgreSqlConnection` setting in `appsettings.json`.

---

### 14. Authentication — what's actually left

**Priority: High before production.** `26-authentication.md` was deleted because it described a design that was never built (ASP.NET Core Identity, 4 seeded roles, credentials in AWS SSM Parameter Store). What exists instead is custom cookie auth: `AccountEndpoints`, `LoginModal`, `UserAccount`, and `AccessPolicy` — now enforced in the service layer. See `doc/39-app-behavior-map.md` §16 for the full doc-vs-code diff.

The genuinely open items, preserved here so they aren't lost with that doc:

- **Passwords are stored in plaintext.** `UserAccounts.Password` is `NVARCHAR(50)` in `SQL/SqlQuery.sql` — too short for any real hash (bcrypt needs 60, PBKDF2-base64 more), so adding hashing means widening the column too.
- **No CSRF protection on login.** Worth reading alongside the two antiforgery mechanisms already in play — `[ValidateAntiForgeryToken]` on controllers vs Minimal API auto-validation on `[FromForm]` binding.
- **`AllowedHosts` is `"*"`** in `appsettings.json` — a deployment decision, not a code one.
- **No `UNIQUE` on `UserAccounts.UserName`** in either backend. Both currently fail *closed* rather than picking a winner — SQL uses `QuerySingleOrDefaultAsync` (`src/Filtec.Data.Sql/UserAccountsHandler.cs:48`), which throws when two rows match, and the JSON handler takes 2 and returns `null` unless exactly one matched (`src/Filtec.Data.Json/UserAccountsHandler.cs:20-28`). Safe, but the failure mode is an exception or a silent "bad credentials" rather than a clear error, so the constraint still belongs in the schema.

---

## Summary

| # | File | Type | Priority |
|---|------|------|----------|
| 1 | `MaterialsHandler.cs` (JSON) | Bug — inverted logic | High |
| 2 | `Handler.cs` (JSON) | Bug — crash on Update | High |
| 3 | `MaterialsHandler/ProductsHandler.cs` (JSON) | Bug — data corruption | High |
| 4 | `ProductosService/FormulasService.cs` | Bug — null crash | High |
| 5 | `SearchTagsHandler.cs` (SQL) | Bug — data loss | High |
| 6 | `SearchTagsHandler.cs` (SQL) | Bug — orphan rows | High |
| 7 | `SuppliersHandler.cs` (SQL) | Bug — orphan rows | High |
| 8 | `IBaseService.cs` | Design — null contract | Medium |
| 9 | `SuppliersHandler.cs` (JSON) | Bug — timestamps never set | Medium |
| 10 | `SuppliersServices/SearchTagsServices.cs` | Design — CS9107 warning | Low |
| 11 | `ProductsHandler.cs` (SQL) | Bug — PostgreSQL compat | Low (SQL Server only) |
| 12 | `IBaseService.cs` + 4 projects | Design — dead sync API surface | Medium |
| 13 | `NpgsqlDbContext.cs` | Design — implemented but never DI-registered | Low |

---

## Pending Analysis — Areas Not Yet Reviewed

These areas have not been audited. Each could surface additional bugs or migration risks.

### A. `FormulaHelper.cs` — Price Calculation Logic ✅ Audited

**Math is correct.** Calculation order: GrossPrice → Revenue → Tax → SalePrice → UnitPrice → Discounts.

**`ToRoundUp` always ceiling-rounds — intentional by design.** Every price is always rounded up (never down). This is a deliberate business decision so the company never loses money on rounding. Do not change this to `Math.Round`.

**Remaining cleanup (cosmetic only):**
- Dead variable `priceValue` + stray `;` on line 31–32 — remove
- Redundant `ganancia != 0` branch — both paths produce the same result mathematically
- `discount.Discount.ToType<double>()` — `Discount` is already `double`; replace with `discount.Discount` directly

**What to verify:**
- Revenue calculation: flat vs percentage (`IsProfitPercentage`) branch ✅
- Tax applied before or after revenue markup ✅ (after)
- Rounding: `ToRoundUp()` applied at the right step for each price field ✅
- `UnitPrice = SalePrice / Amount` — what happens when `Amount` is 0 or very small
- `DiscountItem.Price` computed correctly from base price × (1 − Discount/100)

**Risk if wrong:** every formula and product shows incorrect prices silently.

---

### B. SQL Handler Base Class (`Handler.cs` — SQL side)

**Priority: Medium** — the JSON handler base was audited and had a `FindIndex -1` bug. The SQL base class (`Execute`, `ExecuteTransaction`, `GetDetails`) has not been read.

**What to verify:**
- `ExecuteTransaction` rollback path — does it call `transaction.Rollback()` or rely on `using` + exception?
- `GetDetails` — is it called after multi-row `SqlSelectSingle` queries for all entity types?
- `Execute` error handling — does it swallow exceptions or rethrow?

---

### C. Legacy form-parity audit — ✅ CLOSED

**Closed.** The Blazor implementation plus its Playwright suites are the source of truth for validation
rules; `doc/39-app-behavior-map.md` records what they actually do.

**The one finding worth keeping** — **`Price >= 1` vs `> 0`**: the old material form rejected prices
below 1 while the spec said `> 0`. The Blazor implementation uses `> 0`.

---

### D. Dependency Injection Registry

**Priority: Medium** — `RegistryHandlers()` and `RegistryServices()` wire the entire app. If a handler or service is missing, the app crashes at startup with a hard-to-diagnose DI exception.

**What to verify:**
- Every `IHandler` and `IService` has a registration
- SQL vs JSON data-source switch is complete — both branches register all the same interfaces
- `IHistoryHandler` registration (planned addition per doc/27) is not forgotten
- Singleton vs Scoped vs Transient lifetimes are correct

---

### E. JSON Handler Base Classes (`HandlerWitTags<T>`)

**Priority: Low** — `GetList(List<Guid> tags)` in the JSON base was not read. If the tag-filter logic is wrong there, every tag-filtered list view returns wrong results across all entities in the JSON (dev) data source.

**What to verify:**
- `GetList(List<Guid> tags)` filters by tag correctly
- `GetAllTags()` returns distinct IDs, not duplicates
- Thread safety of the in-memory `Repo` list (multiple concurrent SignalR circuits in Blazor Server will share the singleton JSON handler)
