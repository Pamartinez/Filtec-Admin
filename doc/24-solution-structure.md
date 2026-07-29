# Solution Structure — Formula.Calculator

Full map of every project in the solution.

> A single **`Filtec.Admin`** Blazor Server project holds the UI, calls the C# services directly, and
> hosts the few HTTP endpoints (export) internally. There is no separate API project.
> `Formula.Calculator.slnx` is the only solution file.

---

## Project Map

`Formula.Calculator.slnx` is the only solution — the modern XML format (`.slnx`), migrated from the legacy `.sln`. All 10 projects target **`net10.0`** from `Directory.Build.props` — no project overrides it.

Only **`Debug`** and **`Release`** configurations exist. The old `.sln` also declared `Test`, `x64` and `x86`, but no `.csproj` implemented them — and `Test|Any CPU` resolved inconsistently (to `Debug` for 10 projects, to `Test` for one). They were dropped in the migration.

**Every project sits directly under `src/`, flat.** No project is nested inside another, so all `ProjectReference` paths are uniformly one level (`..\X\X.csproj`) — never `..\..\`. A new project goes in `src/` so that invariant holds. The solution file stays at the repo root and references them as `src/X/X.csproj`. Solution folders below are *virtual* Solution Explorer grouping only; they do not exist on disk.

```
<repo root>
│
├── src/
│   ├── Filtec.Admin/              Blazor Server app + ExportController — THE startup project
│   ├── Filtec.Admin.Tests/        xunit + Moq + FluentAssertions — services, helpers, converters
│   ├── Filtec.Models/             domain POCOs: Formula, Material, Product, Supplier, SearchTag
│   ├── Filtec.Data.Interface/     IHandler<T>, IHandlerWitTags<T>, per-entity interfaces
│   ├── Filtec.Data.Json/          JSON file handlers — live fallback via "DataSource": "Json"
│   ├── Filtec.Data.Sql/           Dapper handlers — SQL Server
│   ├── Filtec.Services.Interface/ IFormulasService, IMaterialesService, ServiceResult, etc.
│   ├── Filtec.Services/           service implementations + ServicesRegistry + Resources.resx
│   ├── Filtec.Library/            string extension helpers, CedulaHelper, RoundingHelper
│   └── Filtec.Converters/         unit conversion helpers
│       ├── Const/                 UnitOf / UnitOfSymbol constants
│       ├── Converters/            IConverter, MassConverter, VolumeConverter, UnitConverter
│       └── UnitOf/                ⚠ vendored third-party (Apache 2.0) — see its NOTICE.md
│
├── Formula.Calculator.slnx        the only solution file
├── SQL/                           schema scripts (solution items, not a project)
│   ├── SqlQuery.sql               full DB schema — SQL Server
│   └── SqlQueryDestroy.sql        teardown script
│
├── Directory.Build.props          net10.0, Nullable, ImplicitUsings, NoWarn
├── Directory.Packages.props       central package versions (CPM)
├── NuGet.Config                   nuget.org only
├── DataBase/                      JSON seed data (gitignored)
├── qa/                            Playwright E2E suites
└── doc/                           these planning docs
```

> **`UnitOf` is no longer its own project.** It was folded into `Filtec.Converters/UnitOf/` because
> nothing else referenced it. It is vendored third-party source (UnitOf v1.0.0.0, © 2018 DIGIDEMIC LLC,
> Apache 2.0) — the per-file license headers are the attribution and must stay. Its single-letter files
> (`A.cs` … `Z.cs`) are the library's own internals, not Filtec classes. See
> `src/Filtec.Converters/UnitOf/NOTICE.md`.

### Reference graph

```
Filtec.Admin ──→ Filtec.Library, Filtec.Models, Filtec.Services.Interface,
                 Filtec.Services, Filtec.Data.Sql, Filtec.Data.Json
Filtec.Admin.Tests ──→ Filtec.Services, Filtec.Services.Interface, Filtec.Converters
Filtec.Services ──→ Filtec.Converters, Filtec.Data.Interface, Filtec.Data.Sql, Filtec.Services.Interface
Filtec.Data.Sql / Filtec.Data.Json ──→ Filtec.Library, Filtec.Data.Interface
Filtec.Data.Interface / Filtec.Services.Interface ──→ Filtec.Models
Filtec.Library, Filtec.Models, Filtec.Converters ──→ (no project references)
```

**No `Filtec.Api` project.** The Blazor Server app (`Filtec.Admin`) calls C# services directly and hosts the few API controller endpoints (export) internally.

---

## Filtec.Data.Sql — What's Already Implemented

All Dapper SQL handlers exist and are fully implemented:

| Class | Interface | Status |
|---|---|---|
| `FormulasHandler` | `IFormulasHandler` | ✅ Full CRUD + sub-tables + tag filter + `GetByMaterialId` |
| `MaterialsHandler` | `IMaterialsHandler` | ✅ Full CRUD + sub-tables + tag filter + `CanByDeleted` + `GetSuppliers` |
| `ProductsHandler` | `IProductsHandler` | ✅ Full CRUD |
| `SuppliersHandler` | `ISuppliersHandler` | ✅ Full CRUD |
| `SearchTagsHandler` | `ISearchTagsHandler` | ✅ Full CRUD |
| `Handler<T>` | base | ✅ `Execute`, `ExecuteTransaction`, `ParallelRequest` |
| `HandlerWithTags<T>` | base | ✅ `GetAllTags`, `GetList(tags)` |
| `ServicesRegistry` | DI | ✅ `RegistryHandlers(services, config)` |
| `SqlClientDbContext` | `IDbContext` | ✅ SQL Server — reads `SqlConfiguration` from appsettings |
| `NpgsqlDbContext` | `IDbContext` | ✅ PostgreSQL — same interface, swap by config |

### NuGet packages (Filtec.Data.Sql.csproj)

Versions are centrally managed — `Directory.Packages.props` is the single source of truth, so `.csproj` files carry `PackageReference` without a `Version` attribute.

| Package | Version |
|---|---|
| `Dapper.Transaction` | 2.1.35 |
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.8 |
| `Npgsql` | 10.0.3 |
| `Microsoft.Extensions.DependencyInjection` | 10.0.8 |
| `Microsoft.Extensions.Options` + `.ConfigurationExtensions` | 10.0.8 |
| `Microsoft.Extensions.Logging` | 10.0.8 |
| `Microsoft.Extensions.Logging.Log4Net.AspNetCore` | 10.0.0 |

### Target framework

`net10.0` for every project, set once in `Directory.Build.props`. No project overrides it — don't add a `<TargetFramework>` to an individual `.csproj`.

---

## Known Bugs to Fix at Implementation Time

These bugs exist in `Filtec.Data.Sql` and will cause runtime errors. Fix them during the Blazor implementation phase (not before — no speculative fixes).

| File | Line | Bug | Fix |
|---|---|---|---|
| `FormulasHandler.cs` | `GetByMaterialId` | `FROM Formula_Materials` | `FROM Formulas_Materials` |
| `FormulasHandler.cs` | `AddRows` — INSERT | `Formula_Materials`, `Formula_Discounts`, `Formula_SearchTags` | `Formulas_Materials`, `Formulas_Discounts`, `Formulas_SearchTags` |
| `MaterialsHandler.cs` | `CanDelete` SQL | `FROM Formula_Materials` | `FROM Formulas_Materials` |
| `MaterialsHandler.cs` | `GetList(tags)` | `WHERE mst.MaterialId in @ids` | `WHERE mst.SearchTagId in @ids` |
| `MaterialsHandler.cs` | `GetList(tags)` sub-table reads | Supplier IDs land in `SearchTagsIds`, tag IDs land in `Suppliers` — reads are in wrong order | Reorder reads to match `SelectSubTables` query order used by plain `GetList()` |
| `SearchTagsHandler.cs` | `SqlDelete` | `DELETE FROM Formula_SearchTags` | `DELETE FROM Formulas_SearchTags` |
| `ProductsHandler.cs` | `SqlGetMaterialsSuppliers` | `dbo.Products`, `dbo.Products_Suppliers` (SQL Server `dbo.` prefix) | Remove `dbo.` prefix — breaks PostgreSQL |

---

## Filtec.Admin — What Needs to Be Created

`src/Filtec.Admin/Filtec.Admin.csproj` — new Blazor Server project, net10.0.

**Project references:**
```xml
<ProjectReference Include="..\Filtec.Models\Filtec.Models.csproj" />
<ProjectReference Include="..\Filtec.Services.Interface\Filtec.Services.Interface.csproj" />
<ProjectReference Include="..\Filtec.Services\Filtec.Services.csproj" />
<ProjectReference Include="..\Filtec.Data.Sql\Filtec.Data.Sql.csproj" />
<ProjectReference Include="..\Filtec.Data.Json\Filtec.Data.Json.csproj" />
```

**NuGet packages:**
```xml
<PackageReference Include="AntDesign" Version="0.21.*" />
<PackageReference Include="ClosedXML" Version="0.104.*" />     <!-- Plan B export -->
```

**What to create inside Filtec.Admin:**
```
src/Filtec.Admin/
├── Filtec.Admin.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Log4Net/
│   └── log4net.config                 ← required by Filtec.Data.Sql ServicesRegistry
├── wwwroot/
│   ├── css/
│   │   └── app.css                    ← global styles + AntBlazor CSS variable overrides
│   └── js/
│       ├── export.js                  ← SheetJS helpers for Plan A export
│       └── download.js                ← browser download trigger helper
├── State/                             ← scoped state services (AppState pattern)
│   ├── MaterialsState.cs
│   ├── FormulasState.cs
│   ├── ProductsState.cs
│   ├── SuppliersState.cs
│   └── SearchTagsState.cs
├── Controllers/                       ← API controllers (export endpoints only)
│   └── ExportController.cs            ← Plan B: returns ClosedXML .xlsx file stream
├── Components/                        ← shared Blazor components
│   ├── BaseTable/
│   │   ├── BaseTable.razor
│   │   ├── BaseTable.razor.css
│   │   └── BaseTableColumn.cs         ← column definition type (C# class, not razor)
│   ├── ListToolbar/
│   │   ├── ListToolbar.razor
│   │   └── ListToolbar.razor.css
│   ├── TagFilter/
│   │   └── TagFilter.razor
│   ├── UnitSelect/
│   │   └── UnitSelect.razor
│   ├── PriceDisplay/
│   │   └── PriceDisplay.razor
│   └── VolumeDiscountList/
│       └── VolumeDiscountList.razor
├── Pages/                             ← top-level Blazor pages (@page)
│   ├── Materials/
│   │   ├── MaterialsList.razor
│   │   └── MaterialForm.razor         ← Modal or Drawer component
│   ├── Products/
│   │   ├── ProductsList.razor
│   │   └── ProductForm.razor
│   ├── Formulas/
│   │   ├── FormulasList.razor
│   │   ├── FormulaForm.razor
│   │   └── FormulaItemsTable.razor
│   ├── Suppliers/
│   │   ├── SuppliersList.razor
│   │   └── SupplierForm.razor
│   └── SearchTags/
│       ├── SearchTagsList.razor
│       └── SearchTagForm.razor
├── Layout/
│   ├── MainLayout.razor               ← AntBlazor Tabs-based nav shell
│   ├── MainLayout.razor.css
│   └── NavMenu.razor
└── _Imports.razor                     ← global @using statements
```

See `doc/archive/25-web-scaffold.md` for the original scaffold commands and configuration.

---

## Dependency Graph (simplified)

```
Filtec.Admin (Blazor Server)
  ├── Filtec.Services            (business logic — no DB knowledge)
  │     └── Filtec.Services.Interface
  │           └── Filtec.Models  (POCOs only, no deps)
  ├── Filtec.Data.Sql            (Dapper handlers)
  │     ├── Filtec.Data.Interface
  │     └── Library
  └── Filtec.Data.Json           (JSON fallback handlers)
        └── Filtec.Data.Interface
```

---

## How DataSource Switching Works

`appsettings.json → "DataSource": "Sql"` or `"Json"` controls which handler set is registered in `Program.cs`.
Unchanged from the original design — same pattern, now wired in Filtec.Admin's Program.cs instead of Filtec.Api's.
