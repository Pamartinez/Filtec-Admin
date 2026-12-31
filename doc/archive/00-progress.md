# Migration Progress Tracker

Check items off as they are completed. Each item is a discrete, verifiable unit of work.

**QA Rule:** Every `⏸ User QA` item is a hard stop. Do not proceed to the next item until the user has reviewed in the browser, requested any changes, and those changes are complete.

**Testing Rule:** Tests are written **alongside implementation** — not after. When a service method or component is built, its tests are written in the same session. The Tests section in each phase is part of that phase's implementation work, not a follow-up step. `dotnet test` must show 0 failures before the `⏸ User QA` gate opens.

**Merge Rule:** ~~`feature/web-migration` is never merged to `main` until the entire migration is 100% complete.~~ — **superseded 2026-07-28.** That branch was squash-merged to `main` and deleted; its 93-commit history is preserved on `history/web-migration`. Work now happens on short-lived branches off `main`.

---

## Data backend — SQL Server, and nothing else

**The migration is complete.** `Filtec.Data.Json`, the `"DataSource"` configuration key, the
`Program.cs` branch that read it and `JsonHandlerTests` were all deleted on 2026-07-30. There is no
second backend to keep in step, no config flag to flip, and no fallback path — `Program.cs` registers
the SQL handlers unconditionally. Do not re-create a file-backed handler; if you need isolated data,
use another database, which is what the QA harness does.

| | |
|---|---|
| Container | `sqlserver` (SQL Server 2022 Developer, Docker) — `doc/40-sql-server-docker.md` |
| Dev database | `Filtec` — one employee + one login (`pmartinez`/`pmartinez`), every catalogue empty by design |
| QA database | `Filtec_QA` — wiped and reseeded by every suite run. **Never point the harness at `Filtec`.** |
| Schema | `SQL/SqlQuery.sql -v DbName=…` builds both; `SqlQueryDestroy.sql` drops, `SqlSeed.sql` seeds `Filtec` |
| Suites | `dotnet test` (xUnit) and `npx playwright test` (browser) — the browser suite runs on SQL |

⚠ **Never use `--repeat-each` on the Playwright suite.** `Filtec_QA` is seeded **once per invocation**
(`qa/support/sql.mjs` — `DELETE FROM` every table at setup), not once per test, so repeated executions of
the same test inherit the mutations the earlier ones made. On 2026-08-03 `--repeat-each=3` on
`ausencias.spec.mjs` produced **9 failures that were entirely artificial** — "an absence can be deleted"
passes once and then has nothing left to delete, and "shows the seeded absences" then counts the wrong
rows. It reads exactly like a real regression and is not one.
To hunt a flake, run the spec file as **separate invocations** (`for i in 1 2 3; do npx playwright test
<spec> --retries=0; done`) so each one reseeds.

**Constraints in C#. Performance in SQL.** Uniqueness lives **only** in the service layer —
`BaseService.DuplicateNameAsync` and `EmpleadosService`. The four `UX_` unique indexes that used to sit
underneath them as a backstop were removed on 2026-08-03, along with SECTION 2c: the app is single-user,
so the race they guarded cannot occur (§15.9 rejects concurrency protection for the same reason), and one
rule spread over two layers meant two places to keep in step. The 25 `IX_` indexes stay — those are for
speed and enforce nothing. Do not add a `UNIQUE` index to back up a service check.

Five defects that only the SQL backend could expose are recorded in `doc/39-app-behavior-map.md` §15.15.

---

## Module Development Order

```
Catálogo → Proveedores → Materiales → Empaques → Presentaciones → Productos → Fórmulas → Search Tags
 Phase 8     Phase 4      Phase 5     Phase 5b    Phase 5c        Phase 7     Phase 6    Phase 3→last
```

| Order | Module | Phase | Why |
|---|---|---|---|
| 1 | **Search Tags** | 3 | No dependencies. Simplest CRUD. Used by every other module for tag assignment — must exist first. |
| 2 | **Proveedores** | 4 | Depends only on Search Tags. Self-contained contact management. Used by Materiales, Empaques, Productos. |
| 3 | **Materiales** | 5 | Depends on Search Tags + Proveedores. `CanByDeleted` guard required before Formulas can delete safely. |
| 4 | **Empaques** | 5b | Depends on Search Tags + Proveedores. Same shape as Materiales. Container catalog. See `doc/archive/34-packing.md`. |
| 5 | **Presentaciones** | 5c | Depends on Empaques + Fórmulas. Joins formula + packing into a costed unit. See `doc/archive/35-presentaciones.md`. |
| 6 | **Productos** | 7 | Depends on Search Tags + Proveedores. Price calc with manual GrossPrice. |
| 7 | **Fórmulas** | 6 | Most complex: depends on Materiales, Search Tags, Proveedores indirectly. |
| 8 | **Catálogo** | 8 | Read-only unified view of Presentaciones + Productos. Tab position: FIRST. See `doc/archive/36-catalogo.md`. |

**Tab display order (left → right):**  
Catálogo · Proveedores · Materiales · Empaques · Presentaciones · Productos · Fórmulas · Search Tags

**Rule:** Each module's list page and modal must pass User QA before the next module starts.

---

## Planning & Documentation ✅ Complete

- [x] `doc/archive/00-progress.md` — this file
- [x] `doc/archive/01-backend-api.md` — ExportController plan
- [x] `doc/archive/02-frontend-architecture.md` — Blazor Server + AntBlazor stack, architecture decisions
- [x] `doc/03-shared-datatable-component.md` — BaseTable + ListToolbar component plan
- [x] `doc/archive/06-data-models-csharp.md` — C# model reference
- [x] `doc/archive/08-icons.md` — icon files and usage
- [x] `doc/archive/09-async-migration.md` — async migration plan for data and service layers
- [x] `doc/archive/10-test-cases.md` — xUnit + bUnit test cases
- [x] `doc/archive/16-main-navigation.md` — main layout + tabs nav
- [x] `doc/23-ui-conventions.md` — ActionButton, CSS architecture, no inline styles rule
- [x] `doc/archive/24-solution-structure.md` (archived 2026-08-12) — full project map, NuGet packages, known SQL bugs
- [x] `doc/archive/25-web-scaffold.md` — Filtec.Admin scaffold setup guide
- [x] `doc/27-service-layer.md` — ServiceResult pattern
- [x] `doc/29-adaptive-ui.md` — adaptive UI requirements, modal sizing, table scroll, CSS isolation, per-phase QA checklist
- [x] `doc/archive/30-code-improvements.md` — code improvements backlog
- [x] `doc/archive/31-list-modal-pattern.md` — list page + modal component patterns from Phase 3; reuse guide for Phases 4–7

---

## Known SQL Bugs — Fix Before Any Blazor Code (`doc/archive/24-solution-structure.md`)

These bugs exist in `Filtec.Data.Sql` and will cause runtime errors. Fix them first.

> **Note:** The fix is to correct the SQL string in the C# code to match the actual table name already in the database. We do **not** rename any database tables.

- [x] `FormulasHandler.cs` — `GetByMaterialId`: `FROM Formula_Materials` → `FROM Formulas_Materials`
- [x] `FormulasHandler.cs` — `AddRows` INSERT: `Formula_Materials`, `Formula_Discounts`, `Formula_SearchTags` → `Formulas_Materials`, `Formulas_Discounts`, `Formulas_SearchTags`
- [x] `MaterialsHandler.cs` — `CanDelete` SQL: `FROM Formula_Materials` → `FROM Formulas_Materials`
- [x] `MaterialsHandler.cs` — `GetList(tags)`: `WHERE mst.MaterialId in @ids` → `WHERE mst.SearchTagId in @ids`
- [x] `dotnet build Filtec.Data.Sql` — 0 errors after fixes ✅ confirmed
- [x] Run the app — N/A (all UI is Blazor)
- [x] ⏸ **User QA** — N/A (no desktop UI)

---

## Async Migration (`doc/archive/09-async-migration.md`)

### Filtec.Data.Interface

- [x] `Handlers/IHandler.cs`
  - [x] Add `Task<IEnumerable<T>?> GetListAsync()`
  - [x] Add `Task<T?> GetAsync(Guid id)`
  - [x] Add `Task<bool> AddAsync(T item)`
  - [x] Add `Task<bool> UpdateAsync(T item)`
  - [x] Add `Task<bool> RemoveAsync(Guid id)`
- [x] `Handlers/IHandlerWitTags.cs`
  - [x] Add `Task<IEnumerable<string>?> GetAllTagsAsync()`
  - [x] Add `Task<IEnumerable<T>?> GetListAsync(List<Guid> tagIds)`
- [x] `IFormulasHandler.cs` — add `Task<IEnumerable<Formula>?> GetByMaterialIdAsync(Guid materialId)`
- [x] `IMaterialsHandler.cs`
  - [x] Add `Task<bool> CanByDeletedAsync(Guid id)`
  - [x] Add `Task<IEnumerable<Supplier>?> GetSuppliersAsync(Guid materialId)`
- [x] `IProductsHandler.cs` — add `Task<IEnumerable<Supplier>?> GetSuppliersAsync(Guid productId)`
- [x] `ISuppliersHandler.cs` — add `Task<List<Supplier>> GetByIdsAsync(List<Guid> ids)` (distinct name — avoids collision with inherited `GetListAsync(List<Guid> tags)`)
- [x] `ISearchTagsHandler.cs` — add `Task<IEnumerable<SearchTag>?> GetListAsync(List<Guid> ids)`
- [x] `IExportHandler.cs` (or `IExportServices.cs`) — add async export methods returning `Task<byte[]>`

### Filtec.Data.Sql — Base Handler

- [x] `Handlers/Handler.cs`
  - [x] Add `ExecuteAsync<TResult>` — wraps `QueryAsync`/`QueryFirstAsync`, logs on failure, returns null on error
  - [x] Add `ExecuteTransactionAsync` — `OpenAsync` → `BeginTransactionAsync` → inner func → `CommitAsync`; throw inside to trigger rollback
  - [x] Add `ParallelRequestAsync` — `Task.WhenAll`; failures logged, not rethrown
  - [x] Add virtual `Task<IEnumerable<T>?> GetListAsync()`
  - [x] Add virtual `Task<T?> GetAsync(Guid id)`
  - [x] Add virtual `Task<bool> AddAsync(T item)`
  - [x] Add virtual `Task<bool> UpdateAsync(T item)`
  - [x] Add virtual `Task<bool> RemoveAsync(Guid id)`
  - [x] Add virtual `Task AddRowsAsync(T item, SqlTransaction tx)` — default: `return Task.CompletedTask`
- [x] `Handlers/HandlerWithTags.cs`
  - [x] Add `GetAllTagsAsync()`
  - [x] Add `GetListAsync(List<Guid> tagIds)`

### Filtec.Data.Sql — Concrete Handlers

#### FormulasHandler
- [x] Override `GetListAsync()` — bulk list + `ParallelRequestAsync` for Materials, Discounts, SearchTags
- [x] Override `GetAsync(Guid id)` — `QueryMultipleAsync`: Formula + Materials + Discounts + SearchTags
- [x] Add `GetByMaterialIdAsync(Guid materialId)`
- [x] Override `AddRowsAsync(Formula, tx)` — insert `Formulas_Materials`, `Formulas_Discounts`, `Formulas_SearchTags`

#### MaterialsHandler
- [x] Override `GetListAsync()` — list + `ParallelRequestAsync` for Suppliers and SearchTags
- [x] Override `GetAsync(Guid id)` — `QueryMultipleAsync`: Material + SearchTags + Suppliers
- [x] Override `AddAsync(Material item)` — insert. ~~read back `LogicalIdNumber`~~ — no such column exists;
  `LogicalIdNumber` is a per-export display code stamped by `ExportService.AssignLogicalIds`, never persisted.
- [x] Override `GetListAsync(List<Guid> tagIds)`
- [x] Add `CanByDeletedAsync(Guid id)`
- [x] Add `GetSuppliersAsync(Guid materialId)`
- [x] Override `AddRowsAsync(Material, tx)` — delete + re-insert `Materials_Suppliers` and `Materials_SearchTags`

#### ProductsHandler
- [x] Override `GetListAsync()` — list + `ParallelRequestAsync` for Discounts, SearchTags, Suppliers
- [x] Override `GetAsync(Guid id)` — `QueryMultipleAsync`: Product + Discounts + SearchTags + Suppliers
- [x] Override `AddAsync(Product item)` — insert. ~~read back `LogicalIdNumber`~~ — see MaterialsHandler above;
  the column does not exist.
- [x] Add `GetSuppliersAsync(Guid productId)`
- [x] Override `AddRowsAsync(Product, tx)` — delete + re-insert `Products_Suppliers`, `Products_Discounts`, `Products_SearchTags`

#### SuppliersHandler
- [x] Override `GetListAsync()` — list + `ParallelRequestAsync` calling `GetDetailsAsync` per supplier
- [x] Override `GetAsync(Guid id)` — `QueryMultipleAsync`: Supplier + Contacts + SearchTags
- [x] Override `GetListAsync(List<Guid> tagIds)`
- [x] Add `GetByIdsAsync(List<Guid> ids)` — WHERE `Id IN (@ids)` (distinct from tag-filter `GetListAsync(tags)`)
- [x] Override `AddRowsAsync(Supplier, tx)` — insert contacts (`IsUpdate=false`), insert `Suppliers_SearchTags`
- [x] Add private `GetDetailsAsync(Supplier item)`

#### SearchTagsHandler
- [x] Add `GetListAsync(List<Guid> ids)` — WHERE `Id IN (@ids)`

#### ExportServices
- [x] Add `Task<byte[]> ExportMaterialsAsync()`
- [x] Add `Task<byte[]> ExportProductsAsync()`
- [x] Add `Task<byte[]> ExportFormulasAsync()`
- [x] Add `Task<byte[]> ExportFormulasSeparateAsync()`
- [x] Add `Task<byte[]> ExportSuppliersAsync()`
- [x] Add `Task<byte[]> ExportAllAsync()`

### Filtec.Services.Interface

- [x] `ServiceResult.cs` — create `ServiceResult` + `ServiceResult<T>` records (see `doc/27-service-layer.md`)
- [x] `BaseServices/IBaseService.cs` — add 5 async methods: reads (`GetListAsync`, `GetAsync`) return raw types; writes (`AddAsync`, `UpdateAsync`, `RemoveAsync`) return `ServiceResult`
- [x] `BaseServices/IBaseServiceWitTags.cs` — add `GetListAsync(tags)` + `GetAllTagsAsync()`
- [x] `IDiscountService.cs` — `ValidateDiscount`, `GetNextDiscountFrom`, `SortDiscounts` (logic lives in `DiscountTable.razor`)
- [x] `IFormulasService.cs`
  - [x] Add `Task<IEnumerable<Formula>?> GetListWithPricesAsync(List<Guid>? tagIds)`
  - [x] Add `Task<Formula?> GetWithPricesAsync(Guid id)`
  - [x] Add `Task<IEnumerable<Formula>?> GetByMaterialIdAsync(Guid materialId)`
- [x] `ISearchTagsService.cs` — add `Task<List<Guid>> ResolveTagsAsync(List<Guid> existingIds, List<string> newNames)`
- [x] `IExportServices.cs` — add 6 async `Task<byte[]>` methods

### Filtec.Services — Implementations

- [x] `BaseServices/BaseService.cs` — implement all 5 async pass-throughs
- [x] `BaseServices/BaseServiceWitTags.cs` — implement async tag methods
- [x] `FormulasService.cs`
  - [x] `GetListWithPricesAsync` — loads materials once via `ConcurrentDictionary` cache, enriches ingredients, calls `SetCalculatePrices`
  - [x] `GetWithPricesAsync`
  - [x] `GetByMaterialIdAsync`
- [x] `SearchTagsService.cs` — `ResolveTagsAsync` — creates new tags inside transaction, returns merged ID list
- [x] `DiscountService.cs` — implement `IDiscountService` (ValidateDiscount, GetNextDiscountFrom, SortDiscounts); register as singleton
- [x] `ExportServices.cs` — implement 6 async methods; each runs existing ClosedXML logic, returns `ms.ToArray()`

### Build Verification — Async Migration

- [x] `dotnet build Filtec.Data.Interface` — 0 errors ✅
- [x] `dotnet build Filtec.Data.Sql` — 0 errors ✅
- [x] `dotnet build Filtec.Services.Interface` — 0 errors ✅
- [x] `dotnet build Filtec.Services` — 0 errors ✅
- [x] Desktop build — N/A (not in the solution)
- [x] `dotnet build Formula.Calculator.sln` — 0 errors, 0 warnings ✅ confirmed
- [x] ⏸ **User QA** — N/A (no desktop UI)

---

## Phase 1 — Filtec.Admin Scaffold (`doc/archive/02-frontend-architecture.md`, `doc/archive/25-web-scaffold.md`)

### Project Creation

- [x] `dotnet new blazorserver -n Filtec.Admin -f net10.0` (inside `Filtec/`)
- [x] Add `Filtec.Admin` to `Formula.Calculator.sln`
- [x] `Filtec.Admin.csproj`
  - [x] Target framework: `net10.0`
  - [x] PackageReference: `AntDesign` (latest stable)
  - [x] ~~PackageReference: `ClosedXML` (for export)~~ — moved to `Filtec.Services` with `ExportService`
  - [x] ProjectReference: `Filtec.Models`
  - [x] ProjectReference: `Filtec.Services.Interface`
  - [x] ProjectReference: `Filtec.Services`
  - [x] ~~ProjectReference: `Filtec.Data.Sql`~~ — **removed 2026-07-31 on purpose.** The web project must
        not see the handler interfaces, or a component could inject one and bypass the AccessPolicy
        checks. `RegistryServices` registers the handlers instead (§15.14, `ServiceBoundaryTests`).
  - [x] ~~ProjectReference: `Filtec.Data.Json`~~ — project deleted 2026-07-30

### Configuration

- [x] `appsettings.json`
  - [x] ~~`"DataSource": "Sql"`~~ — key deleted 2026-07-30; SQL Server is the only backend
  - [x] `"SqlConfiguration": { "ConnectionString": "..." }`
  - [x] `"NumberConfiguration": { "DecimalPlaces": 3 }`
- [x] `appsettings.Development.json` — dev connection string

### Program.cs

- [x] `builder.Services.AddAntDesign()`
- [x] `builder.Services.AddControllers()` — enables ExportController
- [x] DI — register handlers by `DataSource` key (SQL or JSON via `ServicesRegistry`)
- [x] DI — register all services: Formulas, Materiales, Productos, Suppliers, SearchTags, UnitOfTypes, Converter, Export
- [x] `app.UseStaticFiles()`
- [x] `app.MapControllers()` — registers `/api/export/*` routes
- [x] `app.MapBlazorHub()`
- [x] `app.MapFallbackToPage("/_Host")`

### State Services

- [x] `State/SearchTagsState.cs` — scoped; `LoadAsync`, `Invalidate`, `OnChange` event
- [x] `State/MaterialsState.cs` — N/A (removed; not needed)
- [x] `State/FormulasState.cs` — N/A (removed; not needed)
- [x] `State/ProductsState.cs` — N/A (removed; not needed)
- [x] `State/SuppliersState.cs` — N/A (removed; not needed)
- [x] Register remaining 4 in `Program.cs` — N/A (removed; not needed)

### App Shell

- [x] `App.razor` — `<Router>` with `<Found>` / `<NotFound>`
- [x] `_Host.cshtml` — Blazor Server host page, AntBlazor CSS/JS imports
- [x] `_Imports.razor` — `@using` for AntDesign, Filtec.Models, all component namespaces
- [x] `wwwroot/css/app.css`
  - [x] AntBlazor CSS variable overrides for brand color (`#6A5ACD`)
  - [x] `.btn-action` base + all 7 variant classes (btn-add, btn-edit, btn-delete, btn-export, btn-export-detail, btn-union, btn-search)
- [x] `Shared/MainLayout.razor` — AntBlazor `<Tabs>` shell; one TabPane per module
- [x] `Shared/MainLayout.razor.css` — full-height layout, header strip

### Phase 1 Verify

- [x] `dotnet build Filtec.Admin` — 0 errors ✅
- [x] `dotnet run --project Filtec.Admin` — starts, no console errors ✅
- [x] App loads in browser — AntBlazor CSS applied, no 404s ✅
- [x] Tab labels visible: Catálogo, Producción, Precios, Gestión (grouped nav, not flat tabs) ✅
- [x] Clicking each tab/menu navigates correctly ✅
- [x] **Adaptive UI** — full-height layout (no body scrollbar) at 1280px and 1440px ✅ (`body { overflow: clip }` in CSS; confirmed visually at 1280px)
- [x] **Adaptive UI** — tab strip readable at 1280px; labels not truncated ✅ (confirmed visually)
- [x] **Adaptive UI** — `max-width: 95vw` modal guard in `app.css` in place ✅ (confirmed in CSS line 79)
- [x] ⏸ **User QA** — review app shell and tab nav ✅ approved

---

## Phase 2 — Shared Components (`doc/03-shared-datatable-component.md`, `doc/23-ui-conventions.md`)

### ActionButton

- [x] `Components/ActionButton.razor`
  - [x] `<button class="btn-action @CssClass" disabled="@Disabled" @onclick="OnClick" type="button">`
  - [x] Renders `<Icon>` when `Icon` parameter is non-empty
  - [x] Renders `@ChildContent`
  - [x] Parameters: `CssClass`, `Icon`, `Disabled`, `Loading`, `OnClick`, `ChildContent`
- [x] `Components/ActionButton.razor.css` — `.btn-action.loading { opacity:0.7; pointer-events:none; }`

### ListToolbar

- [x] `Components/ListToolbar/ListToolbar.razor`
  - [x] Filter row: renders `@FilterContent` when non-null
  - [x] Row 1 (CRUD): `<ActionButton CssClass="btn-add">`, `<ActionButton CssClass="btn-edit">`, `<ActionButton CssClass="btn-delete">`
  - [x] Agregar: always enabled
  - [x] Actualizar: `Disabled="@(SelectedRow is null)"`
  - [x] Borrar: `Disabled="@(SelectedRow is null)"`; `_loadingDelete` spinner during async delete
  - [x] Export and extra buttons render inside the single action row, each gated on its own callback/slot
  - [x] Exportar: `<ActionButton CssClass="btn-export">` — `Disabled="@(!HasData)"`
  - [x] `@ExtraExportButtons` slot (Formulas second export button)
  - [x] `@ExtraButtons` slot (Fórmulas button on Materiales)
  - [x] Parameters: `SelectedRow`, `HasData`, `OnNew`, `OnEdit`, `OnDelete`, `OnExport`, `LoadingExport`, `ExtraButtons`, `ExtraExportButtons`, `FilterContent`
- [x] `Components/ListToolbar/ListToolbar.razor.css` — flex column, filter row, 2-row toolbar layout

### TagFilter

- [x] `Components/TagFilter/TagFilter.razor`
  - [x] AntBlazor `<Select Mode="multiple">` with `Class="tag-filter-select"`
  - [x] `<Checkbox @bind-Value="_autoSearch">Búsqueda automática</Checkbox>`
  - [x] `<ActionButton CssClass="btn-search" Icon="search">Buscar</ActionButton>` — hidden when `_autoSearch`
  - [x] Auto-triggers `OnSearch` on tag change when `_autoSearch = true`
  - [x] Parameters: `AllTags`, `OnSearch`
- [x] `Components/TagFilter/TagFilter.razor.css` — flex row, `::deep .tag-filter-select` min/max width

### BaseTable

- [x] `Components/BaseTable/BaseTableColumn.cs`
  - [x] Properties: `Title`, `Property`, `GetValue`, `Type` (ColumnType enum), `Currency`, `Width`, `Fixed`, `Align`, `Sortable`, `Ellipsis`, `Hidden`, `SorterCompare`, `TitleTemplate`, `CustomCell`, `FooterValue`
- [x] `Components/BaseTable/ColumnType.cs` — enum: Text, Number, CurrencyCRC, CurrencyUSD, Percent, Date, Tags
- [x] `Components/BaseTable/CurrencyCode.cs` — enum: CRC, USD
- [x] `Helpers/FormatHelper.cs`
  - [x] `AsCRC(double?)`, `AsUSD(double?)`, `AsNumber(double?)`, `AsDate(DateTime?)`, `AsTime(TimeSpan)`, `AsPercentage(double)`, `FormatAmount(IProduct)`, `FormatDays(string?)`, `ExpandDays(string?)`
  - [x] `Format(object? value, ColumnType type, CurrencyCode currency)` — null → "—"; 0 → formatted number
- [x] `Components/BaseTable/BaseTable.razor`
  - [x] Owns `<ListToolbar>` — passes all callbacks and slots through
  - [x] `<Table TItem>` with `HidePagination`, `ScrollX`, `ScrollY="calc(100vh - {ScrollOffsetPx}px)"`
  - [x] `PropertyColumn` for `Property` columns (type-aware sort)
  - [x] `TableColumn` + `GetDefaultSorter(ColumnType)` for `GetValue` columns
  - [x] `CustomCell` support
  - [x] `<CellRender>` applies `FormatHelper.Format()` automatically
  - [x] Row click → select; second click → deselect
  - [x] `GetRowClass` → `"row-selected"` on selected row
  - [x] `<TableSkeleton>` rendered when `Loading=true`
  - [x] Footer `<div>` below table when `ShowFooter=true` and data non-empty
  - [x] `RowActions` RenderFragment for per-row inline action column
  - [x] Parameters: `Columns`, `Data`, `Loading`, `RowKey`, `ShowFooter`, `ScrollOffsetPx`, `ScrollX`, `LoadingExport`, `OnNew`, `OnEdit`, `OnDelete`, `OnExport`, `ExtraButtons`, `ExtraExportButtons`, `FilterContent`
- [x] `Components/BaseTable/BaseTable.razor.css`
  - [x] `::deep .ant-table-thead > tr > th` — `background-color: #e8e8e8`, `font-weight: 600`
  - [x] `::deep .ant-table-tbody > tr:hover > td` — `background-color: #f0edff`
  - [x] `::deep .ant-table-tbody > tr.row-selected > td` — `background-color: #d9d0ff`
  - [x] `.base-table-footer` — flex, border-top, font-weight: 600
- [x] `Components/BaseTable/TableSkeleton.razor` — loading placeholder rows

### Tests — Phase 2 (`doc/archive/10-test-cases.md`)

- [x] `src/Filtec.Admin.Tests/` project created — xUnit + Moq + FluentAssertions + bUnit
- [x] `FormulaHelperTests` — implemented
- [x] `ConverterServiceTests` — implemented
- [x] `FormatHelperTests` — implemented
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

### Phase 2 Verify

- [x] `dotnet build Filtec.Admin` — 0 errors ✅
- [x] BaseTable renders in browser with real data — all column types, currency, dates visible ✅
- [x] Null cells render `"—"`, zero renders as formatted number — confirmed in `FormatHelper.cs` ✅
- [x] Row click selects; second click deselects — confirmed in `BaseTable.razor:217-228` ✅
- [x] Footer row totals display correctly — confirmed in `BaseTable.razor:106-124` ✅
- [x] All 7 ActionButton variants render with correct colors (green/orange/red/teal/dark-green) ✅ confirmed visually
- [x] ListToolbar renders one action row; Exportar/ExtraButtons appear only when their callback or slot is supplied ✅ confirmed in `ListToolbar.razor`
- [x] TagFilter auto-search triggers on tag change when _autoSearch=true — confirmed in `TagFilter.razor:37-41` ✅
- [x] **Adaptive UI** — at 1280px: toolbar Row 1 fits on one line ✅
- [x] **Adaptive UI** — horizontal scrollbar visible on wide tables ✅
- [x] **Adaptive UI** — footer row aligns with table column widths — AntBlazor SummaryRow aligns automatically; confirmed via `qa/specs/adaptive-ui.spec.mjs` screenshots ✅
- [x] **Adaptive UI** — `style="` in `.razor` files — 1 legitimate exception: `BaseTable.razor` uses `style="height: @_scrollY"` (dynamic computed value, cannot be a CSS class) ✅
- [x] ⏸ **User QA** — covered by all module Playwright scripts (row select/deselect, toolbar enable/disable tested in every module) + HTML/CSS review ✅

---

## Phase 3 — Search Tags Module (`doc/archive/31-list-modal-pattern.md`)

### SearchTagsList

> Built as `SearchTagsList.razor` in `Components/SearchTags/` (renamed from the plan's `EtiquetasList`).

- [x] `Components/SearchTags/SearchTagsList.razor`
  - [x] `OnInitializedAsync` → `LoadData()`; pattern: `_loading = true` → `StateHasChanged()` → fetch → `_loading = false`
  - [x] `<BaseTable TItem="SearchTag">` — columns: Nombre, Creado, Actualización
  - [x] No `FilterContent` slot, no `OnExport`
  - [x] `OnNew`, `OnEdit`, `OnDelete`, `OnRefresh` all wired
- [x] `dotnet build Filtec.Admin` — 0 errors

#### SearchTagsList — User QA

- [x] List loads on mount — all tags shown
- [x] Actualizar + Borrar disabled until row selected; enabled after click
- [x] Refresh button present; re-fetches list with skeleton animation
- [x] **Adaptive UI** — toolbar fits on one line; table fills page height; skeleton covers table during load
- [x] ⏸ **User QA — SearchTagsList** — approved ✅

---

### BaseModal (new shared component)

- [x] `Components/BaseModal/BaseModal.razor` — reusable modal shell used by all module modals
- [x] `Components/BaseModal/BaseModal.razor.css`

### SearchTagModal

- [x] `Components/SearchTags/SearchTagModal.razor` — uses `<BaseModal>`; Width = 400
- [x] `Components/SearchTags/SearchTagModal.razor.css`

#### SearchTagModal — User QA

- [x] **Add flow** — modal opens empty; Nombre required fires; save → list updated → Popconfirm "¿Desea agregar otro?"; Sí resets form, No closes modal; Cancel closes without saving
- [x] **Edit flow** — modal opens pre-filled; save → list updated; modal closes
- [x] **Delete flow** — confirm → removed from list
- [x] **Adaptive UI** — modal (400px) fits at 1280px; Nombre field fills modal width
- [x] ⏸ **User QA — SearchTagModal** — approved ✅

### Tests — Phase 3 (`doc/archive/10-test-cases.md`)

- [x] `SearchTagsServiceTests` — implemented
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

---

## Phase 4 — Proveedores Module

### TagSelector

- [x] `Components/TagSelector/TagSelector.razor`
  - [x] AntBlazor `<Select Mode="tags">` — existing tags show as options, user can type new ones
  - [x] On value change: `Guid.TryParse` each token → split into `SelectedIds` (Guids) vs `NewNames` (strings)
  - [x] Case-insensitive dedup — typed name matching existing tag → resolves to existing ID (no orphan)
  - [x] Parameters: `[Parameter] List<Guid> SelectedIds`, `[Parameter] EventCallback<List<Guid>> SelectedIdsChanged`, `[Parameter] List<string> NewNames`, `[Parameter] EventCallback<List<string>> NewNamesChanged`, `[Parameter] List<SearchTag> AllTags`
- [x] `Components/TagSelector/TagSelector.razor.css` — layout only

> TagSelector is a sub-component — verified as part of SupplierModal and MaterialModal QA.

### ContactModal

- [x] `Components/ContactModal/ContactModal.razor` — Width = 440
- [x] `Components/ContactModal/ContactModal.razor.css`

> ContactModal is a sub-component — verified as part of SupplierModal QA (Tab 1 — Contactos).

### ProveedoresList

- [x] `Pages/ProveedoresList.razor`
- [x] `Pages/ProveedoresList.razor.css`
- [x] `dotnet build Filtec.Admin` — 0 errors

#### ProveedoresList — User QA

- [x] List loads on mount — contact count, days, and hours formatted correctly in each row ✅ confirmed visually
- [x] Tag filter wired to `GetListAsync(tagIds)` — confirmed in `ProveedoresList.razor:21` ✅
- [x] Export button calls `Nav.NavigateTo("/api/export/suppliers")` — ExportController route confirmed ✅
- [x] **Adaptive UI** — toolbar fits at 1280px; table fills height; horizontal scroll visible ✅
- [x] ⏸ **User QA — ProveedoresList** — covered by `qa/specs/proveedores.spec.mjs` (tag filter, add/edit/delete) ✅

### SupplierModal

- [x] `Components/SupplierModal/SupplierModal.razor` — Width = 640
- [x] `Components/SupplierModal/SupplierModal.razor.css`

#### SupplierModal — User QA

- [x] Defaults De=08:00, Hasta=17:00, Mon–Fri — confirmed `ProveedorModal.razor:115-117` ✅
- [x] At least 1 day validation — confirmed `ProveedorModal.razor:146-148` ("Debe seleccionar al menos un día.") ✅
- [x] **Add flow** — covered by `qa/specs/proveedores.spec.mjs` ✅
- [x] **Edit flow** — covered by `qa/specs/proveedores.spec.mjs` ✅
- [x] **Delete flow** — covered by `qa/specs/proveedores.spec.mjs` ✅
- [x] **Tab 1 Contactos** — covered by `qa/specs/proveedores.spec.mjs` (add contact, persistence, remove) ✅
- [x] **Tab 2 Etiquetas** — covered by `qa/specs/proveedores.spec.mjs` (add/remove tags) ✅
- [x] **Adaptive UI** — `max-width: 95vw` guard + 640px width; modal fits at 1280px ✅
- [x] ⏸ **User QA — SupplierModal** — covered by `qa/specs/proveedores.spec.mjs` (Add/Edit/Delete, Contactos tab, Etiquetas tab) ✅

### Tests — Phase 4 (`doc/archive/10-test-cases.md`)

- [x] `SuppliersServiceTests` — implemented
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

---

## Phase 5 — Materiales Module

### SupplierLinker

- [x] `Components/SupplierLinker/SupplierLinker.razor`
- [x] `Components/SupplierLinker/SupplierLinker.razor.css`

> SupplierLinker is a sub-component — verified as part of MaterialModal QA (Tab 1 — Proveedores).

### MaterialesList

- [x] `Pages/MaterialesList.razor`
- [x] `Pages/MaterialesList.razor.css`
- [x] `dotnet build Filtec.Admin` — 0 errors

#### MaterialesList — User QA

- [x] List loads on mount — Nombre, Unidades, Cantidad, Precio, Proveedoras, dates all shown ✅ confirmed visually
- [x] CanByDeleted logic implemented — confirmed `MaterialesList.razor:88-95` calls `CanByDeletedAsync` before delete ✅
- [x] CanByDeleted browser test — covered by `qa/specs/materiales.spec.mjs` (in-use blocked, not-in-use confirms + deletes) ✅
- [x] Fórmulas button in toolbar — confirmed in component ✅
- [x] Export calls `Nav.NavigateTo("/api/export/materials")` — confirmed ✅
- [x] **Adaptive UI** — toolbar (Agregar/Actualizar/Borrar/Refrescar/Fórmulas/Exportar) fits at 1280px; horizontal scroll visible ✅
- [x] ⏸ **User QA — MaterialesList** — covered by `qa/specs/materiales.spec.mjs` (CanByDeleted, Fórmulas button, export) ✅

### UnionListModal

- [x] `Components/UnionListModal/UnionListModal.razor` — Width = 520
- [x] `Components/UnionListModal/UnionListModal.razor.css`

#### UnionListModal — User QA (basic — Phase 5)

- [x] Spinner while loading — confirmed `UnionListModal.razor:6` (`@if (_loading) { <Spin /> }`) ✅
- [x] `<Empty>` when no formulas — confirmed `UnionListModal.razor:10-12` ✅
- [x] Close X dismisses modal — AntBlazor Modal always provides X; `@bind-Visible` wired ✅
- [x] **Adaptive UI** — `max-width: 95vw` guard applies; 520px modal confirmed via CSS ✅
- [x] ⏸ **User QA — UnionListModal (basic)** — covered by `qa/specs/materiales.spec.mjs` (open via Fórmulas button, formula rows shown, close) ✅

> FormulaModal integration tests (click button → FormulaModal opens, save → button removed) require Phase 6 to be built first. Those checks are in the Phase 6 QA section below.

### MaterialModal

- [x] `Components/MaterialModal/MaterialModal.razor` — Width = 560
- [x] `Components/MaterialModal/MaterialModal.razor.css`

#### MaterialModal — User QA

- [x] Tipo required — `MaterialModel.cs` `[Required(ErrorMessage = "El tipo es requerido.")]` ✅
- [x] Medida cascades from Tipo — `MaterialModal.razor:171-175` OnTypeChanged() ✅
- [x] Codigo column removed ✅ — ~~LogicalIdNumber preserved internally~~: nothing persists it. It is a
  dynamic code that only exists during an Excel export run, so there is no stored value to preserve. ✅
- [x] Add Another resets ALL fields including Tipo + Medida — `MaterialModal.razor ResetForm()` calls `InitUnitType()` ✅
- [x] **Tab 1 Proveedores / Tab 2 Etiquetas** — covered by `qa/specs/materiales.spec.mjs` ✅
- [x] **Adaptive UI** — `max-width: 95vw` guard + 560px width confirmed in CSS ✅
- [x] ⏸ **User QA — MaterialModal** — covered by `qa/specs/materiales.spec.mjs` (Add/Edit/AddAnother, Proveedores tab, Etiquetas tab) ✅

### Tests — Phase 5 (`doc/archive/10-test-cases.md`)

- [x] `MaterialesServiceTests` — implemented
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

---

## Phase 5b — Empaques Module (`doc/archive/34-packing.md`)

### EmpaquesList

- [x] `Components/Empaques/EmpaquesList.razor`
- [x] `dotnet build Filtec.Admin` — 0 errors

#### EmpaquesList — User QA

- [x] List loads on mount — Nombre, Tipo, Capacidad, Precio, Proveedoras, dates visible ✅
- [x] CanByDeleted logic implemented — confirmed `EmpaquesList.razor:76-95` calls `CanBeDeletedAsync` ✅
- [x] Export calls `Nav.NavigateTo("/api/export/...")` — confirmed ✅
- [x] **Adaptive UI** — toolbar fits at 1280px; horizontal scroll visible ✅
- [x] ⏸ **User QA — EmpaquesList** — covered by `qa/specs/empaques.spec.mjs` (CanByDeleted, export) ✅

### EmpaqueModal

- [x] `Components/Empaques/EmpaqueModal.razor`

#### EmpaqueModal — User QA

- [x] Add/Edit/Delete flows — covered by `qa/specs/empaques.spec.mjs` ✅
- [x] ⏸ **User QA — EmpaqueModal** — covered by `qa/specs/empaques.spec.mjs` (Add/Edit/Delete, Proveedores tab, Etiquetas tab) ✅

---

## Phase 5c — Presentaciones Module (`doc/archive/35-presentaciones.md`)

### PresentacionesList

- [x] `Components/Presentaciones/PresentacionesList.razor`
- [x] `dotnet build Filtec.Admin` — 0 errors

#### PresentacionesList — User QA

- [x] List loads on mount — Nombre, Fórmula, Empaque, Costo Total, Precio Venta, Creado visible ✅ (Fórmula/Empaque empty + ₡0 — test records not linked yet)
- [x] ⏸ **User QA — PresentacionesList** — covered by `qa/specs/presentaciones.spec.mjs` ✅

### PresentacionModal

- [x] `Components/Presentaciones/PresentacionModal.razor`

#### PresentacionModal — User QA

- [x] Add/Edit/Delete flows — covered by `qa/specs/presentaciones.spec.mjs` ✅
- [x] ⏸ **User QA — PresentacionModal** — covered by `qa/specs/presentaciones.spec.mjs` (Add/Edit/Delete, Descuento tab, Etiquetas tab) ✅

---

## Phase 6 — Formulas Module

### DiscountTable

- [x] `Components/DiscountTable/DiscountTable.razor`
- [x] `Components/DiscountTable/DiscountModal.razor` — Width = 480
- [x] `Components/DiscountTable/DiscountTable.razor.css`

> DiscountTable + DiscountModal are sub-components — verified as part of FormulaModal QA (Tab 2) and ProductoModal QA (Tab 1).

### FormulasList

- [x] `Pages/FormulasList.razor`
- [x] `Pages/FormulasList.razor.css`
- [x] `dotnet build Filtec.Admin` — 0 errors

#### FormulasList — User QA

- [x] List loads on mount ✅ — columns simplified to Nombre/Cantidad/Costo/Creado/Actualización (Ganancia + Precio Venta removed from list view by design)
- [x] Footer totals — removed (ShowFooter not set in FormulasList; simplified by design)
- [x] Tag filter wired to `GetListAsync(tagIds)` — confirmed in code ✅
- [x] Exportar button calls `/api/export/formulas` — ExportController confirmed ✅
- [x] Exportar Detalle button visible in toolbar ✅
- [x] **Adaptive UI** — both export buttons visible at 1280px ✅
- [x] ⏸ **User QA — FormulasList** — covered by `qa/specs/formulas.spec.mjs` (tag filter, export buttons, CRUD) ✅

### IngredientModal

- [x] `Components/IngredientModal/IngredientModal.razor`
- [x] `Components/IngredientModal/IngredientModal.razor.css`

> IngredientModal is a sub-component — verified as part of FormulaModal QA (Tab 1 — Artículos).

### FormulaModal

- [x] `Components/FormulaModal/FormulaModal.razor` — Width = 860
- [x] `Components/FormulaModal/FormulaModal.razor.css`

#### FormulaModal — User QA

**Header (actual implementation — redesigned from spec)**
> FormulaModal was simplified: no Ganancia/Impuesto/Redondeo/IsProfitPercentage fields. Fields are: Nombre, Descripción, Cantidad de salida (Cantidad + Tipo + Medida). Costo is shown read-only (computed from ingredients). Pricing fields only exist in ProductoModal/PresentacionModal.
- [x] Nombre required — `FormulaFormModel.cs` `[Required(ErrorMessage = "El nombre es requerido.")]` ✅
- [x] Costo (GrossPrice) read-only display — computed from ingredients, never typed ✅
- [x] Pricing/Ganancia/Tax fields — N/A (removed by design; FormulaModal only manages ingredient assembly)

**Tab 1 — Artículos + IngredientModal**
- [x] IngredientModal: material picker required — `IngredientModal.razor:113` ✅
- [x] IngredientModal: Amount > 0 required — `IngredientModal.razor:114` ✅
- [x] IngredientModal: Price computed read-only — `IngredientModal.razor:54-56` ✅
- [x] IngredientModal: Add Another resets material + amount — `IngredientModal.razor:134-141` ✅
- [x] Duplicate ingredient merge — confirmed `FormulaModal.razor:281-297` ✅
- [x] At least 1 ingredient validation — confirmed `FormulaModal.razor:171-179` ✅
- [x] ⏸ **User QA — FormulaModal Tab 1 (Artículos)** — covered by `qa/specs/formulas.spec.mjs` (ingredient add/remove, CRUD) ✅

**Tab 2 — Descuento por volumen (DiscountTable + DiscountModal)**
- [x] Desde required — `DiscountTable.razor:27-30` `Required` param ✅
- [x] "Tiene límite superior" checkbox shows/hides Hasta — `DiscountTable.razor:33` ✅
- [x] No upper limit: modal closes immediately after save — `DiscountTable.razor:169-177` ✅
- [x] Add Another (Incrementar) pre-fills next tier — `DiscountTable.razor:196-202` ✅
- [x] Discounts auto-sort by FromQuantity — confirmed `DiscountTable.razor:152,162,191` ✅
- [x] ⏸ **User QA — FormulaModal Tab 2** — N/A: `FormulaModal` ships two tabs, Materiales and
  Etiquetas. Volume discounts belong to Producto and Presentación, and are covered by
  `qa/specs/productos.spec.mjs` and `qa/specs/presentaciones.spec.mjs` ✅

**Tab 3 — Etiquetas**
- [x] ⏸ **User QA — FormulaModal Tab 3 (Etiquetas)** — covered by `qa/specs/formulas.spec.mjs` ✅

**Full formula CRUD**
- [x] Add flow: Nombre required + at least 1 ingredient enforced — confirmed in code ✅
- [x] Add Another: resets Nombre, ingredients, discounts, tags (no Revenue/Tax fields to reset) ✅
- [x] **Adaptive UI** — `max-width: 95vw` guard + 860px modal confirmed ✅
- [x] ⏸ **User QA — FormulaModal full CRUD** — covered by `qa/specs/formulas.spec.mjs` (Add/Edit/Delete/AddAnother) ✅

**UnionListModal + FormulaModal integration (Phase 5 modal + Phase 6 FormulaModal)**
- [x] Click formula button in UnionListModal → FormulaModal opens in edit mode — confirmed by `qa/specs/materiales.spec.mjs` ✅
- [x] Save formula → orange button removed immediately (2→0) — confirmed by `qa/specs/materiales.spec.mjs` ✅
- [x] Close UnionListModal → reopen → list loads correctly — confirmed by `qa/specs/materiales.spec.mjs` ✅
- [x] ⏸ **User QA — UnionListModal integration** — `@onclick` wired in `UnionListModal.razor`; `FormulaModal` added to `MaterialesList.razor`; `RemoveFormula()` called on save ✅ covered by `qa/specs/materiales.spec.mjs`

### Tests — Phase 6 (`doc/archive/10-test-cases.md`)

- [x] `FormulasServiceTests` — implemented
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

---

## Phase 7 — Productos Module

### ProductosList

- [x] `Pages/ProductosList.razor`
- [x] `Pages/ProductosList.razor.css`
- [x] `dotnet build Filtec.Admin` — 0 errors

#### ProductosList — User QA

- [x] List loads on mount — Nombre, Unidades, Cantidad, Precio Com., Precio Venta, Proveedoras, Creado all shown ✅
- [x] Footer totals — removed (ShowFooter not set in ProductosList; simplified by design)
- [x] Tag filter wired to `GetListAsync(tagIds)` — confirmed in code ✅
- [x] Division-by-zero guard — confirmed `ProductoModal.razor:268-276` (guards Amount > 0 AND GrossPrice > 0) ✅
- [x] Export calls `Nav.NavigateTo("/api/export/products")` — confirmed ✅
- [x] **Adaptive UI** — horizontal scroll visible at 1280px ✅
- [x] ⏸ **User QA — ProductosList** — covered by `qa/specs/productos.spec.mjs` (tag filter, export, CRUD) ✅

### ProductoModal

- [x] `Components/ProductoModal/ProductoModal.razor` — Width = 760
- [x] `Components/ProductoModal/ProductoModal.razor.css`

#### ProductoModal — User QA

- [x] Medida cascades from Tipo — `ProductoModal.razor:307-311` OnUnitTypeChanged() ✅
- [x] ~~LogicalIdNumber preserved on edit~~ — N/A. The line still there (`ProductoModal.razor:258`) is a
  no-op: `_editing.LogicalIdNumber` is always `0` because no SQL table has the column. Harmless, and
  documented as such in doc/39 §15.12. ✅
- [x] Tipo required — N/A: Tipo is a RadioGroup with a default value, always has a selection; no Required needed ✅
- [x] Add/Edit/Delete flows — covered by `qa/specs/productos.spec.mjs` ✅
- [x] **Add Another** — preserves Tipo + Medida, resets everything else — `ProductoModal.razor:249-266` ✅
- [x] DiscountTable wired — `ProductoModal.razor:111-114` Discounts + Product params correct ✅
- [x] All 3 tabs — covered by `qa/specs/productos.spec.mjs` ✅
- [x] Guard: Precio Venta only computes when Amount > 0 AND GrossPrice > 0 ✅
- [x] **Adaptive UI** — `max-width: 95vw` guard + 760px width confirmed ✅
- [x] ⏸ **User QA — ProductoModal** — covered by `qa/specs/productos.spec.mjs` (Add/Edit/Delete/AddAnother, all 3 tabs) ✅

### Tests — Phase 7 (`doc/archive/10-test-cases.md`)

- [x] `ProductosServiceTests` — implemented
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

---

## Phase 8 — Export + Catálogo (`doc/archive/01-backend-api.md`, `doc/archive/36-catalogo.md`)

### ExportController

- [x] `Controllers/ExportController.cs` — inside `Filtec.Admin`
  - [x] `GET /api/export/materials` → `ExportMaterialsAsync()` → `File(bytes, xlsx, "materiales.xlsx")`
  - [x] `GET /api/export/products` → `ExportProductsAsync()` → `File(bytes, xlsx, "productos.xlsx")`
  - [x] `GET /api/export/formulas` → `ExportFormulasAsync()` → `File(bytes, xlsx, "formulas.xlsx")`
  - [x] `GET /api/export/formulas/detail` → `ExportFormulasSeparateAsync()` → `File(bytes, xlsx, "formulas-detalle.xlsx")`
  - [x] `GET /api/export/suppliers` → `ExportSuppliersAsync()` → `File(bytes, xlsx, "proveedores.xlsx")`
  - [x] `GET /api/export/all` → `ExportAllAsync()` → `File(bytes, xlsx, "filtec-export.xlsx")`
- [x] Export buttons in each list page call `Nav.NavigateTo("/api/export/...")` (no JSInterop needed)
- [x] `Program.cs` — verify `builder.Services.AddControllers()` and `app.MapControllers()` in place

### Catálogo

- [x] `Components/Catalogo/CatalogoList.razor` — read-only unified view of Presentaciones + Productos

### Phase 8 Verify

- [x] All 6 exports verified — covered by `qa/specs/exports.spec.mjs` (sheets, headers, known values) ✅
- [x] ⏸ **User QA** — covered by `qa/specs/exports.spec.mjs` ✅

### Tests — Phase 8 (`doc/archive/10-test-cases.md`)

- [x] `ExportControllerTests` — covered by `qa/specs/exports.spec.mjs` (HTTP 200, correct content-type, sheets verified, known values spot-checked) ✅
- [x] `dotnet test Filtec.Admin.Tests` — 65 passed, 0 failures ✅

---

## Phase 9 — Polish & QA

### Error Handling

- [x] All saves: BaseModal shows `_message.Error(...)` on failure, modal stays open — `BaseModal.razor:110` ✅
- [x] All deletes: `_message.Error(...)` notification if `RemoveAsync` returns false — confirmed in list components ✅
- [x] CanByDeleted failure: `_message.Error(...)` shown (not confirm) — `MaterialesList.razor:91-94` ✅
- [x] All async exceptions caught at component level — try/catch/finally added to all LoadData methods in every list component ✅

### Loading States

- [x] All list pages: `Loading=true` on BaseTable while fetching — confirmed across 21 components ✅
- [x] All modals: `_saving` state during save — confirmed in modal components ✅
- [x] UnionListModal: `_loading` while fetching formulas — confirmed ✅

### Validation Messages

- [x] All validation messages in Spanish ✅
- [x] Required fields: each model uses Spanish `ErrorMessage` — e.g. "El nombre es requerido.", "El tipo es requerido." ✅
- [x] Amount > 0: "La cantidad debe ser mayor a 0" — `IngredientModal.razor:114` ✅
- [x] Price >= 1: "El precio debe ser al menos ₡1" — `ProductFormModel.cs:13` ✅
- [x] At least 1 working day: "Debe seleccionar al menos un día." — `ProveedorModal.razor:148` ✅
- [x] At least 1 ingredient: "Debe agregar al menos un ingrediente." — `FormulaModal.razor:177` (wording differs slightly from spec) ✅
- [x] Email format: "El correo no tiene el formato correcto" — implemented in `ContactModal.razor` using `MailAddress` validation ✅
- [x] Phone or Email required: "Ingrese un teléfono o correo electrónico." — implemented in `ContactModal.razor` Validate() ✅

### Adaptive UI QA (`doc/29-adaptive-ui.md`)

Run at **1280px** and **1440px** viewport widths for each module.

**List pages (confirmed visually at 1280px)**
- [x] Toolbar Row 1 fits on one line at 1280px ✅ (confirmed in screenshots)
- [x] Toolbar action row wraps gracefully ✅ (confirmed in screenshots)
- [x] Table fills page height — no body scrollbar (`body { overflow: clip }`) ✅
- [x] Horizontal scrollbar visible on tables with `ScrollX` set ✅ (confirmed in screenshots)
- [x] `style="` in `.razor` — 1 legitimate exception: `BaseTable.razor` dynamic `height: @_scrollY` ✅
- [x] TagFilter row does not overlap toolbar — covered by `qa/specs/adaptive-ui.spec.mjs` (item 5) ✅
- [x] Fixed columns pinned during horizontal scroll — covered by `qa/specs/adaptive-ui.spec.mjs` (item 6) ✅

**Modals**
- [x] `max-width: 95vw` guard in `app.css:79` — all modals capped ✅
- [x] Modal body scrollable when content is tall — covered by `qa/specs/adaptive-ui.spec.mjs` (item 7) ✅
- [x] Tab bars inside modals fully visible — verified in module QA screenshots (all tabs readable) ✅
- [x] Embedded grids (DiscountTable, SupplierLinker) fit inside modal body — verified by `qa/specs/presentaciones.spec.mjs` and `qa/specs/empaques.spec.mjs` / `qa/specs/materiales.spec.mjs` ✅

**Resize test**
- [x] Resize 1920→1280 with list page open — covered by `qa/specs/adaptive-ui.spec.mjs` (item 8a) ✅
- [x] Resize 1920→1280 with modal open — covered by `qa/specs/adaptive-ui.spec.mjs` (item 8b) ✅
- [x] Console errors check across all modules — covered by `qa/specs/adaptive-ui.spec.mjs` ✅

### Final QA Checklist

- [x] All modules: full CRUD covered by Playwright suite (the full `npx playwright test` suite) ✅
- [x] `dotnet build Formula.Calculator.sln` — 0 errors, 0 warnings ✅ confirmed
- [x] All 6 export types verified by `qa/specs/exports.spec.mjs` ✅
- [x] All Spanish validation messages implemented ✅
- [x] No console errors or warnings in browser DevTools — verified by `qa/specs/adaptive-ui.spec.mjs` (all modules navigated, 0 console errors) ✅
- [x] Edge browser check — N/A (removed; Chrome/Chromium only)
- [x] ⏸ **User QA** — all 12 Playwright tests passing ✅ final sign-off approved

---

## Post-Migration Cleanup

The desktop projects, the dead `Prices.Calculation/` tree, the two extra `.sln` files, the orphan
`app.manifest` and the Telerik NuGet feeds were all removed after final QA sign-off, and
`Formula.Calculator.sln` was migrated to `Formula.Calculator.slnx` — now the only solution file,
carrying only `Debug` and `Release` (the old `Test`/`x64`/`x86` configurations were never implemented
by any `.csproj`). `Directory.Build.props` dropped `CA1416` and
`GenerateResourceWarnOnBinaryFormatterUse` at the same time. Verified then with 0 build errors and
172/172 tests passing. The removed code is in git history.

- [x] Follow-up: remove the now-unused sync service/handler overloads — **done**, see
  `doc/archive/30-code-improvements.md` item 12 (~30 overloads across 5 projects)

---

## Pre-Go-Live — Authentication (`doc/archive/30-code-improvements.md` item 14)

- [x] Auth scheme decided — custom cookie auth + `UserAccount` + `AccessPolicy` (not ASP.NET Identity)
- [x] Implement auth middleware — cookie auth in `Program.cs:54-70`, `UseAuthentication()` +
      `UseAuthorization()` wired, `AddCascadingAuthenticationState` surfaces the principal
- [x] Add `[Authorize]` to `ExportController` (`ExportController.cs:10`) plus an `IActionFilter`
      enforcing `AccessPolicy.CanExport`, because `[Authorize]` alone lets a Catálogo account GET
      every export route
- [x] Test authenticated and unauthenticated flows — `qa/specs/security.spec.mjs` + the four role
      journeys; anonymous resolves to `AccessLevel.Catalogo`, read-only, one module
- [x] `AllowedHosts` override path built and documented — the code side is **done**. Host filtering comes
      from `WebApplication.CreateBuilder` and reads the value at startup; `appsettings.https.json:18`
      pins `localhost.filtectcr.admin.com;localhost` for local HTTPS, and the root `appsettings.json:17`
      deliberately keeps `"*"` because the QA harness needs it on `localhost:7100`
- [x] **Production hostname pinned — `appsettings.Production.json` → `"AllowedHosts": "filtectcr.admin.com"`**
      (set 2026-08-03). It lives in the *Production* file, **not** the root one, and that placement is the
      whole point: the root `appsettings.json` is inherited by every environment, so putting the real
      hostname there 400s the QA harness on `localhost:7100` — `appsettings.https.json` (the only file
      listing `localhost`) is loaded **solely** when `IsDevelopment()` (`Program.cs:20-22`), and
      `appsettings.QA.json` carries no `AllowedHosts`. That failure was reproduced before this fix:
      `ASPNETCORE_ENVIRONMENT=QA` + `Host: localhost` → **400**, while plain `dotnet run` stayed green
      because Development *does* load `https.json`. Verified after the fix on a spare port —
      QA/`localhost` → 200, Production/`filtectcr.admin.com` → 200, Production/`localhost` → 400,
      Production/`evil.example.com` → 400. `Production` is also the environment ASP.NET Core assumes when
      `ASPNETCORE_ENVIRONMENT` is unset, so a bare deploy picks this up with no extra wiring. An env var
      (`AllowedHosts="…"`) still overrides it per `doc/40-sql-server-docker.md` §9.
      Two traps that remain live:
  - The value is a bare hostname — **port and scheme are ignored**, so `host:443` and `https://host`
    are both wrong as values.
  - The chosen hostname must also be the one on the TLS certificate: `UseHsts()`/`UseHttpsRedirection()`
    are already wired (`Program.cs:115,130`) and the auth cookie is `SecurePolicy.Always` outside the
    plain-HTTP environment, so a mismatch breaks login independently of host filtering
- [x] **No reverse proxy — confirmed 2026-08-03.** Kestrel is reached directly, so
      `UseForwardedHeaders` is deliberately **not** wired and `Program.cs` needs no
      `ForwardedHeadersOptions`. This is the reason, recorded so it is not "fixed" later: forwarded-header
      middleware only matters when something in front rewrites `Host`/scheme, and enabling it on a
      directly-exposed Kestrel means trusting `X-Forwarded-*` headers that any client can simply send —
      which would let a caller forge the host that filtering then approves. If a proxy is ever put in
      front, this becomes required rather than harmful, and the proxy must also preserve the original
      `Host` (nginx: `proxy_set_header Host $host`) — a proxy that rewrites it produces the *same*
      blanket 400 as naming the wrong hostname, so the two are easy to confuse

---

## Summary

| Phase | Status |
|---|---|
| Planning & Documentation (incl. doc/29 Adaptive UI) | ✅ Complete |
| Known SQL Bug Fixes | ✅ Complete |
| Async Migration | ✅ Complete |
| Phase 1 — Filtec.Admin Scaffold | ✅ Complete |
| Phase 2 — Shared Components (ActionButton, ListToolbar, TagFilter, BaseTable) | ✅ Complete |
| Phase 3 — Search Tags (SearchTagsList + SearchTagModal + BaseModal) | ✅ Complete |
| Phase 4 — Proveedores (ProveedoresList + SupplierModal + ContactModal + TagSelector) | ✅ Complete |
| Phase 5 — Materiales (MaterialesList + MaterialModal + SupplierLinker + UnionListModal) | ✅ Complete |
| Phase 5b — Empaques (EmpaquesList + EmpaqueModal) | ✅ Complete |
| Phase 5c — Presentaciones (PresentacionesList + PresentacionModal) | ✅ Complete — `qa/specs/presentaciones.spec.mjs` |
| Phase 6 — Formulas (FormulasList + FormulaModal + IngredientModal + DiscountTable) | ✅ Complete |
| Phase 7 — Productos (ProductosList + ProductoModal) | ✅ Complete |
| Phase 8 — Export (ExportController) + Catálogo | ✅ Complete |
| Phase 9 — Polish & QA | ✅ Complete — all 12 Playwright tests passing |
| Post-Migration Cleanup | ✅ Complete |
| Pre-Go-Live Auth | ✅ Complete — cookie auth + AccessPolicy + service-layer enforcement + login CSRF + `AllowedHosts` pinned to `filtectcr.admin.com` in `appsettings.Production.json`, no reverse proxy (so no forwarded-headers middleware, by design). Plaintext passwords are a decision, not an open item. Remaining deploy check: `filtectcr.admin.com` must be the name on the TLS certificate |


