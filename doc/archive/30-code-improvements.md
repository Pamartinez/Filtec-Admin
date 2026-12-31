# Code Improvements — Backlog

Identified during the third audit pass (2026-05-22). Split into **bugs** (wrong behavior today) and **design improvements** (correctness/consistency).

> **Re-audited against the code on 2026-07-30, and again on 2026-08-03: every numbered item is closed and
> nothing remains.** Five items were already fixed but still written as open, which is worse than
> an empty backlog: each costs a real investigation before you discover there is nothing to do. Anything
> closed here states *how* it was verified — if that evidence is missing, the entry has not been checked.
>
> Several items concerned `Filtec.Data.Json`, **deleted on 2026-07-30**. Those are marked closed-by-removal
> rather than fixed, and the tests that pinned them (`JsonHandlerTests`) went with it. The distinction
> matters: a defect that was deleted rather than fixed can return with the pattern, not just with the file.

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

### 1. `CanByDeleted` logic inverted — `MaterialsHandler.cs` (JSON) — ✅ CLOSED by removal 2026-07-30

The file is gone with `Filtec.Data.Json`. The equivalent SQL guard is
`MaterialsHandler.SqlCanBeDeleted` → `Formulas_Materials`, verified by `qa/specs/materiales.spec.mjs` in
both directions.

**The lesson outlived the file.** An intermediate revision of the save-guard refactor inverted this a
second time, in the opposite direction, by giving `CanAddUpdateAsync` and `CanBeDeletedAsync` opposite
conventions behind identical `Can…` names. That is why "`true` = permitted, everywhere, never negate" is
now a written rule in `.github/CODE_STANDARDS.md` rather than a convention.

---

### 2. `Handler.Update()` crashes when item not found — `Handler.cs` (JSON) — ✅ CLOSED by removal

Was fixed with an `if (index < 0) return false;` guard and a test, then removed entirely with the backend.
SQL never had the defect: an `UPDATE` that matches nothing affects 0 rows and reports `false`.

---

### 3. `LogicalIdNumber` reassigned on every Update — ✅ MOOT (never assigned by any handler)

The assignment was gone before the JSON project was deleted, and no SQL handler ever wrote it. The property
survives on `Material`, `Packing`, `Product` and `Supplier`, is carried through the modals
(`_editing?.LogicalIdNumber ?? 0`) and is read by `ExportService` as a spreadsheet column — a display and
export concern, not handler state.

---

### 4. Null dereference in `Get()` — ✅ FIXED

**Files:** `src/Filtec.Services/ProductosService.cs:16`, `src/Filtec.Services/FormulasService.cs`

`ProductosService` uses `item?.SetCalculatePrices()`; `FormulasService.GetAsync` returns early on
`if (item is null)`. Both are covered by a "not found returns null" fact in their test classes.

---

### 5. `SearchTagsHandler.SqlAdd` missing timestamp columns — ✅ FIXED 2026-07-30

**File:** `src/Filtec.Data.Sql/SearchTagsHandler.cs`

```sql
INSERT INTO SearchTags (Id,Name,CreateDateTime,UpdateDateTime) VALUES (@Id,@Name,@CreateDateTime,@UpdateDateTime)
```

The original entry said "timestamps are never saved", which was not quite the failure. Both columns carry
`DEFAULT GETUTCDATE()`, so the INSERT succeeded and the row got a value — just the **server** clock,
while `Handler.AddAsync` had already stamped the object with the **app** clock. So the stored row and the
instance handed back to the UI disagreed, this was the only handler that did that, its own `SqlUpdate`
already persisted `UpdateDateTime`, and the JSON backend kept the app value — a backend divergence that a
`DataSource` flip would surface.

Also dropped `Id = @Id` from that `SqlUpdate`'s SET list: assigning a primary key to itself is a no-op that
reads like an intent to allow re-keying.

---

### 6. `SearchTagsHandler.SqlDelete` — missing link tables — ✅ FIXED

**File:** `src/Filtec.Data.Sql/SearchTagsHandler.cs`

The table name was corrected earlier, but two link tables were still missing: `Packings_SearchTags` and
`Presentaciones_SearchTags`, both added with the newer modules. Deleting a tag carried by an empaque or
a presentación raised an FK violation that `ExecuteTransactionAsync` swallowed into a bare
"Error al eliminar el registro."

All six link tables are now listed. Guarded by `qa/specs/searchtags.spec.mjs`. The JSON handler used to
need a hand-written equivalent, because that store had no FKs and instead kept dangling ids in
`SearchTagsIds`; that went with the backend.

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

### 8. `IBaseService.Get()` should return `T?` — ✅ FIXED

**File:** `src/Filtec.Services.Interface/BaseServices/IBaseService.cs`

`Task<T?> GetAsync(Guid id)`. The sync `Get` this entry described no longer exists — the whole sync surface
went with item 12.

---

### 9. `SuppliersHandler.Add()` timestamp logic inverted — JSON handler — ✅ CLOSED by removal

Was fixed (stamp every contact on Add; backfill one added mid-edit on Update) with two tests, then removed
with the backend. The SQL handler stamps contacts in `AddRowsAsync` using
`c.IsUpdate ? c.CreateDateTime : date`, which was always correct.

---

### 10. CS9107 warning — `handler` captured twice in service constructors — ✅ FIXED

**Files:** `src/Filtec.Services/SuppliersServices.cs`, `src/Filtec.Services/SearchTagsServices.cs`

Both use the base `Handler` property. `dotnet build Formula.Calculator.slnx --no-incremental` reports
**0 warnings**, which is the check — CS9107 is not suppressed anywhere.

---

### 11. `dbo.` prefix in `ProductsHandler.SqlGetProductsSuppliers` — ✅ FIXED

**File:** `src/Filtec.Data.Sql/ProductsHandler.cs:93`

`git grep "dbo\." -- src` returns nothing; the rule is recorded in `.github/CODE_STANDARDS.md` under SQL
Rules, with `msdb.dbo.sp_*` in the job scripts as the one exception.

**Also fixed:** the const inside `ProductsHandler` was named `SqlGetMaterialsSuppliers` while selecting
from `Products`, colliding by name with the real one in `MaterialsHandler`. It is `SqlGetProductsSuppliers`
now (`ProductsHandler.cs:93`).

**Re-verified 2026-08-03 — the rename is done, and the Summary below used to deny it.** The one
surviving `SqlGetMaterialsSuppliers` is in `MaterialsHandler.cs:98`, which genuinely does select
materials with their suppliers, so that name is correct and must not be "fixed". Check with
`git grep -n SqlGetMaterialsSuppliers -- src`: one hit, in `MaterialsHandler`. This entry is fully
closed; nothing is owed.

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

### 14. Authentication — what's actually left

**Priority: High before production.** `26-authentication.md` was deleted because it described a design that was never built (ASP.NET Core Identity, 4 seeded roles, credentials in AWS SSM Parameter Store). What exists instead is custom cookie auth: `AccountEndpoints`, `LoginModal`, `UserAccount`, and `AccessPolicy` — now enforced in the service layer. See `doc/39-app-behavior-map.md` §16 for the full doc-vs-code diff.

The genuinely open items, preserved here so they aren't lost with that doc:

- ~~**Passwords are stored in plaintext.**~~ — **DECIDED, not open.** Plaintext is accepted for this
  product; do not raise hashing as a defect again. `UserAccounts.Password` stays `NVARCHAR(50)`.
- **No CSRF protection on login.** Worth reading alongside the two antiforgery mechanisms already in play — `[ValidateAntiForgeryToken]` on controllers vs Minimal API auto-validation on `[FromForm]` binding.
- **`AllowedHosts` is `"*"`** in `appsettings.json` — a deployment decision, not a code one.
- ~~**No `UNIQUE` on `UserAccounts.UserName`**~~ — **not owed, but the reason changed on 2026-08-03.**
  This was first closed by pointing at `UX_UserAccounts_UserName` in `SQL/SqlQuery.sql`. That index no
  longer exists: all of SECTION 2c was dropped in favour of *constraints in C#, performance in SQL*
  (`doc/40-sql-server-docker.md`). What closes it now is the service check in `EmpleadosService` plus
  login failing closed — `QuerySingleOrDefaultAsync` (`src/Filtec.Data.Sql/UserAccountsHandler.cs`)
  throws when two rows match rather than signing in as one of them. Deliberately **not** a schema
  constraint; do not re-add one.

---

## Summary

Every numbered item is closed. **Read the entry, not just the row** — several closed because the code moved
out from under them rather than by the fix as written, and #5 and #11 closed with a *different diagnosis*
than the one originally recorded.

| # | File | Type | Status |
|---|------|------|--------|
| 0 | `TagSelector.razor` | Bug — stale tags across records | ✅ Fixed 2026-07-27 |
| 1 | `MaterialsHandler.cs` (JSON) | Bug — inverted logic | ✅ Closed by removal 2026-07-30 |
| 2 | `Handler.cs` (JSON) | Bug — crash on Update | ✅ Closed by removal (fixed first) |
| 3 | `MaterialsHandler/ProductsHandler.cs` (JSON) | Bug — data corruption | ✅ Moot — no handler assigns `LogicalIdNumber` |
| 4 | `ProductosService/FormulasService.cs` | Bug — null crash | ✅ Fixed — `?.` and early return |
| 5 | `SearchTagsHandler.cs` (SQL) | Bug — **app vs server clock**, not data loss | ✅ Fixed 2026-07-30 |
| 6 | `SearchTagsHandler.cs` (SQL) | Bug — orphan rows | ✅ Fixed |
| 7 | `SuppliersHandler.cs` (SQL) | Bug — orphan rows | ✅ Fixed — the fix proposed here would have been worse |
| 8 | `IBaseService.cs` | Design — null contract | ✅ Fixed — `Task<T?> GetAsync` |
| 9 | `SuppliersHandler.cs` (JSON) | Bug — timestamps never set | ✅ Closed by removal (fixed first) |
| 10 | `SuppliersServices/SearchTagsServices.cs` | Design — CS9107 | ✅ Fixed — build is 0 warnings |
| 11 | `ProductsHandler.cs` (SQL) | Design — `dbo.` prefix | ✅ Prefix gone **and** const renamed |
| 12 | `IBaseService.cs` + 4 projects | Design — dead sync API surface | ✅ Done |
| 14 | auth | Status note, not a bug | Open by decision — see the entry |

**Still genuinely open: nothing.** The last entry standing here was #11's const rename, and re-checking
the code on 2026-08-03 showed it had already been done — the backlog had been advertising a fix that was
in the tree, which is the exact failure this file's header warns about. If you are looking for remaining
work, this document is not where it is; see `doc/archive/00-progress.md`.

The JSON `Repo` thread-safety item that stood here was closed on 2026-07-30 by deleting the backend (§E),
not by fixing it.

---

## Pending Analysis — Areas Not Yet Reviewed

These areas have not been audited. Each could surface additional bugs or migration risks.

### A. `FormulaHelper.cs` — Price Calculation Logic ✅ Audited

**Math is correct.** Calculation order: GrossPrice → Revenue → Tax → SalePrice → UnitPrice → Discounts.

**`ToRoundUp` always ceiling-rounds — intentional by design.** Every price is always rounded up (never down). This is a deliberate business decision so the company never loses money on rounding. Do not change this to `Math.Round`.

**Cleanup — ✅ all done.** The dead `priceValue` variable, the redundant `ganancia != 0` branch and the
pointless `discount.Discount.ToType<double>()` are all gone; `FormulaHelper.cs` is 0 warnings and the
`ganancia` branch that remains (`price * (1 + ganancia)` vs `price + ganancia`) is the real
percentage-vs-neto distinction, not redundancy.

**What to verify:**
- Revenue calculation: flat vs percentage (`IsProfitPercentage`) branch ✅
- Tax applied before or after revenue markup ✅ (after)
- Rounding: `ToRoundUp()` applied at the right step for each price field ✅
- `UnitPrice = SalePrice / Amount` — what happens when `Amount` is 0 or very small
- `DiscountItem.Price` computed correctly from base price × (1 − Discount/100)

**Risk if wrong:** every formula and product shows incorrect prices silently.

---

### B. SQL Handler Base Class (`Handler.cs` — SQL side) — ✅ AUDITED 2026-07-30

All three questions now have answers, and the class was rewritten in the save-guard refactor
(`doc/27-service-layer.md`):

- **`ExecuteTransactionAsync` rollback** — explicit `await transaction.RollbackAsync()` in the `catch`,
  then `return false`. Writes report failure rather than throwing, because the `bool` becomes a failed
  `ServiceResult` the UI already surfaces. `.github/CODE_STANDARDS.md` forbids calling
  `transaction.Rollback()` from inside the delegate — `throw` to trigger it.
- **Child-row loading** — `EnrichAsync` is the single hook, called from BOTH `GetListAsync()` and
  `GetListAsync(tags)`. It used to be done in per-handler `GetListAsync` overrides only, so a tag-filtered
  list returned empty child collections and saving such an item destroyed its real rows.
- **`ExecuteAsync` error handling** — logs and **rethrows**. It used to swallow and return `default`, which
  made a failed query indistinguishable from an empty table.

---

### C. Legacy form-parity audit — ✅ CLOSED

**Closed.** The Blazor implementation plus its Playwright suites are the source of truth for validation
rules; `doc/39-app-behavior-map.md` records what they actually do.

**The one finding worth keeping** — **`Price >= 1` vs `> 0`**: the old material form rejected prices
below 1 while the spec said `> 0`. The Blazor implementation uses `> 0`.

---

### D. Dependency Injection Registry — ✅ AUDITED 2026-07-30

- **Registrations complete in both branches** — 10 handlers per data source, same 10 interfaces
  (`Filtec.Data.Sql/Dependency/ServicesRegistry.cs:24-33`,
  `Filtec.Data.Json/Dependency/ServicesRegistry.cs:19-28`).
- **Lifetimes** — handlers `Singleton`, services `Scoped`. Scoped-depends-on-singleton is the allowed
  direction; the reverse would capture a scope.
- **Cycles** — the reason the save guards are one read per handler rather than a composition of other
  handlers. Three JSON handlers inject `ISuppliersHandler`, so a Suppliers guard built from them would be
  three fatal singleton cycles. Verified by starting the app on `DataSource: "Json"`, where Development
  enables `ValidateOnBuild` and therefore validates the whole container: reaches "Application started".

---

### E. JSON Handler Base Classes — ✅ CLOSED by deleting the backend (2026-07-30)

`Filtec.Data.Json` no longer exists, so all three questions are moot. Recorded because one of them was a
real defect that this closed rather than fixed:

- **`Repo` thread safety** — every JSON handler was a singleton holding a mutable `List<T>` shared across
  every SignalR circuit, with no lock around the read-modify-`Save()` sequence. Two concurrent writers
  could interleave and lose a record, or tear a `File.WriteAllText`. SQL was never affected: it holds no
  state between calls.
- `GetList(List<Guid> tags)` and `GetAllTags()` were both correct when audited.
