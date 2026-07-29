# App Behaviour Map

> **What this is.** Every other file in `doc/` is organised by *migration phase* and was written
> *before* the code existed. This one is the opposite: it was read out of the source after the fact
> and describes what the app **actually does** — every list, modal, tab, validation rule, module
> connection, and the defects that fell out of reading them.
>
> **Read from source at `feature/web-migration`, HEAD `731fcd2`.** Where the code contradicted an
> existing doc, the code won and the drift is recorded in §16. Every claim carries a `file:line`
> anchor so it can be re-checked rather than trusted.
>
> **Defect status.** §15 marks each finding `FIXED` or `OPEN`. `FIXED` means a test guards it now.
> Anything unmarked is still open.

---

## Contents

| § | Topic |
|---|---|
| 1 | Solution layout, project references, the DataSource switch |
| 2 | Navigation is not routing |
| 3 | Entities |
| 4 | The module connection map |
| 5 | The cost & price chain, end to end |
| 6 | Lists — shared mechanics |
| 7 | Sort & filter — three separate mechanisms |
| 8 | Per-module list inventory |
| 9 | Modals — shared pipeline |
| 10 | Per-modal inventory |
| 11 | Tabs |
| 12 | Validation |
| 13 | Capability matrix |
| 14 | Data layer |
| 15 | Defects & gaps — ranked, with status |
| 16 | Where `doc/` contradicts the code |

---

## 1. Solution layout

11 projects (`Formula.Calculator.slnx`), all `net10.0` (`Directory.Build.props:3`).

| Project | Purpose | References |
|---|---|---|
| `Filtec.Models` | POCO entities. Leaf — zero dependencies. The `.csproj` is literally `<Project Sdk="Microsoft.NET.Sdk" />` | none |
| `Filtec.Library` | Static helpers: rounding, currency/number format, JSON, cédula, ClosedXML `ExportBase` | none |
| `UnitOf` | Unit-conversion primitives (`Mass`, `Volume`, `Anything`) | none |
| `Converters` | Wraps `UnitOf` behind `IConverter` | `UnitOf` |
| `Filtec.Data.Interface` | Handler (repository) contracts | `Filtec.Models` |
| `Filtec.Data.Sql` | Dapper + SQL Server | `Filtec.Library`, `…Interface` |
| `Filtec.Data.Json` | JSON-file backed, in-memory lists | `Filtec.Library`, `…Interface` |
| `Filtec.Services.Interface` | Service contracts + `ServiceResult` | `Filtec.Models` |
| `Filtec.Services` | Business logic, `FormulaHelper`, `PlanillaCalculator` | `Converters`, `…Interface`, **`Filtec.Data.Sql`** |
| `Filtec.Admin` | Blazor Server + AntBlazor; all UI, `ExportService`, `CatalogoService`, `ExportController`, the `/Account` Minimal API endpoints | all of the above |
| `Filtec.Admin.Tests` | xUnit + Moq + FluentAssertions | `Filtec.Services`, `Converters` |

Three reference-graph problems:

- `Filtec.Services.csproj:5` references **`Filtec.Data.Sql`** directly. The service layer should only
  know `Filtec.Data.Interface`; this leaks the SQL backend into business logic and defeats the
  SQL/JSON abstraction at compile time.
- `Filtec.Admin.Tests` never references `Filtec.Library` or `Filtec.Models`, yet `CedulaHelperTests`,
  `RoundingHelperTests`, `AccessPolicyTests` and `EmployeeTests` test types in them. They compile
  only via transitive references.
- `Microsoft.EntityFrameworkCore.SqlServer` is referenced by `Filtec.Data.Sql` and **never used** —
  the data layer is pure Dapper.

### 1.1 The DataSource switch

`src/Filtec.Admin/Program.cs:24-28`:

```csharp
var dataSource = builder.Configuration["DataSource"];
if (dataSource == "Sql")  Filtec.Data.Sql.Dependency.ServicesRegistry.RegistryHandlers(…);
else                      Filtec.Data.Json.Dependency.ServicesRegistry.RegistryHandlers(…);
```

Exact string match. **Anything else — a typo, a missing key — silently falls through to JSON.** And
`appsettings.Development.json:2-3` sets `"Json"` with a hard-coded absolute path
`D:\My Repo\Formula.Calculator\DataBase`, so `dotnet run` locally **never touches SQL**.
`appsettings.json:2` is `"Sql"`; `appsettings.QA.json` is `"Json"`.

---

## 2. Navigation is not routing

The app has **three routes** and the main one is empty:

| File | Route | Note |
|---|---|---|
| `Components/Pages/Home.razor:1-6` | `/` and `/{Module?}` | **Empty component.** Body is only the `Module` parameter, which is never read |
| `Components/Pages/Error.razor` | `/Error` | default Blazor |
| `Components/Pages/NotFound.razor` | `/not-found` | wired via `Routes.razor` `NotFoundPage` |

All 10 modules render as sibling `<div class="module-pane">` in `Components/Layout/MainLayout.razor`.
Navigation is **fake**: `fakeNav.push` (`wwwroot/js/nav.js:2-4`) calls `history.pushState` only —
Blazor routing is never re-entered.

Consequences that matter for behaviour:

- **Panes mount lazily then stay alive** (`_loaded` HashSet, `Pane()` in `MainLayout.razor`). So list
  selection, active tag filter and AntDesign's internal sort state **survive module switching** for
  the session — but nothing is persisted to URL or storage.
- The valid module set is hard-coded in `MainLayout.razor`; an unknown segment falls back to
  `catalogo`.
- Menu highlighting is **raw DOM class manipulation** in `nav.js:11-42`, resolved via
  `[data-menu-key]` / `[data-submenu-key]`, returning early on the first match. Emitting
  `data-menu-key` on a submenu leaf silently breaks the highlight.
- `Routes.razor` has `FocusOnNavigate Selector="h1"` — nothing in the app renders an `h1`, so it is a
  no-op.
- **`ModalCoordinator` exists only because of this design.** AntDesign portals modals to `<body>`, so
  without intervention a modal survives the fake navigation and covers the next module.
  `MainLayout.CloseOverlays()` calls `_modals.CloseAll()` plus `_notification.Close(ErrorKey)`, from
  `HandleMenuClick` and `OnPopState`.

Menu structure — an AntDesign horizontal `Menu`, **not** `Tabs`:

| Group | Modules |
|---|---|
| *(top level)* | Catálogo |
| Precios | Productos · Presentaciones |
| Producción | Materiales · Empaques · Fórmulas |
| Gestión | Proveedores · Search Tags |
| Administración | Empleados · Ausencias |

Plus a global **Exportar todo** button (`#global-export`) → `Filtec.xlsx`.

---

## 3. Entities

`BaseItem` (`src/Filtec.Models/BaseItems/BaseItem.cs`): `Id`, `Name`, `CreateDateTime`, `UpdateDateTime`.
`Id` is marked `[DatabaseGenerated(Identity)]` but is actually assigned client-side (`Guid.NewGuid()`
in the handler). `BaseItemWithTags` adds `List<Guid> SearchTagsIds`.

| Entity | Base | Key fields |
|---|---|---|
| `SearchTag` | `BaseItem` | (nothing extra) |
| `Supplier` | `BaseItemWithTags` | `Description`, `StartWorkingHours`/`EndWorkingHours` `TimeSpan`, `DaysOfWeek` **CSV string of day names**, `List<SupplierContact>`; `ContactsCount` computed |
| `SupplierContact` | — | `SupplierId` (FK), `Name`, `Email`, `Phone`, `IsUpdate` (transient) |
| `Material` | `BaseItemWithTags` | `UnitOf`, `UnitSymbol`, `Amount`, `Price`, **`PriceByUnit => Price/Amount`** (no zero guard), `List<Guid> Suppliers` |
| `Packing` | `BaseItemWithTags` | `UnitOf`, `UnitSymbol`, `Capacidad`, `Price`, `Description?`, `List<Guid> Suppliers` |
| `Formula` | `BaseItemWithTags` | `Description?`, `Amount`, `UnitOf`, `UnitSymbol`, `Cost`, `List<MaterialItem> Materials` |
| `MaterialItem` | — | `MaterialId` (FK), `UnitSymbol`, `Amount`, `Round`; `Price`/`Name`/`UnitOf` all `[JsonIgnore]` — **computed at read time** |
| `DiscountItem` | — | `FromQuantity`, `ToQuantity?` (null = ∞), `Discount` (fraction); `Price` computed |
| `Product` | `BaseItemWithTags`, `IProduct` | `GrossPrice`, `Revenue`, `IsProfitPercentage`, `Tax`, `Round`, `Amount`, `UnitOf`, `UnitSymbol`, `List<DiscountItem>`, `List<Guid> Suppliers`; `SalePrice`/`UnitPrice` computed |
| `Presentacion` | `BaseItemWithTags` | **`FormulaId`**, **`PackingId`**, `Revenue`, `IsProfitPercentage`, `Tax`, `Round`, `List<DiscountItem>`; `CostoFormula`/`CostoEmpaque`/`CostoTotal`/`SalePrice`/`FormulaNombre`/`PackingDisplay` computed |
| `Employee` | `BaseItem` | `FirstName`, `LastName`, `SecondLastName?`, `Salary decimal`, `Cedula?`, `Celular?`, `HireDate?`, `ExitDate?`, `IsActive`, `ReducedCcss`; `Account` `[NotMapped]`; `ComposeName()` |
| `UserAccount` | `BaseItem` | `EmployeeId` (FK, **UNIQUE**), `UserName`, `Password` **plaintext**, `Access AccessLevel` |
| `Ausencia` | `BaseItem` | `EmployeeId` (FK), `Days decimal` (1 = full, 0.5 = half), `Date`; `EmployeeName` `[NotMapped]` |
| `AccessLevel` | enum | `Admin=1`, `Editor=2`, `Viewer=3`, `Catalogo=4` |
| `SearchTageRelationShip` | `BaseItem` | **DEAD.** Nothing references it; its interface and JSON handler are 100% commented out |

`IProduct` (`src/Filtec.Models/IProduct.cs`) is the price-math contract. **Only `Product` implements it.**
`Presentacion` deliberately does not — which is why the price math is duplicated (§5.3).

---

## 4. The module connection map

### 4.1 Two connections people assume exist, but don't

- **`Materiales → Productos` does not exist.** A `Producto` is a bought/resold item with a hand-typed
  `GrossPrice` and **no ingredients at all**. There is no `Products_Materials` table and no material
  list on the Producto modal. Materiales and Productos share only two things: `Proveedores` and
  `SearchTags`.
- **`Fórmulas → Empaques` is not a direct link either.** No FK, no join table. They meet **only inside
  `Presentacion`**, which stores both `FormulaId` and `PackingId` as real columns — the only two
  entity-to-entity FKs held as columns anywhere in the schema.

### 4.2 The actual graph

```
                            ┌────────────┐
                            │ SearchTags │
                            └─────┬──────┘
      ┌──────────┬───────────┬────┴────┬───────────┬──────────────┐
   Materials_  Suppliers_  Formulas_  Products_  Packings_   Presentaciones_
   SearchTags  SearchTags  SearchTags SearchTags SearchTags    SearchTags
                          (6 M:N join tables)

┌───────────┐
│ Suppliers │──1:N──> Suppliers_Contact
└─────┬─────┘
      ├──M:N──> Materials_Suppliers ──> Materials
      ├──M:N──> Products_Suppliers  ──> Products
      └──M:N──> Packings_Suppliers  ──> Packings

┌───────────┐        Formulas_Materials         ┌──────────┐
│ Materials │<────────────M:N──────────────────>│ Formulas │
└───────────┘   payload: UnitSymbol, Amount,    └────┬─────┘
                          Round                     │ N:1
                                                    │
┌──────────┐   N:1    ┌──────────────────┐          │
│ Packings │<─────────│  Presentaciones  │<─────────┘
└──────────┘          │  FormulaId  ─────┼──> Formulas(Id)
                      │  PackingId  ─────┼──> Packings(Id)
                      └────────┬─────────┘
                               ├── Presentaciones_Discounts
                               └── Presentaciones_SearchTags

┌──────────┐  1:N   ┌─────────────────────┐
│ Products │────────│ Products_Discounts  │
└──────────┘        └─────────────────────┘

┌───────────┐
│ Employees │──1:1(UNIQUE)──> UserAccounts.EmployeeId
└───────────┘──1:N───────────> Ausencias.EmployeeId

Producto ─────┐
              ├──> CatalogItem   (read-only union, string discriminator)
Presentacion ─┘
```

Every FK, from `SQL/SqlQuery.sql:41-292`:

| Table | Column(s) | → |
|---|---|---|
| `Materials_SearchTags` | `MaterialId` / `SearchTagId` | `Materials` / `SearchTags` |
| `Materials_Suppliers` | `MaterialId` / `SupplierId` | `Materials` / `Suppliers` |
| `Suppliers_Contact` | `SupplierId` | `Suppliers` |
| `Suppliers_SearchTags` | `SupplierId` / `SearchTagId` | `Suppliers` / `SearchTags` |
| `Formulas_Materials` | `FormulaId` / `MaterialId` | `Formulas` / `Materials` |
| `Formulas_SearchTags` | `FormulaId` / `SearchTagId` | `Formulas` / `SearchTags` |
| `Products_Suppliers` | `ProductId` / `SupplierId` | `Products` / `Suppliers` |
| `Products_Discounts` | `ProductId` | `Products` |
| `Products_SearchTags` | `ProductId` / `SearchTagId` | `Products` / `SearchTags` |
| `Packings_Suppliers` | `PackingId` / `SupplierId` | `Packings` / `Suppliers` |
| `Packings_SearchTags` | `PackingId` / `SearchTagId` | `Packings` / `SearchTags` |
| **`Presentaciones`** | **`FormulaId`** | **`Formulas(Id)`** |
| **`Presentaciones`** | **`PackingId`** | **`Packings(Id)`** |
| `Presentaciones_Discounts` | `PresentacionId` | `Presentaciones` |
| `Presentaciones_SearchTags` | `PresentacionId` / `SearchTagId` | `Presentaciones` / `SearchTags` |
| `UserAccounts` | `EmployeeId` | `Employees` — UNIQUE |
| `Ausencias` | `EmployeeId` | `Employees` |

Schema gaps: **no join table has a PK or unique constraint** (duplicate rows are possible; the
handlers rely on delete-then-reinsert). **No `ON DELETE CASCADE` anywhere** — every cascade is
hand-written SQL in the handlers, which is exactly where the orphan bugs live (§15.4).
`Formulas_Discounts` is referenced by `doc/00-progress.md` but does **not exist** — formulas
carry no discounts, removed by design per `doc/archive/32-formula-rework.md`. `Employees.SecondLastName` is
`NOT NULL` in SQL (`SqlQuery.sql:256`) but `string?` in the model — a null second surname fails the
INSERT.

### 4.3 Reverse dependencies — what blocks a delete

| Deleting a… | Is blocked when… | Enforced at | Message |
|---|---|---|---|
| Material | used by any Formula | `MaterialesService.cs:14-19` | `El material no se puede eliminar porque ha sido utilizado.` |
| Empaque | used by any Presentación | `PackingService.cs:18-23` | `El empaque no se puede eliminar porque está siendo utilizado en una presentación.` |
| Proveedor | used by any Material, Empaque **or** Producto | `SuppliersServices.cs:27-32` | `El proveedor está siendo utilizado y no puede eliminarse.` |
| Fórmula | used by any Presentación | `FormulasService.cs:33-38` | `La fórmula no se puede eliminar porque es parte de una presentación.` |
| Producto | never blocked | no override | — |
| Presentación | never blocked | no override | — |
| Search Tag | never blocked | — | (and the cascade is incomplete, §15.4) |
| Empleado | never blocked; account cascades | `EmpleadosService.cs:89-95` | `No se pudo eliminar el empleado.` |
| Ausencia | never blocked | — | — |

### 4.4 Which modal reads which other module

| Modal | Reads from | Service call | When |
|---|---|---|---|
| `MaterialModal` | unit types | `IUnitOfTypesService.GetUnitTypes()` | `OnInitialized` (sync dictionary) |
| `MaterialModal` | **Proveedores** (all) | `ISuppliersServices.GetListAsync()` | `SupplierLinker.OnInitializedAsync` |
| `MaterialModal` | Search Tags | `SearchTagsState.Tags` cache | on open |
| `EmpaqueModal` | identical to MaterialModal | | |
| `FormulaModal` | **Materiales** (all) | `IMaterialesService.GetListAsync()` | **on open**, `LoadForOpenAsync` |
| `FormulaModal` | material tag ids | `IMaterialesService.GetAllTagsAsync()` | same, parallel |
| `FormulaModal` | tag objects | `ISearchTagsServices.GetListAsync(ids)` | same |
| `IngredientModal` | Materiales + tags | **passed as parameters** from `FormulaModal` | — |
| `IngredientModal` | ingredient price | `IConverterService.GetPriceOfIngredient` | every Cantidad/Unidad/Material change |
| `ProductoModal` | **Proveedores** | via `SupplierLinker` | linker init |
| `PresentacionModal` | **Fórmulas** (all) | `IFormulasService.GetListAsync([])` | **on every open** (`LoadForOpenAsync`) |
| `PresentacionModal` | **Empaques** (all) | `IPackingServices.GetListAsync([])` | same, then indexed by `UnitOf` (§10.7) |
| `PresentacionModal` | cost conversion | `IConverterService.GetPriceOfIngredient` | on Fórmula/Empaque change |
| `UnionListModal` | **Fórmulas using a Material** | `IFormulasService.GetByMaterialIdAsync(id)` | **on open** |
| `CatalogoModal` | Producto **or** Presentación detail | `ICatalogoService.GetDetailAsync(item)` | **on open** |
| `AusenciasModal` | **Empleados** (all) | `IEmpleadosService.GetListAsync()` | **`OnInitializedAsync`** |
| `PlanillaModal` | Empleados + Ausencias | `IExportService.ExportPlanillaAsync(from,to)` | on **Generar** click |
| `TagSelector` (6 modals) | creates tags | `ISearchTagsServices.ResolveTagsAsync` | **inside the parent's `SaveAsync`** |

Loading disciplines, which are themselves a finding. `FormulaModal`, `UnionListModal`,
`CatalogoModal` and now `PresentacionModal` load **on every open**, so they are always fresh. Unit
types and `SearchTagsState` are **cached in memory**.

`PresentacionModal` used to load **once per mount**, and because `MainLayout` keeps every module pane
alive for the whole session behind a fake navigation, a Fórmula or Empaque created afterwards stayed
invisible in its dropdowns until a full page reload. It now reloads in `LoadForOpenAsync` from
`OpenAdd`/`OpenEdit`, the same shape `FormulaModal` already used for materials, and
`qa/specs/presentaciones.spec.mjs` guards both directions.

`AusenciasModal` had the same staleness and is fixed the same way: `LoadEmployeesAsync` now runs from
`OnOpenAdd`/`OnOpenEdit` as well as `OnInitializedAsync`, so an employee hired after the Ausencias pane
was first opened appears in the dropdown without a page reload.

### 4.5 Catálogo — the read-only union

`src/Filtec.Admin/Services/CatalogoService.cs` merges Productos + Presentaciones into `CatalogItem`.
`GetDetailAsync` **string-switches** on `item.Tipo == "Producto"` / `"Presentación"` (`:59-64`) — a
stringly-typed discriminator, accent included. Contains a pointless
`try { … } catch (Exception) { throw; }` at `:15-56`.

---

## 5. The cost & price chain, end to end

### 5.1 Material → ingredient price

`src/Filtec.Services/FormulasService.cs:53-69` (`EnrichIngredients`):

```
material          = lookup(ingredient.MaterialId)         // ConcurrentDictionary cache
ingredient.Name   = material.Name
ingredient.UnitOf = material.UnitOf
ingredient.Price  = converter.ConvertNow(material.UnitSymbol,
                                         ingredient.UnitSymbol,
                                         ingredient.Amount)
                    * material.PriceByUnit                // == Price / Amount
formula.Cost      = Σ ingredient.Price
```

`Cost` is **also a persisted column**, so the stored value and the recomputed value diverge whenever
a material's price changes. Reads always overwrite it — the column is a stale cache.

`GetList`/`GetListAsync(tags)` are declared **`new`, not `override`** (`:21`, `:40`). Calling through
`IBaseServiceWitTags<Formula>` silently bypasses enrichment and returns `Cost = 0`. Safe today only
because every caller injects `IFormulasService`.

### 5.2 Producto — `FormulaHelper.SetCalculatePrices`

`src/Filtec.Services/FormulaHelper.cs:8`, all arithmetic promoted to `decimal` first:

```
finalPrice = IsProfitPercentage ? GrossPrice * (1 + Revenue)   // % markup
                                : GrossPrice + Revenue         // flat markup
finalPrice = finalPrice * (1 + Tax)                            // tax AFTER margin

GrossPrice = ToRoundUp(GrossPrice, Round)
SalePrice  = ToRoundUp(finalPrice, Round)
UnitPrice  = Amount > 0 ? ToRoundUp(ToRoundUp(finalPrice, Round) / Amount, Round) : 0
```

Then discount tiers (`:41-60`): `d.Price = ToRoundUp(UnitPrice * (1 - d.Discount), Round)`.

**`ToRoundUp` always ceilings** — `Math.Ceiling(v * 10^p) / 10^p`
(`src/Filtec.Library/RoundingHelper.cs:5`). A deliberate business rule ("the company never loses money on
rounding", `doc/30-code-improvements.md:318`). Consequence: `UnitPrice` is **ceilinged twice**, so it
is systematically ≥ the exact unit price.

`FromQuantity`/`ToQuantity` are **not used in the math at all** — display metadata only. Nothing in
the codebase resolves "for order quantity N, which tier applies".

### 5.3 Presentación — a duplicate implementation that diverges

`src/Filtec.Services/PresentacionesService.cs:76-127` reimplements the same algorithm because
`Presentacion` doesn't implement `IProduct`:

```
formula, packing = lookup(FormulaId), lookup(PackingId)
if either missing → return   // leaves all costs at 0 and names blank, silently

// treat the formula as a VIRTUAL Material to reuse the unit converter:
virtualMaterial = { UnitOf=formula.UnitOf, UnitSymbol=formula.UnitSymbol,
                    Price=formula.Cost,   Amount=formula.Amount }
CostoFormula = converter.GetPriceOfIngredient(virtualMaterial,
                                              packing.UnitSymbol, packing.Capacidad)
CostoEmpaque = packing.Price
CostoTotal   = CostoFormula + CostoEmpaque
finalPrice   = IsProfitPercentage ? CostoTotal*(1+Revenue) : CostoTotal+Revenue
finalPrice   = finalPrice * (1 + Tax)
SalePrice    = ToRoundUp(finalPrice, Round)
Discounts.ForEach(d => CalculatePriceDiscount(Round, SalePrice))
```

**Two divergences from Producto** — behaviour, not just style:

1. There is **no `UnitPrice`** on a Presentación.
2. Discounts are computed off **`SalePrice`**, whereas Producto uses **`UnitPrice`**. So "20 % off"
   means a materially different number on the two entities.

### 5.4 Unit conventions at the UI edge

`Revenue` is stored as a **fraction**; `PercentageInput.razor:46,66` multiplies/divides by 100. `Tax`
is typed as a whole percent via `IntegerInput` and divided by 100 on save. **Inconsistent defaults:**
`PresentacionFormModel.Tax` used to default to `1` (i.e. a 1 % tax silently pre-filled) against
`ProductFormModel.Tax = 0`; both are now `0`. Still inconsistent:
`ProductFormModel.Revenue` is `double?`/null while `PresentacionFormModel.Revenue` is `double`/0 — so
the Porcentaje↔Neto radio resets to `null` on one and `0` on the other.

### 5.5 The converter

`src/Filtec.Services/ConverterService.cs:10-15` maps `UnitOf` → `IConverter`: `Mass`→`MassConverter`,
`Volume`→`VolumeConverter`, `Units`→`UnitConverter`.

- `UnitConverter.cs:5` is the **identity function** — `Units`-typed items ignore their symbol.
- `MassConverter`/`VolumeConverter` **`return 0` when either symbol is unrecognised** — a typo'd unit
  silently prices an ingredient at ₡0.
- **Cross-family conversion is impossible** (mass↔volume needs a density the model has no field for).
  The converter does not refuse: it returns a meaningless factor. `PresentacionModal` now prevents a
  user reaching that path (§10.7), but the service is still unguarded (§15.3).
- `UnitOfSymbol.Mass.Ounces` ("USOZ") and `Volume.Ounces` ("FLOZUS") are supported by the converters
  but **absent from the UI dictionaries** → unreachable from the app.

### 5.6 Payroll

`src/Filtec.Services/PlanillaCalculator.cs` — static, no interface, **not DI-registered**.
`StandardCcssRate = 0.1083m`, `ReducedCcssRate = 0.065m`. `BuildRows` clamps each employee's
hire/exit window to the pay period, prorates worked days, sums absences inside the window, and skips
inactive employees with no exit date.

---

## 6. Lists — shared mechanics

### 6.1 `BaseTable<TItem>`

`Components/BaseTable/BaseTable.razor`, no `.razor.cs`. Parameters:

| Parameter | Default | Behaviour |
|---|---|---|
| `Id` (required) | `""` | prefixes toolbar button ids: `{Id}-list-{action}` |
| `Columns` (required) | `[]` | |
| `Data` | `null` | bound straight to `Table.DataSource` — the **whole** in-memory list |
| `Loading` | `false` | swaps the table for a `Skeleton` |
| `RowKey` | `null` | |
| `ShowFooter` | `false` | renders `SummaryRow` from each column's `FooterValue` — **no list uses it** |
| `ScrollX` | `null` | else derived by summing column widths; falls back to `"100%"` if any visible column lacks a parseable px width |
| `AutoHeight` | `true` | JS-measured body height |
| `Selected` / `SelectedChanged` | | two-way `@bind-Selected`, **single row only** |
| `ExtraButtons` | | slot inside the CRUD row |
| `FilterContent` | | filter row above the buttons |
| `RowActions` | | right-fixed 80 px `ActionColumn` — **no list passes it** |
| `OnNew`/`OnView`/`OnEdit`/`OnRefresh` | | `EventCallback`s |
| `OnDelete` | | `Func<TItem,Task<bool>>` — `true` clears selection |
| `OnExport`, `LoadingExport` | | |
| `DeleteLabel` | | text inside the confirm dialog |

Public: `RecalculateAsync()`, `[JSInvokable] UpdateScrollHeight`.

**Row interaction** (`OnRow`): single click **toggles** selection (clicking the selected row deselects
it); double click invokes `OnEdit` if present, else `OnView`, else nothing — and explicitly re-sets
`_selectedRow` because the two preceding click events would otherwise have toggled it off. Selected
row gets `.row-selected`.

**AutoHeight** → `wwwroot/js/tableHeight.js`. Measures available height as the modal-body height, or
`window.innerHeight - rect.top - 32`; subtracts `.list-toolbar`, `.ant-table-thead`,
`.ant-table-summary`, and inside a modal `.modal-actions + 8`. Min 200 px on a page, 80 px in a modal.
A `ResizeObserver` drives recalculation **only outside modals** — inside one it's deliberately
suppressed to avoid a shrink feedback loop. `_scrollY` starts at the literal `"100%"` so AntDesign
takes its fixed-header branch on the first render; JS then replaces it with a px string.

**Access gating**: injects `CurrentAccessState`, forwards
`AccessPolicy.CanCreate/CanEdit/CanDelete/CanExport` into `ListToolbar`, and re-renders on
`Access.OnChange`. `AccessPolicy.cs:25-28` — Create/Edit/Delete = Admin|Editor; Export =
Admin|Editor|Viewer; `Catalogo` level can do none and sees only the catalogo module.

### 6.2 `BaseTableColumn<TItem>`

`Title`, `Property`, `GetValue`, `Type`, **`Sortable` (default `true`)**, `SorterCompare`, `Width`,
`Fixed`, `Align`, `Ellipsis`, `Hidden`, `CustomCell`, `FooterValue`, `Filters`, `OnFilter`,
`FilterMultiple`, `FilterDropdown`.

`ColumnType`: `Text, Number, Currency, Percent, Date, DateTime, Tags`. Formatting in
`Helpers/FormatHelper.cs:8-22` — **`null` → `"—"`**, `0` → a formatted number.

**Declared but used by nothing:** `Ellipsis`, `Hidden`, `FooterValue`, `ColumnType.Tags`,
`ShowFooter`, `RowActions`, and `Align` (except Discount "Precio").

### 6.3 `ListBase<T>` — used by only 2 of 10 lists

`Components/BaseList/ListBase.cs` provides `_items`, `_selected`, `_loading`, `Message`,
`LoadDataAsync()`, `HandleDelete()`, `OnItemAdded`/`OnItemUpdated`, and abstract
`LoadItemsAsync()`/`DeleteItemAsync()`.

**Only `EmpleadosList` and `AusenciasList` inherit it.** The other eight duplicate the same ~50 lines
inline. They used to do the initial load with fire-and-forget `.ContinueWith(...)` in `OnInitialized`,
reading `t.Result` with no fault handling; that is now `OnInitializedAsync` throughout.

### 6.4 `ListToolbar`

`Components/ListToolbar/ListToolbar.razor` — instantiated only by `BaseTable`. Each button renders
only if its callback has a delegate **and** the matching `Can*` flag is true:

| Button | Element id | Disabled when |
|---|---|---|
| Agregar | `{Id}-list-add` | never |
| Ver | `{Id}-list-view` | no selection — **not gated by any `Can*`** |
| Actualizar | `{Id}-list-edit` | no selection |
| Borrar | `{Id}-list-delete` | no selection |
| Refrescar | `{Id}-list-refresh` | never |
| *(ExtraButtons)* | caller-supplied | caller-supplied |
| Exportar | `{Id}-list-export` | `!HasData` |

Delete confirmation is a raw AntDesign `Modal` "Confirmar eliminación" with a custom footer
(`{Id}-list-delete-confirm` / `-cancel`), message `¿Eliminar "{DeleteLabel(item)}"?`. So **all
list-level deletes are confirmed** — but none of the in-modal nested-grid deletes are (§15.9).

The filter row renders only when `FilterContent is not null`.

---

## 7. Sort & filter — three separate mechanisms

| Mechanism | Implementation | Scope | Server round-trip? |
|---|---|---|---|
| **Sort** | AntDesign column sorters over the full in-memory list | **every column**, because `Sortable` defaults to `true` | no |
| **Column filter** | AntDesign `Filters` / `FilterDropdown` | **Ausencias only** | no |
| **Tag filter** | `TagFilter` → `service.GetListAsync(tagIds)` | 7 of 10 lists | **yes** |

### 7.1 Sort

Two different code paths, and they resolve the comparer differently:

- **`PropertyColumn`** (used when `Property` is set) — passes `SorterCompare` through **unchanged**, so
  a `null` means AntDesign uses its own type-aware sorter on the real property value. These sort
  correctly.
- **`Column`** (used when only `GetValue` is set) — falls back to `GetDefaultSorter(c.Type)`:

  ```
  Number | Currency | Percent  → numeric comparer (nulls first)
  Date   | DateTime            → DateTime.Compare  (nulls first)
  _                            → null      ← includes Text and Tags
  ```

**The consequence:** a `GetValue` column of `ColumnType.Text` gets **no comparer**, so AntDesign sorts
the *rendered string*. This used to make numeric and time columns sort lexicographically
(`"10.000 kg"` before `"2.000 kg"`); those are now bound via `Property` with a `CustomCell` for
display, so they sort numerically. The remaining `GetValue` text columns — Catálogo *Tipo*, Empleados
*Estado*/*Acceso*/*Usuario*/*Nivel*, Materiales/Productos/Empaques *Unidades*, Ausencias *Días* — hold
genuine text, where lexicographic order is correct.

No multi-column sort, no default/initial sort, no sort persistence.

### 7.2 Column filters

`FilterAttrs` splats `Filters` / `FilterMultiple` / `OnFilter` / `FilterDropdown` **only when at least
one is non-null**. This is deliberate — AntDesign's `Filters` setter marks a column filterable even
when set to `null`, which would put a stray empty funnel icon on every column of every list.

**Ausencias is the only list that uses them**, and it layers *two* mechanisms:

- **Empleado** column: one `TableFilter<object>` per employee name, `OnFilter = (f,v) => f.Equals(v)`,
  `FilterMultiple = true`. The list is **materialised with `.ToList()`** because AntDesign mutates
  `.Selected` on the filter instances and a deferred `Select` would lose selection.
- **Fecha** column: a custom `FilterDropdown` with two `DatePicker`s (Desde / Hasta) and a `Limpiar`
  button. **The range is applied in C#, not by AntDesign** — `Data="FilteredItems"`.
- Its `_columns` are built in `OnInitializedAsync` **after** loading employees, so the column list is
  empty on the very first render.

### 7.3 Tag filter — the only "search"

`BaseTable` has **no search box at all**. "Search" is exclusively tag-based via
`Components/TagFilter/TagFilter.razor`: a multi-`Select` over `SearchTag` with `EnableSearch`,
`AllowClear` and a case-insensitive `FilterExpression`; a `Buscar` button shown only when auto-search
is off; and a `Búsqueda automática` checkbox (default **false**). It emits the selected tag ids and
the list **re-queries the service**.

Used by: Catálogo, Materiales, Empaques, Fórmulas, Productos, Presentaciones, Proveedores.
**Not** used by: Search Tags, Empleados, Ausencias.

### 7.4 What sort/filter cannot do

- **No paging.** `HidePagination="true"` is hard-coded. No `PageSize`, `Total`, or `OnChange`
  anywhere. Every row is fetched and rendered.
- **No server-side sort or filter.** The only round-trip is the tag filter and Refrescar.
- **No free-text search** on any list.
- **No multi-row selection** — `Selected` is a single `TItem?`. No checkbox column.
- **No column visibility / reorder / resize UI.** `Hidden` is compile-time only; widths are hard-coded
  strings.
- **No sort/filter persistence.** Pane-keep-alive makes AntDesign's internal state *appear* to survive
  module switches, but nothing is in the URL or storage and Refrescar resets it.
- **No empty-state UI.** `BaseTable` renders no `<Empty>` — an empty list is a bare header. (Only
  `UnionListModal` has one.)
- **No import**, only export.

---

## 8. Per-module list inventory

### Catálogo — `Components/Catalogo/CatalogoList.razor`

`TItem="CatalogItem"`, `Id="Catalogo"`.

| Column | Bound | Type | Width | Fixed |
|---|---|---|---|---|
| Tipo | `GetValue = i.Tipo` | Text | 130px | left |
| Nombre | `Property = i.Nombre` | Text | 200px | left |
| Precio Com. | `Property = i.PrecioCom` | Currency | 130px | |
| Precio Venta | `Property = i.PrecioVenta` | Currency | 130px | |
| Descuentos | `Property = i.Descuentos` | Number | 110px | |

Actions: **Ver only** + Refrescar. No create/edit/delete/export. Tag filter: yes. `DeleteLabel` is set
but dead, since `OnDelete` is null. `LoadData` used to **swallow every exception with no user
feedback** — see
explicit comment in the source.

### Productos — `Components/Productos/ProductosList.razor`

`TItem="Product"`, `Id="Productos"`. Source: `GetListWithPricesAsync(tagIds)`.

Nombre (200px, left) · Unidades (`GetValue`, unit display) · Cantidad (`Property = Amount`,
`CustomCell` renders `"{Amount} {symbol}"`) · Precio Com. (`GrossPrice`, Currency) · Precio Venta
(`SalePrice`, Currency) · Proveedoras (`SupplierCount`, Number) · Creado · Actualización.

Actions: Agregar / Actualizar / Borrar / Refrescar / Exportar → `Productos.xlsx`. Tag filter: yes.

### Presentaciones — `Components/Presentaciones/PresentacionesList.razor`

`TItem="Presentacion"`, `Id="Presentaciones"`.

Nombre (200px, left) · **Fórmula** (`FormulaNombre`) · **Empaque** (`PackingDisplay`) · Costo Total
(Currency) · Precio Venta (Currency) · Creado · Actualización.

Actions: full CRUD + Exportar → `Presentaciones.xlsx`. Tag filter: yes. `OnItemAdded` triggers a
**full reload** to pick up enriched prices while `OnItemUpdated` patches in place — asymmetric.

### Materiales — `Components/Materiales/MaterialesList.razor`

`TItem="Material"`, `Id="Materiales"`.

Nombre (200px, left) · Unidades · Cantidad (`Property = Amount` + `CustomCell`) · Precio (Currency) ·
Proveedoras · Creado · Actualización.

Actions: full CRUD + Exportar → `Materiales.xlsx`. Tag filter: yes. **Extra button "Fórmulas"**
(`Materiales-list-formulas`), disabled with no selection → `UnionListModal.Open(material)`. Hosts
**three** modals: `MaterialModal`, `UnionListModal`, `FormulaModal` — so a formula can be edited from
inside the union list. Note `OnFormulaUpdatedFromUnion` **removes the formula from the union list**
after editing it, which looks unintentional.

### Empaques — `Components/Empaques/EmpaquesList.razor`

`TItem="Packing"`, `Id="Empaques"`.

Nombre (200px, left) · Tipo (unit display) · Capacidad (`Property = Capacidad` + `CustomCell`) ·
Precio (Currency) · Proveedoras · Creado · Actualización.

Actions: full CRUD + Exportar → `Empaques.xlsx`. Tag filter: yes.

### Fórmulas — `Components/Formulas/FormulasList.razor`

`TItem="Formula"`, `Id="Formulas"`.

Nombre (180px, left) · Cantidad (`Property = Amount` + `CustomCell`) · Costo (Currency) · Creado ·
Actualización.

Actions: Agregar / Actualizar / Borrar / Refrescar. **Two exports**: `OnExport` → `Formulas.xlsx`,
plus an `ExtraButtons` **"Exportar Detalle"** (`Formulas-list-export-detail`) →
`Formulas_Detalle.zip` (one xlsx per formula). **Extra button "Calcular Precio"**
(`Formulas-list-calc-price`), disabled with no selection → `PriceCalculatorModal`. Tag filter: yes.

⚠ "Exportar Detalle" lives in `ExtraButtons`, so it is **not** gated by `CanExport` and **not**
disabled when there's no data — unlike the primary Exportar.

### Proveedores — `Components/Proveedores/ProveedoresList.razor`

`TItem="Supplier"`, `Id="Proveedores"`.

| Column | Bound | Renders |
|---|---|---|
| Nombre | `Property = s.Name` | width `"200"` — **missing `px`** |
| Contactos | `Property = s.ContactsCount` | Number |
| Dias | `Property = s.DaysOfWeek.Split(…).Length` + `CustomCell` | `"3 dias"` |
| De | `Property = s.StartWorkingHours` + `CustomCell` | `"7:00 AM"` |
| Hasta | `Property = s.EndWorkingHours` + `CustomCell` | |
| Creado / Actualización | | DateTime, 170px |

Actions: full CRUD + Exportar → `Proveedores.xlsx`. Tag filter: yes.

Remaining defect: widths 1–5 **omit the `px` suffix** (`EffectiveScrollX` still parses them via
`int.TryParse` after stripping `px`, so the sum works, but the raw `"200"` is emitted as the column
width, making `Fixed="left"` sizing inconsistent with every other list).

### Search Tags — `Components/SearchTags/SearchTagsList.razor`

`TItem="SearchTag"`, `Id="Tags"` (note: `Tags`, not `Etiquetas`).

Nombre (200px, left) · Creado · Actualización.

Actions: Agregar / Actualizar / Borrar / Refrescar. **No export, no tag filter** (so the whole filter
row is omitted). Data comes from the `SearchTagsState` singleton, not a service.

⚠ **`LoadData` is effectively a no-op** — the actual reload is commented out at `:57`, so Refrescar
only re-selects the first tag and spins (§15.11). `OnInitialized` also subscribes an **anonymous
lambda** to `_state.OnChange` and never unsubscribes.

### Empleados — `Components/Empleados/EmpleadosList.razor`

`@inherits ListBase<Employee>`, `Id="Empleados"`. **12 columns** — the widest list.

Nombre (220px, left) · Cédula · Celular · Salario (Currency) · Estado
(`GetValue = IsActive ? "Activo" : "Inactivo"`) · Fecha de ingreso (`Date`) · Fecha de salida
(`Date`) · Acceso (`Account is not null ? "Sí" : "No"`) · Usuario (`Account?.UserName ?? "—"`) · Nivel
(`AccessLabel(Account.Access)`) · Creado · Actualización.

Actions: Agregar / Actualizar / Borrar / Refrescar. **No export button on the toolbar**, no tag
filter, and no filter on Estado / HireDate / ExitDate despite those columns existing. **Extra button
"Planilla"** (`Empleados-list-planilla`) → `PlanillaModal`, never disabled and independent of
selection.

### Ausencias — `Components/Ausencias/AusenciasList.razor`

`@inherits ListBase<Ausencia>`, `Id="Ausencias"`. **The only list with column filters** (§7.2).

Empleado (240px, left, **`Filters`**) · Días (`Days == 0.5m ? "Medio día" : "Día completo"`) · Fecha
(`Date`, **`FilterDropdown`**) · Creado · Actualización.

Actions: Agregar / Actualizar / Borrar / Refrescar. **No export at all** (`IExportService` has no
`ExportAusenciasAsync`), no tag filter. `DeleteLabel = a.EmployeeName ?? ""` — shows an empty name
when null.

### Tables that are not module lists

| Where | TItem | Columns | Notes |
|---|---|---|---|
| `DiscountTable.razor` | `DiscountItem` | Desde · Hasta (`"∞"` when null) · Descuento · Precio (right-aligned) — **all `Sortable=false`** | `AutoHeight="false"`. `RowKey = FromQuantity` → **collides on duplicate FromQuantity** |
| `FormulaModal.razor` | `MaterialItem` | Nombre · Medida · Cantidad · Precio — all `Sortable=false` | `AutoHeight="false"`, `@key` remount, `RowKey = MaterialId + UnitSymbol` |
| `ProveedorModal.razor` | `SupplierContact` | Nombre · Teléfono · Correo — **no widths at all**, so `EffectiveScrollX` = `"100%"` | `RowKey = SupplierId` → **all contacts of one supplier share a key** |
| `SupplierLinker.razor` | `Supplier` | Nombre only | **Raw AntDesign `<Table>`, bypasses `BaseTable` entirely.** Own toolbar, own selection logic, **no delete confirmation** |
| `CatalogoModal.razor` | — | Cantidad · Descuento · Precio | Hand-built `<div>` grid, read-only |
| `UnionListModal.razor` | — | — | Not a table: a flow of `ActionButton`s, one per formula, with `<Empty>`/`<Spin>` states |

---

## 9. Modals — shared pipeline

### 9.1 `BaseModal`

`Components/BaseModal/BaseModal.razor`. Every CRUD modal is one.

- Config: **`MaskClosable="false"`** (backdrop click never closes), `Centered`, `Width` (default 400),
  custom close icon.
- Hooks: `OnValidate: Func<List<string>>`, `OnSave: Func<Task<ServiceResult?>>`, `OnCancel`,
  `OnResetForm`.
- Save pipeline: `OnValidate()` → **if any errors, show `"Errores de validación"` and return without
  saving** → else close notification, set `_saving`, call `OnSave()` → `Success:false` →
  `_message.Error(result.Error ?? "No se pudo guardar.")` → success → `"Guardado exitosamente."` /
  `"Actualizado exitosamente."`
- Footer: `ReadOnly` → a single **Cerrar**. Otherwise **Salvar/Actualizar** (`{Id}-modal-save`) +
  **Cancelar** (`{Id}-modal-cancel`).
- **"Add another" flow**: after a successful *add* with `AutoReset=false`, the footer swaps to
  `¿Desea agregar otro?` + **Sí** (`{Id}-modal-si`) / **No** (`{Id}-modal-no`).
- On successful **update** the modal closes; on **add** it stays open.

### 9.2 `ModalBase<TEntity, TModel>`

`Components/BaseModal/ModalBase.cs`. `OpenAdd()` resets `_editing=default`, `_model=new()`, calls
`OnOpenAdd()`. `OpenEdit(entity)` sets `_editing`, `_model=new()`, calls `OnOpenEdit(entity)`.
**Add vs edit is determined purely by `_editing is null`.**

⚠ The default `Validate()` calls `_form?.Validate()` and returns an **empty list** — so AntDesign form
state is never surfaced as a blocking error unless a subclass overrides.

### 9.3 `ModalCoordinator`

`State/ModalCoordinator.cs`, scoped. `Register(Action close)` → `IDisposable`; `CloseAll()` iterates a
snapshot. Each `BaseModal` registers `CloseFromNav` in `OnInitialized` and unregisters in `Dispose`.
This is the AntDesign orphan-overlay handling described in §2.

### 9.4 Input components

| Component | Notes |
|---|---|
| `BaseInput` | Text or `Type="password"`. `MaxLength` unset means **no limit** (it used to mean 10 — see §15.9). Owns the reflection validation engine. Errors surface as a tooltip on an info icon + `has-error` CSS. API: `Validate()`, `Reset()` (clears errors, keeps the value), `SetErrors()`, `Errors` |
| `NumberInput<TValue>` | Generic shell. `Mode` = Integer/Decimal, `DecimalPlaces` (falls back to `NumberConfiguration.DecimalPlaces`, else 2). Sanitizes non-numeric chars on paste, reformats on blur |
| `IntegerInput` / `DoubleInput` | `NumberInput<int>` / `NumberInput<double>` |
| `DecimalInput` | `NumberInput<decimal>` — **declared but never used** |
| `CurrencyInput<TValue>` | + currency-symbol prefix |
| `PercentageInput` | stores a **fraction**, displays ×100 with `%` |
| `CedulaInput` | masked CR ID, `MaxLength="20"` hard-coded; delegates to `CedulaHelper.FormatCedula` |

`wwwroot/js/inputs.js` blocks non-digit keystrokes on `[data-numeric-input]` and
`[data-cedula-input]` — pure client-side keystroke filtering.

---

## 10. Per-modal inventory

### 10.1 `MaterialModal` — `ModalBase<Material, MaterialModel>`, Width 560

| Label | Component | Bound | MaxLength | Required | Default |
|---|---|---|---|---|---|
| Nombre | `BaseInput` | `Name` | 255 | ✔ | `""` |
| Tipo | `Select<UnitItem,string>` | `UnitOf` | – | ✔ visual | first unit type |
| Medida | `Select<UnitItem,string>` | `UnitSymbol` | – | ✔ visual | first symbol of type |
| Cantidad | `NumberInput<double>` | `Amount` | – | ✔ | 0 |
| Precio | `CurrencyInput<double>` | `Price` | – | ✔ | 0 |

Tabs: **Proveedores** (`SupplierLinker`) · **Etiquetas** (`TagSelector`, `ForceRender`). Cascade:
`OnTypeChanged` reloads `_unitSymbols` and resets `UnitSymbol`. Validate: name/amount/price reflection
+ `_supplierIds.Count == 0` → `"Debe agregar al menos un proveedor."`

⚠ `UnitOf`/`UnitSymbol` `[Required]` are **never validated**, and `_unitTypesList.First()` throws if
the dictionary is empty (`FormulaModal` and `ProductoModal` guard this; `MaterialModal` and
`EmpaqueModal` don't).

### 10.2 `EmpaqueModal` — `ModalBase<Packing, EmpaqueFormModel>`, Width 560

Nombre (`BaseInput`, 255, ✔) · Descripción (`TextArea` AutoSize MinRows=2, 3000) · Tipo (`Select`, ✔) ·
Medida (`Select`, ✔) · Capacidad (`NumberInput<double>`, ✔, 0) · Precio (`CurrencyInput<double>`, ✔, 0).

Tabs: Proveedores · Etiquetas. Validate: same shape as MaterialModal.

### 10.3 `FormulaModal` — `ModalBase<Formula, FormulaFormModel>`, Width 860, Vertical

| Label | Component | Bound | Notes |
|---|---|---|---|
| Nombre | `BaseInput` | `Name` | 255, ✔ |
| Descripción | `TextArea` MinRows=2 | `Description` | 3000 |
| Cantidad: | `DoubleInput` | `Amount` | ✔ → `RecalculatePrices()` |
| Tipo: | `Select` | `UnitOf` | first type |
| Medida: | `Select` | `UnitSymbol` | first symbol |
| Costo | `PriceStat` read-only | `_cost` | `_ingredients.Sum(i => i.Price)` |

**Nested table** `BaseTable<MaterialItem>` Id=`Ingrediente` in tab **Materiales**;
`@key="_ingredientTableKey"` bumped on every mutation to force a remount. **Nested sub-form**
`IngredientModal` — a `BaseModal` inside a `BaseModal`. `HandleIngredientSaved`: when adding, if the
same `MaterialId + UnitSymbol` already exists it **merges** (`Amount +=`, `Price +=`, `Round =`)
rather than duplicating. Validate: name + amount reflection + `!_ingredients.Any()` → `"Debe agregar
al menos un ingrediente."`

Tabs: **Materiales** · **Etiquetas**. Note `doc/00-progress.md` claims a "Descuento por
volumen" tab here — **there is none**; formulas have no discounts.

### 10.4 `IngredientModal` — standalone `BaseModal`, Width 680, `AutoReset=true`

Does **not** inherit `ModalBase`; declares its own `_baseModal`, `_ingModel`, `_ingForm`.
`ShowSuccessFailsNotification="false"` — no toast for an in-memory row.

| Label | Component | Bound | Notes |
|---|---|---|---|
| *(add mode only)* | `TagFilter` | – | filters the material dropdown |
| Material | `Select<Material,Guid>` | `MaterialId` | **`Disabled` in edit mode** |
| Cantidad | `NumberInput<double>` `DecimalPlaces=3` | `Amount` | ✔ → `RecalculatePrice()` |
| Unidad | `Select<UnitItem,string>` | `UnitSymbol` | first symbol of the material's `UnitOf` |
| Redondeo | `IntegerInput` | `Round` | 0 |
| Precio | `PriceStat` read-only | `_computedPrice` | `IConverterService.GetPriceOfIngredient` |

Validate is **fully imperative, touches no DataAnnotations**: `MaterialId == Guid.Empty` → `"El
material es requerido."`; `Amount <= 0` → `"La cantidad debe ser mayor a 0."` `SaveAsync` returns
`null` (no service call) and raises `OnSaved` with a `MaterialItem`. ⚠ `_selectedMaterial!` is
force-dereferenced (§15.8).

### 10.5 `PriceCalculatorModal` — `BaseModal ReadOnly`, Width 480

Read-only header (formula name + `Costo base`), one editable **Factor** (`DoubleInput`, default 1), a
**Calcular** button (`FormulaPrecio-calcular`) → `FormulaHelper.ApplyFactor(_cost, _model.Factor)`.
Footer is the ReadOnly **Cerrar**. **No validation at all**, and the computed `Nuevo Precio` is
**never persisted anywhere**.

### 10.6 `ProductoModal` — `ModalBase<Product, ProductFormModel>`, Width 780, Vertical

| Label | Component | Bound | Notes |
|---|---|---|---|
| Nombre | `BaseInput` | `Name` | 255, ✔ |
| Descripción | `TextArea` | `Description` | 3000 |
| Precio Bruto: | `CurrencyInput<double>` `Symbol="₡"` | `GrossPrice` | ✔ → recalc |
| Cantidad: | `DoubleInput` | `Amount` | **not marked Required**, no `@ref` → no inline error |
| Tipo: / Medida: | `Select` ×2 | `UnitOf` / `UnitSymbol` | first entries |
| Ganancia: | **`PercentageInput` or `CurrencyInput<double>`, swapped by `IsProfitPercentage`** | `Revenue` (nullable) | null → recalc |
| Tipo: (ganancia) | `RadioGroup<bool>` Porcentaje / Neto | `IsProfitPercentage` | `true`; switching **resets `Revenue = null`** |
| Impuesto (%): | `IntegerInput` | `Tax` | 0, stored ÷100 on save |
| Redondeo: | `IntegerInput` | `Round` | 0 |
| Precio de venta / Precio unitario | `PriceStat` ×2 | `_salePrice` / `_unitPrice` | from `SetCalculatePrices()` |

Tabs (`DefaultActiveKey="descuentos"`, redundant since it's already first): **Descuento por volumen**
(`DiscountTable`) · **Proveedores** (`SupplierLinker`) · **Etiquetas**. Validate — **the only modal
using `Validator.TryValidateObject`** with `validateAllProperties: true`, plus explicit
`_nameInput.Validate()` / `_grossPriceInput.Validate()` for the visual state, plus the supplier check.

### 10.7 `PresentacionModal` — `ModalBase<Presentacion, PresentacionFormModel>`, Width 760

| Label | Component | Bound | Notes |
|---|---|---|---|
| Nombre | `BaseInput` | `Name` | 255, ✔ |
| Descripción | `TextArea` | `Description` | 3000 |
| **Fórmula** | `Select<PresSelectItem,Guid>` | `FormulaId` | ✔, two-line option: name, then `"{Amount} {UnitSymbol} · {Cost}"` |
| **Empaque** | `Select<PresSelectItem,Guid>` | `PackingId` | ✔, **filtered to the fórmula's unit family**; `Disabled` until a fórmula is chosen |
| Ganancia | `PercentageInput` / `CurrencyInput` swapped | `Revenue` | 0; radio resets to **0** (Producto resets to null) |
| Tipo | `RadioGroup<bool>` | `IsProfitPercentage` | `true` |
| Impuesto (%) | `IntegerInput` | `Tax` | **`1`** — inconsistent with Producto's 0 |
| Redondeo | `IntegerInput` | `Round` | 0 |
| Costo Fórmula / Costo Empaque / Costo Total / Precio Venta | `PriceStat` ×4 | computed | |

Tabs: **Descuento por volumen** (`DiscountTable`) · **Etiquetas**. Loads Fórmulas + Empaques **on
every open** via `LoadForOpenAsync`, called from `OpenAdd`/`OpenEdit` — see §4.4 for why loading once
per mount was wrong.

**Unit-family filtering.** Empaques are indexed once into a `Dictionary<string, List<PresSelectItem>>`
keyed by `UnitOf`. `ApplyEmpaqueFilter` narrows the Empaque dropdown to the selected fórmula's family,
because a cross-family pair cannot be costed (§5.5). Behaviour:

- Empaque is **disabled** until a fórmula is chosen, with the hint *"Elija una fórmula para ver los
  empaques compatibles."*
- Switching to a fórmula of another family **drops the packing** and says so.
- **No matching empaques** → *"No hay empaques de tipo {X}. Cree uno en Empaques."*
- A record saved before this filter existed keeps its cross-family packing **selectable**, with a
  warning — an edit that was only meant to change the name must not silently rewrite the packing.
- The Empaque `Select` carries `@key="_empaqueSelectKey"`, a counter bumped on every option-set change
  and every programmatic clear. This is load-bearing: AntDesign only re-evaluates a `bind-Value` set
  from outside when the new value matches one of its options, and `Guid.Empty` matches none, so
  resetting the bound Guid alone would leave the old label on screen. **Keying on the unit family
  instead is not sufficient** — a grandfathered cross-family record needs its packing cleared when the
  fórmula changes *within* one family, where a family-derived key would not change.

Validate: name reflection + **existence checks, not just emptiness** —
`FormulaId == Guid.Empty || !_formulaOptions.Any(f => f.Id == FormulaId)` → `"La fórmula es
requerida."`, same for `"El empaque es requerido."` Because the options are family-filtered, that
second check is also what enforces unit compatibility. Ends with an explicit `StateHasChanged()` so
the error CSS applies immediately. **This is the correct defensive pattern that `IngredientModal`
lacks.**

### 10.8 `ProveedorModal` — `ModalBase<Supplier, SupplierFormModel>`, Width 700

| Label | Component | Bound | Default |
|---|---|---|---|
| Nombre | `BaseInput` | `Name` | 255, ✔ |
| Descripción | `TextArea` MinRows=3 | `Description` | 3000 |
| De | `TimepickerUI.Blazor.TimePicker` 12-hour | `StartTimeStr` ↔ `_startTime` | **08:00** |
| Hasta | same | `EndTimeStr` ↔ `_endTime` | **17:00** |
| Días de semana | 7 × `Checkbox`, localized | `_selectedDays` HashSet | **Mon–Fri** |

Times are bridged through `"hh:mm tt"` strings because the third-party picker binds strings.
**Nested table** `BaseTable<SupplierContact>` in tab **Contactos**; **nested sub-form**
`ContactModal`. Tabs: **Contactos** · **Etiquetas**. Validate: name reflection +
`_startTime >= _endTime` → `"La hora De debe ser menor que la hora Hasta."` + `!_selectedDays.Any()` →
`"Debe seleccionar al menos un día."` + `!_contacts.Any()` → `"Debe agregar al menos un contacto."`
`ResetForm` deliberately does **not** reset `_selectedDays` — the day selection persists between
records by design, per the comment at `ProveedorModal.razor:206`.

### 10.9 `ContactModal` — `ModalBase<SupplierContact, ContactModel>`, Width 440

Nombre (`BaseInput`, 255, ✔) · Teléfono (`BaseInput`, 20, placeholder `0000-0000`) · Correo
(`BaseInput`, 255, placeholder `correo@ejemplo.com`).

Validate: name reflection + **cross-field rule** — Phone *and* Email both blank → `"Ingrese un
teléfono o correo electrónico."`; email non-blank and invalid → `"El correo no tiene el formato
correcto."` `IsValidEmail` uses `new MailAddress(email).Address == email` in a try/catch — **no
`[EmailAddress]` attribute anywhere in the codebase**. `SaveAsync` returns `null`; in add mode it
assigns `SupplierId = Guid.NewGuid()` — an ad-hoc row identity, not a real FK.

### 10.10 `SupplierLinker` — not a `*Modal.razor`, but contains two

Toolbar: **Agregar** → a multi-select picker `<Modal>` "Seleccionar Proveedores" (OkText `Agregar`);
**Borrar** → `RemoveSelected` (**no confirmation**); **Detalles** → opens a **full `ProveedorModal` in
edit mode**.

That produces the deepest nesting in the app:
`ProductoModal → SupplierLinker → ProveedorModal → ContactModal` — **four nested `BaseModal`s**.
Loads suppliers via `GetListAsync()` in `OnInitializedAsync`.

### 10.11 `SearchTagModal` — `ModalBase<SearchTag, SearchTagFormModel>`, Width 400

Single field **Nombre** (`BaseInput`, 255, ✔). Validate = name reflection only. Message is `"El campo
es requerido"` — **no trailing period**, unlike every other model.

### 10.12 `TagSelector` — used inside 6 modals

Free-text `Input` with a live suggestion dropdown; Enter creates a new tag locally as a **purple**
`Tag`, existing ones render **blue**. `ResolveAsync()` is called from each parent's `SaveAsync`
**before** building the entity: `ISearchTagsServices.ResolveTagsAsync(existingIds, newNames)`, then
refreshes `SearchTagsState` so `TagFilter` updates. No validation, no max count, no duplicate
normalization beyond a case-insensitive compare. ⚠ Its raw `<Input>` has **no `MaxLength`** while
`SearchTags.Name` is `VARCHAR(255)`.

### 10.13 `EmpleadosModal` — `ModalBase<Employee, EmployeeModel>`, Width 560

**The most heavily validated modal.**

| Label | Component | Bound | MaxLength | Required |
|---|---|---|---|---|
| Nombre / Primer Apellido / Segundo Apellido | `BaseInput` ×3 | `FirstName`/`LastName`/`SecondLastName` | 100 | ✔ |
| Cédula | `CedulaInput` | `Cedula` | 20 fixed | ✔ |
| Celular | `BaseInput` | `Celular` | 20 | ✔ |
| Salario | `CurrencyInput<decimal>` | `Salary` | – | ✔ |
| Estado | `Select<EstadoOption,bool>` | `IsActive` | – | default `true`; going active **clears `ExitDate`** |
| Fecha de ingreso | `DatePicker<DateTime?>` `dd/MM/yyyy` | `HireDate` | – | ✔ |
| Fecha de salida | `DatePicker<DateTime?>` | `ExitDate` | – | ✔ **only when inactive**; `Disabled` when active |
| CCSS reducida (6.5%) | `Checkbox` | `ReducedCcss` | – | – |
| Habilitar acceso a Filtec Admin | `Checkbox` | `HasAdminAccess` | – | **gates the whole block below** |
| Usuario | `BaseInput` | `UserName` | 100 | conditional |
| Contraseña / Confirmar | `BaseInput Type="password"` ×2 | `Password` / `Confirm` | 50 | conditional |
| Acceso | `Select<AccessOption,AccessLevel?>` | `Access` | – | conditional; Admin/Editor/Viewer/Catálogo + contextual hint |

⚠ In edit mode **the stored plaintext password is pre-filled into both Password and Confirm** with the
comment *"so the eye toggle can reveal it"*.

Validate — the richest in the app: reflection on the 6 always-required inputs ·
`CedulaHelper.IsValidCedula` → `"La cédula no tiene un formato válido (ej. 1-0479-0037 o
155-815958029)."` (also `SetErrors`'d onto the field) · `HireDate is null` ·
`!IsActive && ExitDate is null` · and if `HasAdminAccess`: user / password / confirm-match / access,
each also pushed onto its field; else all field errors explicitly cleared. `SaveAsync` trims names,
nulls empty optionals, calls `ComposeName()`, builds a `UserAccount` only when `HasAdminAccess`.

### 10.14 `PlanillaModal` — `BaseModal`, Width 440

⚠ **Uses `FooterContent` to fully replace the CRUD footer, so the `OnValidate`/`OnSave` pipeline is
bypassed entirely.**

Desde / Hasta — `DatePicker<DateTime?>` `dd/MM/yyyy` (`Planilla-desde` / `Planilla-hasta`), defaulting
to the **current fortnight** (1st–15th or 16th–month-end). Buttons: **Generar**
(`Planilla-modal-generar`) / **Cancelar**. Validation is **inline in `Generate()`**, so errors render
in-modal (`<div class="planilla-error" role="alert" aria-live="polite">`) rather than as a
notification: `"Seleccione ambas fechas."`; `_from > _to` → `"La fecha 'Desde' no puede ser posterior
a 'Hasta'."` Then `IExportService.ExportPlanillaAsync` → JS `downloadBytes`. `Generate()` closes the
modal on success. ⚠ The range is **not bounded** — a 10-year span is accepted.

### 10.15 `AusenciasModal` — `ModalBase<Ausencia, AusenciaModel>`, Width 480

| Label | Component | Bound | Notes |
|---|---|---|---|
| Empleado | `Select<Employee,Guid>` **add mode only**; edit mode renders a plain read-only `<div>` | `EmployeeId` | ✔ |
| Tipo | `RadioGroup<decimal>` Día completo (1) / Medio día (0.5) | `Days` | default **1m** |
| Fecha | `DatePicker<DateTime?>` `dd/MM/yyyy` | `Date` | ✔ |

**The employee cannot be changed once created** — `SaveAsync` uses
`_editing?.EmployeeId ?? _model.EmployeeId`. Loads all Empleados in `OnInitializedAsync`. Validate is
**entirely imperative**; `AusenciaModel` has **zero attributes**.

### 10.16 `CatalogoModal` — `BaseModal ReadOnly`, Width 600

**View-only: no inputs, no form, no validation.** `Skeleton` while loading. Renders a hero + 4
`PriceStat` tiles + type-dependent detail rows (Producto → Unidad/Proveedores; Presentación →
Fórmula/Empaque/Costo fórmula/Costo empaque) + a manual read-only discount grid. `OpenView(item)`
**opens first, then awaits** `GetDetailAsync` — so the modal is visible and empty during the fetch.

### 10.17 `DiscountTable` — shared by ProductoModal and PresentacionModal

Pairs a `BaseTable<DiscountItem>` with its own `BaseModal` (Width 600, `SalvarText="Agregar"`,
`AutoReset="false"` so the ask-another flow fires).

| Label | Component | Bound to | Default |
|---|---|---|---|
| Desde | `IntegerInput` | `_discountModel.FromQuantity` | **1** |
| Hasta | `IntegerInput` | `_discountModel.ToQuantity` | **10**; `Disabled` when no upper limit |
| Tiene límite superior | `Checkbox` | `_hasUpperLimit` | **true** in add mode |
| % Descuento | `PercentageInput` | `_discountModel.Discount` | 0 |
| Incremento Hasta | `IntegerInput` | `_autoStepHasta` (field) | **10** |
| Incremento % | `PercentageInput` | `_autoStepDiscount` (field) | **0.01** = 1 % |

"Aumento automático" drives `Incrementar`: the next row pre-fills
`FromQuantity = (last.ToQuantity ?? last.FromQuantity) + 1`,
`Discount = last.Discount + _autoStepDiscount`, `ToQuantity = nextFrom + _autoStepHasta`.
Validate: `[Required]`/`[Range]` on all three model properties (§15.7), plus overlap detection, plus
the hand-written `_hasUpperLimit && ToQuantity <= FromQuantity`
→ `"\"Hasta\" debe ser mayor que \"Desde\"."` (see §15.7 for why the rest is inert).
`SaveDiscountAsync` mutates the in-memory list, recomputes tier prices, `SortInPlace()` by
`FromQuantity`, returns `ServiceResult.Ok()`. When `!_hasUpperLimit` it closes immediately, skipping
ask-another.

### 10.18 `UnionListModal` — raw AntDesign `<Modal>`, not `BaseModal`

`Footer="null"`, Width 520, title `"Fórmulas que usan: {material.Name}"`. A read-only flow of
`ActionButton`s, one per formula; clicking one raises `OnFormulaEdit` → `MaterialesList` opens
`FormulaModal` in edit mode. Loads via `IFormulasService.GetByMaterialIdAsync(material.Id)` **on
open**. `Open()` was `public async void` — unobserved exceptions tore down the circuit — and is now
`async Task`.

### 10.19 `LoginModal` — `BaseModal`, Width 420, custom `FooterContent`

Usuario (`BaseInput`, 100) · Contraseña (`BaseInput Type="password"`, 50). **Neither is marked
`Required`** — there is **no client-side validation at all**, so empty credentials round-trip to the
server. Wrapped in a `<Form OnFinish="DoLogin">` to suppress the browser's native `method="get"`
submit, and both inputs wire `OnKeyDown` so Enter submits — **both mechanisms are needed**; the form
has no submit button, so `OnFinish` alone never fires. **Ingresar** (`login-submit`) →
`JS.InvokeAsync<bool>("filtecLogin", …)` → on success `Nav.Refresh(forceReload: true)`; on failure
`"Usuario o contraseña inválidos."`

### 10.20 `ReconnectModal`

Native `<dialog id="components-reconnect-modal">`, Blazor's built-in reconnect UI. Not a form — and
**still in English** ("Rejoining the server…", "Retry", "Resume") in an otherwise fully Spanish app.

### 10.21 Modal lifecycle

**Open**: lists render each modal declaratively with `@ref` and call `OpenAdd()` / `OpenEdit(row)` from
`BaseTable.OnNew` / `OnEdit`; `BaseTable.OnRow` also wires **double-click → edit**.

**Close** — four paths: (1) Cancelar / X → `HandleCancel`; (2) successful **update** → sets
`_visible = false`; (3) successful **add** → stays open (auto-reset or ask-another; **No** →
`Close()`); (4) **navigation** → `ModalCoordinator.CloseAll()`. `MaskClosable="false"` means backdrop
clicks never close. **Esc still closes** via AntDesign's default `OnCancel` — worth knowing when
automating, since Esc inside an open `Select` dropdown closes the whole modal.

⚠ **Unsaved changes are NOT guarded anywhere.** Cancel / X / Esc / nav-away all discard silently. No
dirty flag, no `beforeunload`, no confirm-on-close in any of the 17 modals.

**Sticky notification**: validation errors use `Duration = 0` (never auto-dismiss) with a fixed
`Key = "modal-validation-error"` (`Helpers/NotificationHelper.cs:8,16`), so one shared notification is
replaced rather than stacked. Explicitly closed on cancel, on save start, in the `finally`, and on nav.

**AntDesign coping mechanisms** worth knowing: `TabPane ForceRender="true"` on every Etiquetas tab (so
`TagSelector`'s `@ref` is non-null when `SaveAsync` calls `ResolveAsync()`), and `@key` bumping +
`await Task.Delay(400); RecalculateAsync()` for nested-table height inside a portaled modal.

---

## 11. Tabs

`Components/AppTabs/AppTabs.razor` is a **6-line wrapper** over
`<Tabs Size="Large" Class="app-nav-tabs" Type="TabType.Card" HideAdd="true">` with `ChildContent` and
a `CaptureUnmatchedValues` splat.

**All tabs live inside modals — no list page is tabbed.**

| Host | Tabs (key → label) | Default |
|---|---|---|
| `MaterialModal` | `proveedores` → Proveedores · `etiquetas` → Search Tags | first |
| `EmpaqueModal` | `proveedores` · `etiquetas` | first |
| `FormulaModal` | `articulos` → **Materiales** · `etiquetas` | first |
| `ProveedorModal` | `contactos` → **Contactos** · `etiquetas` | first |
| `PresentacionModal` | `descuentos` → Descuento por volumen · `etiquetas` | first |
| `ProductoModal` | `descuentos` · `proveedores` · `etiquetas` | explicit `DefaultActiveKey="descuentos"` (redundant — already first) |

**Tab state never persists.** `AppTabs` exposes no `ActiveKey`/`OnChange`, holds no state, and writes
nothing to URL/storage/state service. Every reopen resets to the first tab. The `etiquetas` tab uses
`ForceRender="true"` in all six — required, not cosmetic (§10.21).

The MainLayout module switcher is **not** a `Tabs` component (§2).

---

## 12. Validation

### 12.1 Structural facts first

- **There are no AntDesign `Rules="…"` / `RuleSet` declarations anywhere in the codebase.** `Required`
  on `BaseInput`/`FormItem` is purely a **visual asterisk**.
- DataAnnotations live **only on `src/Filtec.Admin/Models/*` view models — never on `src/Filtec.Models/*`
  domain entities.**
- **All field validation is client-side.** The service layer performs **zero** field validation;
  `BaseService.AddAsync`/`UpdateAsync` go straight to the handler.
- Notably absent everywhere: `[StringLength]`, `[RegularExpression]`, `[EmailAddress]`, `[Compare]`,
  custom `ValidationAttribute`, `IValidatableObject`.

### 12.2 The two execution paths

1. **Per-input reflection** — `BaseInput.GetReflectionErrors` reads attributes off the bound property
   via the `ValueExpression` member expression. A special case forces `[Required]` to fail when a
   **non-nullable value type equals its default** (so `Amount == 0` fails `[Required]`). Only runs
   after `Validate()` sets `_submitted = true`. ⚠ **Only fields the modal holds an `@ref` to *and*
   explicitly calls `.Validate()` on are ever checked.**
2. **Whole-object** — `Validator.TryValidateObject(…, validateAllProperties: true)`, in
   `ProductoModal.razor` and `PresentacionModal.razor`. This is the only path that reaches a field with
   no `@ref`, which is why Ganancia / Impuesto / Redondeo need it for their `[Range]` to mean anything.

`Form<TModel>.Validate()` is called only in `ModalBase.Validate()` (which discards the result) and
`DiscountTable.ValidateDiscount()`.

### 12.3 DataAnnotations inventory

| File | Property | Attribute | Message |
|---|---|---|---|
| `SearchTagFormModel.cs` | `Name` | Required | `El campo es requerido` |
| `SupplierFormModel.cs` | `Name` | Required | `El nombre es requerido.` |
| `ContactModel.cs` | `Name` | Required | `El nombre es requerido.` |
| `MaterialModel.cs` | `Name`,`UnitOf`,`UnitSymbol` | Required | `El nombre es requerido.` / `El tipo es requerido.` / `La medida es requerida.` |
| `MaterialModel.cs` | `Amount`,`Price` | Range(0.001,max) / Range(1,max) | `La cantidad debe ser mayor a 0.` / `El precio debe ser mayor o igual a 1.` |
| `EmpaqueFormModel.cs` | `Name`(+MaxLength 255),`UnitOf`,`UnitSymbol`,`Capacidad`,`Price`,`Description`(MaxLength 3000) | Required + Range | `La capacidad debe ser mayor a 0.` / `El precio debe ser mayor o igual a 0.` |
| `PresentacionFormModel.cs` | `Name`(+MaxLength 255),`Description`(MaxLength 3000) | Required | `El nombre es requerido.` |
| `PresentacionFormModel.cs` | `Revenue`,`Tax`,`Round` | Range(0,max) / Range(0,100) / Range(0,6) | `La ganancia no puede ser negativa.` / `El impuesto debe estar entre 0 % y 100 %.` / `El redondeo debe estar entre 0 y 6 decimales.` |
| `ProductFormModel.cs` | `Name`,`GrossPrice`,`Amount` | Required + Range | `El precio debe ser al menos ₡1.` / `La cantidad debe ser mayor a 0.` |
| `ProductFormModel.cs` | `Revenue`,`Tax`,`Round` | same three as `PresentacionFormModel` | same three messages |
| `DiscountTable.DiscountModel` | `FromQuantity`,`ToQuantity`,`Discount` | Required + Range(1,max) / Range(1,max) / Range(0,1) | `"Desde" debe ser mayor o igual a 1.` / `"Hasta" debe ser mayor o igual a 1.` / `El descuento debe estar entre 0 % y 100 %.` |
| `FormulaFormModel.cs` | `Name`,`Amount` | Required + Range | `La cantidad es requerida.` |
| `FormulaFormModel.cs` | `IngredientFormModel.Amount` | Required + Range | **never evaluated** — `IngredientModal` validates by hand |
| `EmployeeModel.cs` | `FirstName`,`LastName`,`SecondLastName`,`Cedula`,`Celular`,`Salary` | Required ×6 | `El primer apellido es requerido.` etc. |

**Zero attributes:** `AusenciaModel`, `LoginModal.LoginForm`, `PriceCalculatorModal.CalcModel`, and
every entity in `src/Filtec.Models/`.

### 12.4 Imperative rules (all client-side)

| Location | Rule | Message |
|---|---|---|
| `MaterialModal` · `EmpaqueModal` · `ProductoModal` | no suppliers | `Debe agregar al menos un proveedor.` |
| `FormulaModal` | no ingredients | `Debe agregar al menos un ingrediente.` |
| `IngredientModal` | MaterialId empty **or no longer in the loaded materials** / `Amount <= 0` | `El material es requerido.` / `La cantidad debe ser mayor a 0.` |
| `PresentacionModal` | empty **or dangling** FormulaId / PackingId — and, since the Empaque options are family-filtered, also unit incompatibility | `La fórmula es requerida.` / `El empaque es requerido.` |
| `ProveedorModal` | no day · no contact · start ≥ end | `Debe seleccionar al menos un día.` / `Debe agregar al menos un contacto.` / `La hora De debe ser menor que la hora Hasta.` |
| `ContactModal` | phone AND email blank · invalid email | `Ingrese un teléfono o correo electrónico.` / `El correo no tiene el formato correcto.` |
| `EmpleadosModal` | cédula format · HireDate · ExitDate-when-inactive · user/password/confirm/access | see §10.13 |
| `PlanillaModal` | dates null · from > to | `Seleccione ambas fechas.` / `La fecha 'Desde' no puede ser posterior a 'Hasta'.` |
| `AusenciasModal` | empty EmployeeId (add) · null Date | `El empleado es requerido.` / `La fecha es requerida.` |
| `DiscountTable` | `ToQuantity <= FromQuantity` (only while "Tiene límite superior") | `"Hasta" debe ser mayor que "Desde".` |
| `DiscountTable` | range overlaps an existing tier | `El rango se traslapa con el descuento que inicia en {n}.` |
| `LoginModal` | server rejected | `Usuario o contraseña inválidos.` |

Regex validators: `src/Filtec.Library/CedulaHelper.cs:16-17` — nacional `^\d-\d{4}-\d{4}$`, DIMEX
`^\d{3}-\d{8,9}$`, `MaxDigits = 12`.

### 12.5 SQL-level constraints

`SQL/SqlQuery.sql` (SQL Server — the only schema script now; the `.postgresql.sql` pair was deleted
2026-07-28) — only `NOT NULL`, length caps, PK and *some* FK. **No `CHECK` constraints. The only
`UNIQUE` is `UserAccounts.EmployeeId`.** Note the junction tables carry **no PK and no index at all**;
that is deliberate given the delete-then-reinsert write pattern, but it makes every link lookup a
table scan.

Length mismatches: `Materials.UnitOf/UnitSymbol` is `VARCHAR(10)` while `Packings` uses
`NVARCHAR(50)` and `Formulas_Materials.UnitSymbol` is `NVARCHAR(50)` — three definitions of one
concept, which undercuts the "`MaxLength` must match the DB column" rule. `MaterialModel.Name` has
**no `[MaxLength]`** — only the UI `MaxLength="255"` protects the `NVARCHAR(255)` column. Money is
`FLOAT` throughout except `Employees.Salary` and `Ausencias.Days` (`DECIMAL(18,2)`), and
`UserAccounts.Password` is `NVARCHAR(50)` — too short for any real hash. **The JSON provider enforces
nothing** — every length is unbounded there.

---

## 13. Capability matrix

| Module | Create | Edit | Delete | Export | Tag filter | Column filter | Delete blocked by |
|---|:-:|:-:|:-:|:-:|:-:|:-:|---|
| Catálogo | – | – | – | – | ✔ | – | *(view only)* |
| Productos | ✔ | ✔ | ✔ | ✔ | ✔ | – | nothing |
| Presentaciones | ✔ | ✔ | ✔ | ✔ | ✔ | – | nothing |
| Materiales | ✔ | ✔ | ✔ | ✔ | ✔ | – | use in any Fórmula |
| Empaques | ✔ | ✔ | ✔ | ✔ | ✔ | – | use in any Presentación |
| Fórmulas | ✔ | ✔ | ✔ | ✔ ×2 | ✔ | – | use in any Presentación |
| Proveedores | ✔ | ✔ | ✔ | ✔ | ✔ | – | use in Material/Empaque/Producto |
| Search Tags | ✔ | ✔ | ✔ | – | – | – | nothing (cascade incomplete) |
| Empleados | ✔ | ✔ | ✔ | via Planilla | – | – | nothing |
| Ausencias | ✔ | ✔ | ✔ | – | – | **✔ only list** | nothing |

Plus, app-wide: **Exportar todo** → `Filtec.xlsx`; **Calcular Precio** on Fórmulas (preview only,
never persisted); **Planilla** fortnight payroll export.

---

## 14. Data layer

### 14.1 SQL backend

**Dapper only. Zero stored procedures. 100 % inline SQL** in `internal abstract string` properties per
handler. All values pass through Dapper anonymous objects — no injection issues found.

`src/Filtec.Data.Sql/Handlers/Handler.cs:12` — six abstract SQL slots (`SqlSelectAll`, `SqlSelectSingle`,
`SqlAdd`, `SqlUpdate`, `SqlDelete`, `SqlDeleteSubQueries`). Infrastructure:

| Member | Line | Note |
|---|---|---|
| `Execute<TResult>` | `:104` | swallows exceptions, logs, **returns `new TResult()`** — error is indistinguishable from empty |
| `ParallelRequest` | `:140` | **hard-coded `MaxDegreeOfParallelism = 1`** (config says 10) and **leaks the `DbConnection`** |
| `ExecuteAsync<TResult>` | `:157` | returns `default` on error |
| `ParallelRequestAsync` | `:190` | unbounded `Task.WhenAll`, correctly `await using` |
| `AddAsync` | `:207+` | assigns `Id = Guid.NewGuid()` and both timestamps client-side |

`UpdateAsync` runs `SqlDeleteSubQueries` then `AddRowsAsync`. There used to be a sync `Update`
alongside it that called `AddRows` **without** the delete, duplicating every child row; the whole sync
surface has since been removed (§15.6).

`SqlClientDbContext` is the only registered `IDbContext`. `NpgsqlDbContext` is implemented and **never
registered** — PostgreSQL is unreachable. The two `.postgresql.sql` scripts were deleted 2026-07-28;
the `Npgsql` package and the `PostgreSqlConnection` setting still linger (see `doc/30-code-improvements.md` item 13).

### 14.2 JSON backend

`src/Filtec.Data.Json/Handlers/Handler.cs:11` — loads the whole file into `internal List<T> Repo` once at
construction; a corrupt file is swallowed into an empty list. `Save()` rewrites the entire file.
**Every async method is `Task.FromResult(sync)` — no real async, and blocking file I/O on the Blazor
render thread.** All handlers are `AddSingleton`, so **a single shared `Repo` across every SignalR
circuit, mutated without any lock** — concurrent users can corrupt it. `presentaciones.json` is absent
from `DataBase/` and created on first save.

**Consequence for testing:** a JSON edit made while the app is running is invisible to it — the file
is read once, in the constructor. Seed before start, or restart.

### 14.3 Parity

| Capability | SQL | JSON | Verdict |
|---|---|---|---|
| Interfaces registered | 10 | 10 | at parity |
| Truly async I/O | yes | **no** | not at parity |
| Transactions | yes | **none** — a partial `Save()` leaves a half-written file | not at parity |
| Concurrency safety | per-request connections | **shared unlocked singleton list** | not at parity |
| `Packing.CanBeDeleted` | real COUNT | **hard-coded `true`** | not at parity (masked by `PackingService`) |
| `GetByUserNameAsync` casing | **case-sensitive** | **case-insensitive** | **not at parity — login differs per backend** |
| `Update` with a missing id | 0 rows → `false` | **`ArgumentOutOfRangeException`** | not at parity — JSON crashes |
| Supplier contact timestamps on add | correct | **inverted** → `default(DateTime)` | not at parity |
| `LogicalIdNumber` | never written | never assigned | at parity — **dead in both** |
| Orphan cleanup on supplier/tag delete | partial | **none** | not at parity |

### 14.4 `ServiceResult`

`src/Filtec.Services.Interface/ServiceResult.cs:3` — `record ServiceResult(bool Success, string? Error)`
with `Ok()` / `Fail(error)`. **There is no `ServiceResult<T>`**, despite `doc/00-progress.md`.
Reads return raw types and signal failure by returning `null`/empty, so **a load failure is
indistinguishable from an empty table** at the service boundary — components catch exceptions instead.

~~The `string? userId` parameter on all three `IBaseService` writes **is never read by any
implementation** — it was reserved for the `HistoryHandler` audit trail that was never built.~~
**Removed.** The writes are now `AddAsync(T)` / `UpdateAsync(T)` / `RemoveAsync(Guid)`, and
`BaseService.RemoveAsync` runs a `CanByDeletedAsync` guard before calling the handler — see
`doc/27-service-layer.md` for the per-entity dependency table.

### 14.5 HTTP endpoints

`ExportController` — `[ApiController] [Authorize] [Route("api/export")]`, 6 GET routes (`all`,
`formulas`, `formulas/detail` → zip, `products`, `suppliers`, `materials`). Implements
`IActionFilter` to enforce `AccessPolicy.CanExport` from the `AccessLevel` claim server-side —
`[Authorize]` alone only proves the caller is signed in.

⚠ **No component navigates to `/api/export/*`.** Every export button calls `IExportService` in-process
and streams bytes through JS interop (`exportHelpers.downloadBytes(base64, name, mime)`) —
contradicting `doc/00-progress.md`. The controller also has no route for
Packings, Presentaciones or Planilla. Base64-encoding a whole workbook over the SignalR circuit is
memory-heavy.

`Endpoints/AccountEndpoints.cs` — **Minimal API**, not a controller: `POST /Account/login` (form post
→ `ValidateCredentialsAsync` → 401 or cookie + 200; claims `Name`, `NameIdentifier`, `Role`,
`AccessLevel`, `EmployeeId`) and `POST /Account/logout`, grouped under `app.MapGroup("/Account")`.

**Why these can't live in `LoginModal`** — the single most-asked question about this area. The auth
cookie is a `Set-Cookie` *response header*, and `SignInAsync`/`SignOutAsync` need an `HttpContext`
whose response has not started. A Blazor Server component runs inside a SignalR circuit whose HTTP
response completed long before the user clicked anything, so calling `SignInAsync` from a component
throws `InvalidOperationException: Headers are read-only, response has already started`. Hence the
shape: component collects credentials → real HTTP POST (`wwwroot/js/login.js` via `fetch`) → that
response carries the cookie → `Nav.Refresh(forceReload: true)` builds a new circuit with the new
identity. Logout is a full-page form POST for the same reason.

- **Logout validates antiforgery** manually via `IAntiforgery.ValidateRequestAsync`, returning 400 on
  `AntiforgeryValidationException`. `UseAntiforgery` does not cover it automatically because the
  endpoint binds no form values.
- **Login is marked `.DisableAntiforgery()`**, deliberately. It *does* bind form values, so
  `UseAntiforgery` would validate it — but `<AntiforgeryToken />` renders only inside
  `<AuthorizeView><Authorized>` (the logout form), so with `prerender:false` an anonymous visitor is
  never issued a pairing cookie and every login would 400. Fixing it means emitting an antiforgery
  cookie+token for anonymous visitors — a change to the auth surface, tracked with password hashing.

Cookie config (`Program.cs:42-68`): `Filtec.Auth`, `HttpOnly`, `SameSite=Lax`,
`SecurePolicy` = `Always` outside Development/QA and `SameAsRequest` inside them (both run over plain
HTTP on localhost, where `Always` means the cookie is never sent and nobody can sign in), 8-hour
sliding, `LoginPath="/"` (there is no login
page — it's a modal), and an `OnRedirectToLogin` hook returning 401 for `/api/*`.

`UseStatusCodePagesWithReExecute("/not-found")` is registered, but a middleware immediately after it
sets `IStatusCodePagesFeature.Enabled = false` for non-GET/HEAD requests — otherwise a 401 from the
login POST would be re-executed as the not-found page and the browser would see 200 + HTML instead of
the 401 the login JS checks for.

---

## 15. Defects & gaps — ranked, with status

### 15.1 `FormulasService.RemoveAsync` guard was inverted — **FIXED**

`src/Filtec.Services/FormulasService.cs:35` read `if (!await presentacionesHandler.IsFormulaUsedAsync(id))`
— *if the formula is NOT used, refuse to delete*. So an **unused** formula could never be deleted
(with a message falsely claiming it belonged to a presentación), while a formula that **was** used
deleted freely, leaving `Presentaciones.FormulaId` dangling → FK violation on SQL Server, or a silent
zero-cost presentación on JSON. The `!` is gone; `qa/specs/formulas.spec.mjs` guards both directions.

### 15.2 `Material.PriceByUnit` had no zero guard — **FIXED**

`src/Filtec.Models/Material.cs` computed `Price / Amount`. `Amount = 0` yields `Infinity`, which propagated
through `ConverterService` into every formula cost and every `SalePrice`, and then threw
`OverflowException` on `ToRoundUp`'s `(decimal)` cast — taking down the circuit rather than showing a
bad number. The only defence was `MaterialModel`'s `[Range(0.001,…)]`, i.e. **in the UI**, so any row
written straight to the JSON file or the database bypassed it.

Now `Amount == 0 ? 0 : Price / Amount`. Zero is not *correct* — it reads as a free ingredient — but it
is visible and recoverable where the exception was neither. Guarded by `MaterialTests`, including the
`ToRoundUp` overflow that was the actual crash.

### 15.3 Converter failure modes — **FIXED**

`IConverterService.GetPriceOfIngredient` now returns `decimal?`/`double?` and yields **null** whenever
the conversion is not meaningful, instead of a number. Three separate ways it used to lie:

- `_converters[item.UnitOf]` was an **unguarded dictionary indexer**, so any `UnitOf` other than exactly
  `"Mass"`/`"Volume"`/`"Units"` threw `KeyNotFoundException` and took out the loading list. Nothing in
  SQL or JSON constrains that column. Now a `TryGetValue`.
- `MassConverter`/`VolumeConverter` **`return 0`** for an unrecognised symbol, so a typo'd unit
  **silently priced an ingredient at ₡0** — indistinguishable from a genuinely free one. `IConverter`
  now exposes `Supports(symbol)` and the service refuses rather than converting.
- **Cross-family conversion returned a meaningless factor rather than refusing.** A Volume/L fórmula
  costed into a Mass/KG empaque produced ₡34 500 where the proportional cost was ~₡862 — a
  plausible-looking number, not a zero or an error. Both symbols must now belong to the same
  converter's family.

`PresentacionesService` turns a null into `CostingError` and leaves every price at 0; the Presentaciones
list renders **"No calculable"** with the reason as a tooltip, because a ₡0 on its own reads as free.
`PresentacionModal` already prevented *creating* such a pair (§10.7), so this closes the legacy-row and
other-caller cases. Guarded by 19 tests in `ConverterServiceTests`.

The remaining consumer gap: `FormulasService.EnrichIngredients` maps null to 0, because the Fórmulas UI
constrains an ingredient's unit to its material's family and there is no display slot for a per-ingredient
error. Reachable only from hand-edited data.

### 15.4 Cascade / orphan gaps in the SQL backend — **FIXED**

The two link tables that arrived with the newer modules were never added to the hand-written cascade
SQL, so on SQL Server the DELETE itself failed (FK violation, swallowed into a bare "Error al eliminar
el registro."), while on JSON — which has no FKs — the row simply vanished and left dangling ids:

1. `SearchTagsHandler.SqlDelete` now deletes `Packings_SearchTags` and `Presentaciones_SearchTags`.
2. `SuppliersHandler.SqlDelete` now deletes `Packings_Suppliers`.

Still true and still by design: nothing deletes `Presentaciones` when their Fórmula or Empaque is
deleted — the service-layer guards in §4.3 are the protection, and both are now correct (§15.1).

The JSON half is covered by the cascade assertions in `qa/specs/searchtags.spec.mjs`, which check the
persisted files rather than the modals' chips; the SQL text itself is not reachable from the Playwright
suite because QA runs the JSON backend.

### 15.5 SQL vs JSON divergences that change behaviour — **mostly FIXED**

**Fixed**, each with a fact in `JsonHandlerTests`:

- JSON `Handler.Update` indexed `Repo[-1]` for an unknown id and threw `ArgumentOutOfRangeException`
  out of a service call. Now returns `false`, as SQL's 0-row UPDATE does.
- JSON `Handler.Remove` returned `true` unconditionally, so deleting an already-gone record reported
  success. Now returns whether anything was removed.
- **Login casing.** JSON compared case-insensitively; SQL used a bare `=`, so the answer depended on
  the column's collation. The SQL predicate is now `UPPER(UserName) = UPPER(@UserName)`, and
  `LoginService` trims the typed name once so neither backend has to.
- **Ambiguous login.** `UserName` has no UNIQUE constraint in either backend. SQL's
  `QuerySingleOrDefault` already failed closed; JSON's `FirstOrDefault` returned whichever row came
  first, so the same credentials could sign in as a different person depending on file order. JSON now
  refuses a multi-row match too — and §15.9's uniqueness guard stops new collisions being created.
- JSON supplier contacts were stamped only `if (c.IsUpdate)` — the *Update* path's condition, which is
  false for a new contact — so every contact on a new supplier persisted with `default(DateTime)`.
  Add now stamps all of them; Update backfills a contact added mid-edit.
- JSON `RemoveByEmployeeAsync` always returned `true`; now reports what happened.

**Still open:** JSON `Packing.CanBeDeleted` is hard-coded `true` (masked by `PackingService`, which asks
the handler for the real answer). `EmpleadosService.GetListAsync` uses `ToDictionary(a => a.EmployeeId)`,
which throws on a duplicate — SQL has the UNIQUE constraint on `EmployeeId`, JSON does not, so one
hand-edited JSON file still breaks the whole Empleados list.

### 15.6 Sync `Handler.Update` duplicated every child row — **FIXED**

`src/Filtec.Data.Sql/Handlers/Handler.cs` had a sync `Update` that called `AddRows` without first running
`SqlDeleteSubQueries`, so a sync update duplicated all child rows while the async path was correct.
Resolved by deleting the sync surface entirely: `IBaseService`, `IBaseServiceWitTags`, the handler
interfaces and both backends are now async-only, so there is no second write path to diverge.

### 15.7 `DiscountTable`'s `Required` marks validated nothing — **FIXED**

`DiscountTable.razor` marked `FromQuantity` and `Discount` as `Required`, but `DiscountModel` carried
**no attributes**, so `GetReflectionErrors` returned `[]`. Worse, **Hasta was bound to the plain field
`_toQuantity`** — a *field*, not a property, so `memberExpr.Member is not PropertyInfo` short-circuited
in `BaseInput.razor` and returned `[]` unconditionally. The only working rule in the modal was the
hand-written Hasta > Desde check, while three fields wore an asterisk that meant nothing.

Now `ToQuantity` is a property on `DiscountModel`, and the model carries `[Required]`/`[Range]` on all
three fields. `Discount` is `Range(0, 1)` — stored as a fraction, and **0 % is allowed on purpose**:
the first band is normally the undiscounted one, which is how the seeded Guantes product is shaped
(1-10 at 0 %, then 11-50 at 5 %). Hasta is validated only while "Tiene límite superior" is checked, and its
error state is cleared (not its value) when it is not. Added at the same time: **overlap detection**, so
two tiers can no longer cover the same quantity — something nothing in the app resolves anyway (§15.13)
— which also retires the `RowKey = FromQuantity` collision noted in §15.9.

The auto-step inputs (`_autoStepHasta`, `_autoStepDiscount`) are still component fields, and correctly
so: they carry no `Required` mark and no attributes, because they configure the next pre-fill rather
than being saved.

### 15.8 `IngredientModal` could NRE on save — **FIXED**

It force-dereferenced `_selectedMaterial!.Name` while `Validate()` only checked
`MaterialId != Guid.Empty`. Applying the tag filter can drop the chosen material out of
`_filteredMaterials`, leaving `_selectedMaterial` stale or null with `MaterialId` still set.

`Validate()` now checks **existence** — the id must still be among the loaded materials — which is the
defensive pattern `PresentacionModal` already used for its Fórmula and Empaque. `SaveAsync` also
re-resolves the material and fails with a message rather than dereferencing null, so neither path can
throw.

### 15.9 Missing validation & safeguards — **partly FIXED**

- ~~**No uniqueness check anywhere.**~~ — **FIXED.** Two Materiales, Empaques, Fórmulas, Productos,
  Presentaciones, Proveedores or Etiquetas could share a name, with nothing in the list to tell them
  apart. `BaseService` now rejects a duplicate name before writing: case-insensitive, whitespace-
  trimmed, and excluding the record being edited. An **empty** name is deliberately left to the form's
  `[Required]` — reporting "already exists" for a field the user simply left blank would be misleading.
  The comparison runs against the full list rather than a dedicated handler query, so the rule is
  identical on SQL and JSON; writes are rare and every list view already loads the same rows.

  For **Empleados** the identity fields are the ones checked, not the name: two people genuinely can be
  called "José Rodríguez", so `EmpleadosService` rejects a duplicate **cédula** (compared on digits
  only, so `1-0479-0037` and `104790037` collide) and a duplicate **UserName** (case-insensitive).
  `UserAccounts.UserName` still has no UNIQUE constraint in either schema — this closes the way new
  collisions were created, and §15.5 makes an existing collision fail closed at login rather than
  signing in as whichever row came first.
- **No optimistic concurrency.** `UpdateDateTime` is stamped but never compared; every `UPDATE` filters
  on `Id` only. Two users editing the same row → last write wins silently. Worse,
  `ModalBase.OpenEdit` stores the **live list instance**, so `ProveedorModal` and `FormulaModal`
  shallow-copy the lists but share the *element* objects — `HandleIngredientSaved`'s
  `existing.Amount += …` mutates the object the list page is still displaying **even if the user then
  hits Cancelar**.
- **No delete confirmation inside modals.** `ListToolbar` confirms list-level deletes, but nested grids
  delete immediately: `FormulaModal.HandleIngredientDelete`, `ProveedorModal.HandleContactDelete`,
  `DiscountTable.HandleDelete`, `SupplierLinker.RemoveSelected`.
- **No unsaved-changes guard** in any of the 17 modals (§10.21).
- ~~**No `Range` on `Revenue`/`Tax`/`Round`**~~ — **FIXED.** Negative margin, negative tax, negative
  rounding and a >100 % tax were all accepted. Both `ProductFormModel` and `PresentacionFormModel` now
  carry `[Range]` on the three, and `PresentacionModal` gained the whole-object validation pass that
  makes them run at all (§12.2) — none of the three has an `@ref`, so per-input reflection never saw
  them. `Revenue`'s upper bound is left open because Neto mode stores colones, not a percentage.
- ~~**No duplicate/overlap validation on discount tiers**, and `RowKey = FromQuantity` collides~~ —
  **FIXED** in §15.7. Overlapping ranges are rejected, and the row key is now the whole range.
- ~~**`ProveedorModal` contact `RowKey = SupplierId`**~~ — **FIXED.** Every contact of one supplier
  shared the real supplier id, so AntDesign saw N rows under one key and rendered only the last: with
  two stored contacts the grid showed the second **twice** and never showed the first, i.e. a saved
  contact was unreachable in the only UI that can edit or delete it, while the list's own Contactos
  column correctly read 2. `SupplierContact` has no per-row id, so `ContactKey` now keys on the row's
  own values. Guarded in `qa/specs/proveedores.spec.mjs`.
- **`AusenciaModel` has no attributes**, and nothing checks for a duplicate absence on the same date, a
  future date, or an inactive employee.
- ~~**`BaseInput.MaxLength` silently defaults to 10**~~ — **FIXED.** Unset now means no limit. Every
  direct `<BaseInput>` does declare a `MaxLength` per CODE_STANDARDS, so the victims were the numeric
  wrappers that don't: `NumberInput` and `PercentageInput` pass none, which silently truncated any
  number over 10 characters — a currency like `1.234.567,89` is 12 and lost its last two digits.
- **`PriceCalculatorModal` accepts `Factor = 0`** with no validation.
- **`PlanillaModal` does not bound the date range.**

### 15.10 Error handling — **partly FIXED**

- ~~**`CatalogoList.razor` swallows load errors with no user feedback**~~ — **FIXED.** It caught every
  exception behind a comment saying so, and Catálogo is the landing module, so a backend failure looked
  exactly like an empty catalogue. It now injects `MessageService` and reports
  "Error al cargar el catálogo.", matching every other list.
- ~~**Six lists use `_ = service.GetListAsync([]).ContinueWith(…)` in `OnInitialized`**~~ —
  **FIXED.** They read `t.Result` with no fault check, so a faulted task threw inside the continuation
  and was never observed. Now `OnInitializedAsync`.
- ~~**`UnionListModal.Open` is `async void`**~~ — **FIXED**, now `async Task`.
- `Handler.Execute` returning `new TResult()` on error means a DB failure looks like an empty table all
  the way up.
- `Directory.Build.props:6` **suppresses 16 nullable-reference warnings** (`CS8602`, `CS8618`,
  `CS8625`, …) plus `CS0168`, which is what lets all the unguarded dereferences above compile clean. A
  regex sweep for `TODO|FIXME|HACK|NotImplementedException` across all `.cs` and `.razor` returns
  **zero matches** — none of this is marked in code.

### 15.11 `SearchTagsList.LoadData` was a no-op — **FIXED**

`SearchTagsList.razor` had its reload commented out
(`//_state.SetTags(await _service.GetListAsync());`), so **Refrescar on the Etiquetas module did
nothing but toggle the spinner and re-select the first row**. Because `SearchTagsState` is scoped per
circuit and seeded once by `MainLayout`, a tag created in another session stayed invisible until a
full page reload. The reload is restored; `qa/specs/searchtags.spec.mjs` guards it with two browser
contexts (within one circuit, adding a tag updates the state directly and masks the missing reload
entirely).

### 15.12 Dead code — **OPEN**

`ExportController` (all 6 routes unreachable from the UI) · `NpgsqlDbContext` (never registered) ·
`LogicalIdNumber` (never persisted in either backend; only `ExportService.AssignLogicalIds` fabricates
values at export time, so "codes" are **not stable across exports**) · `SearchTageRelationShip` +
`ISearchTageRelationShip.cs` + `BaseSearchTagsFormulasHandler.cs` (commented out) · `DecimalInput` ·
`PlanillaCalculator` (not DI-registered) ·
`BaseTable.ShowFooter`/`RowActions`/`Hidden`/`Ellipsis`/`FooterValue`/`ColumnType.Tags` (no caller) ·
`Mass.Ounces`/`Volume.Ounces` (converter-supported, absent from the UI dicts) ·
`PresentacionesHandler.CanBeDeletedAsync` (returns `true`, not on the interface).
The ~30 sync overloads that used to sit across 5 projects are gone, along with the never-read
`string? userId` write parameter; `BaseService.RemoveAsync` now runs a virtual `CanByDeletedAsync`
guard, which is where the per-entity delete rules of §4.3 live.

### 15.13 Missing capability — **OPEN**

- **No quantity → discount-tier resolution.** `FromQuantity`/`ToQuantity` are stored and displayed but
  never used to pick a price for a given order quantity.
- **No cross-family unit conversion** (mass↔volume) — no density field exists. The modal prevents the
  attempt and the converter now refuses rather than inventing a factor (§10.7, §15.3); genuine
  conversion would need a density on `Material`/`Formula`, which is a model + SQL + JSON + UI + export
  change and a business question (is density a property of the material, the formula, or the batch?).
- **`Presentacion` has no `UnitPrice`**, and its discount base differs from `Producto`'s (§5.3).
- **No audit trail** — `IHistoryHandler`/`HistoryHandler`/`History` don't exist.
- **"Generar Producción"** (`doc/37-formulas-generar.md`) — planned, zero code.
- **`LogicalIdNumber`/`ISupplier` cleanup** (`doc/38`) — planned, zero code.

### 15.14 Security posture

**Fixed:**

- The **TEMP login bypass** that granted anonymous visitors `AccessLevel.Admin` is reverted.
  `MainLayout.razor:175` now sets `AccessLevel.Catalogo`, so an anonymous visitor sees **one module,
  read-only, with no toolbar buttons**. Guarded by `qa/specs/security.spec.mjs`.
- **`ExportController` enforces `CanExport`** server-side via `IActionFilter` (§14.5). Previously any
  signed-in cookie, including a Catálogo-level one, could fetch any export route.
- **`/Account/logout` validates antiforgery** (§14.5).
- **A Viewer could reach an editable modal by double-clicking a row.** `BaseTable.OnRow` wired
  double-click to `OnEdit` whenever the callback had a delegate, without consulting
  `AccessPolicy.CanEdit` — the Actualizar *button* was correctly hidden, so the affordance was invisible
  but live. It now falls through to `OnView` for a level that may not edit. Guarded in
  `qa/specs/security.spec.mjs` and the Viewer journey.
- **`AccessPolicy` is now enforced in the service layer.** `IAccessContext` (implemented by
  `src/Filtec.Admin/Services/AccessContext.cs`, reading the AccessLevel claim from `HttpContext` or the
  circuit's `AuthenticationStateProvider`) is injected into every service that writes.
  `BaseService.AddAsync`/`UpdateAsync`/`RemoveAsync` refuse before touching the handler, and refuse
  **before** the in-use check so an unauthorised caller cannot learn whether a record is referenced.
  `EmpleadosService` and `AusenciasService` additionally check `CanAccessModule`, because Editor
  satisfies `CanCreate`/`CanEdit`/`CanDelete` but must not reach Administración.
  `SearchTagsServices.ResolveTagsAsync` is guarded separately: it creates tags straight through the
  handler from inside every parent modal's save, so `BaseService.AddAsync`'s guard never saw it.

  This mattered because the UI could not be the last line: a Blazor Server client can dispatch an event
  at any handler in the render tree, including one behind a merely `Disabled` control. Registration
  changed with it — the CRUD services were `AddSingleton` and are now `AddScoped`, since a singleton
  holding a per-caller context would capture the first caller's level for the life of the process. The
  handlers stay singletons. Covered by `ServiceAccessTests`.

**Open:**

- **Plaintext passwords**, by explicit product decision (`UserAccount.cs:18-23`,
  `LoginService.cs:18-21`, column `NVARCHAR(50)` — too small for a hash). The XML docs on
  `IEmpleadosService.cs:8,19` say "hashed and persisted here" — the implementation does not.
- **No CSRF on `/Account/login`** — needs an antiforgery cookie+token for anonymous visitors (§14.5).
- `AllowedHosts: "*"` — needs the deployment's real hostname, which is a deployment decision rather
  than a code fix; tightening it to a guess would break the environment it is guessed wrong for.
- **SQL credentials committed in plaintext** (`appsettings.json`) · an absolute machine path hard-coded
  in `appsettings.Development.json`.
- **No enforcement below the service layer.** The handlers themselves take any call, so the guarantee
  is "every write goes through a service", which is true today (components inject the service
  interfaces; there is no other write path) but is a convention rather than a mechanism.

---

## 16. Where `doc/` contradicts the code

| Doc claim | Reality |
|---|---|
| ~~`03-shared-datatable-component.md` two-row toolbar with a conditional "Row 2"~~ | one CRUD row; no Row 2 — **doc corrected 2026-07-28** |
| `03-…` documents `Currency`, `CurrencyCode`, `TitleTemplate` on the column class | none of the three exist |
| `00-progress.md` `ServiceResult<T>` | only the non-generic record exists |
| `00-progress.md` `IDiscountService`/`DiscountService` | **no such file** — logic lives in `DiscountTable.razor` |
| `00-progress.md` `GetListWithPricesAsync` on `IFormulasService` | not on the interface; uses `new GetListAsync(tags)` |
| `00-progress.md` `IExportServices` in `Filtec.Services.Interface`, 6 methods | lives in `src/Filtec.Admin/Services/`, **9** methods |
| `00-progress.md` a "Descuento por volumen" tab on `FormulaModal` | 2 tabs only; formulas have no discounts |
| `00-progress.md` export buttons navigate to `/api/export/*` | all use JS interop; the controller is unreachable from the UI |
| `00-progress.md` `Formulas_Discounts` table | does not exist |
| `00-progress.md` `GetSuppliersAsync(Guid)` → `IEnumerable<Supplier>` | parameterless → `List<SupplierInfo>` |
| `00-progress.md` "bUnit", "65 passed" | no bUnit reference; 245 facts/theories |
| ~~`00-progress.md` Authentication "⬜ Not started"~~ | cookie auth, `AccountEndpoints`, `LoginModal` and `AccessPolicy` all exist, and `AccessPolicy` is now enforced in the service layer (§15.14). What's *actually* missing: password hashing and login CSRF, plus `AllowedHosts` as a deployment decision — **tracker corrected 2026-07-28** |
| ~~`26-authentication.md` specifies **ASP.NET Core Identity**~~ | custom cookie + `UserAccount` was built — **doc deleted 2026-07-28**; the remaining auth work is item 14 in `doc/30-code-improvements.md` |
| `archive/33-productos-qa-plan.md` header "In progress — awaiting browser QA sign-off" | tracker marks Phase 7 complete — **archived 2026-07-28** |
| `archive/34-packing.md` header "not started" | Empaques is shipped — **archived 2026-07-28** |

Also inconsistent, though not doc-related: `ReconnectModal` is untranslated English;
`PresentacionFormModel.Tax = 1` vs `ProductFormModel.Tax = 0`; `CanByDeleted` (Materials) vs
`CanBeDeleted` (Packing); `SearchTagsList` uses `Id="Tags"` while its module key is `etiquetas`;
`SearchTagFormModel`'s message has no trailing period.
