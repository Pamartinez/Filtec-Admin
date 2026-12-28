# Filtec.Admin

**A pricing and catalogue web app for a small chemical-products business.** The administrator types each raw-material price once. The app works out the cost of every formula, the selling price of every product and its volume-discount tiers, and publishes them in a read-only catalogue for sellers. When a supplier changes a price, one edit updates everything downstream.

![Catalogue detail: price breakdown and volume-discount tiers, all calculated from the material prices](wiki/images/catalogo-detalle.png)

## At a glance

| | |
|---|---|
| **Built with** | C#, .NET 10, ASP.NET Core, Blazor Server, Ant Design for Blazor, SQL Server 2022, Docker |
| **Size** | About 190 C# files and 61 Razor components across 9 projects |
| **Tests** | 281 unit and component tests (xUnit, Moq, bUnit), all passing, plus 22 Playwright browser spec files |
| **History** | Migrated from a Windows Forms desktop app to the web, now SQL Server only |
| **Docs** | [A user-facing wiki](https://github.com/Pamartinez/Filtec-Admin/wiki) with screenshots, plus engineering notes in [`doc/`](doc) |

## What it shows I can do

- **Model a real domain.** Materials feed formulas, formulas and containers become presentations, and presentations and products fill the catalogue. Deleting something that is still in use is blocked. The [wiki](https://github.com/Pamartinez/Filtec-Admin/wiki/Purpose-and-Big-Picture) explains the chain in plain language.
- **Get the arithmetic right.** Unit conversion within mass, volume and units, margin as a percentage or a flat amount, tax, always-round-up pricing and open-ended discount tiers. Prices are recalculated on every read, so nothing goes stale. The exact rules are in the [price calculation reference](https://github.com/Pamartinez/Filtec-Admin/wiki/Price-Calculation-Reference).
- **Layer the code.** Web app, services, data interfaces, SQL data access, models and converters live in separate projects behind interfaces, so the services are tested without a database.
- **Test at two levels.** Fast unit and component tests, and a Playwright suite that drives the real UI against a separate, reseeded QA database.
- **Control access.** Four access levels (administrator, editor, viewer, catalogue-only), enforced per module.
- **Document it.** A [step-by-step walkthrough](https://github.com/Pamartinez/Filtec-Admin/wiki/How-the-Catalogue-Is-Built) follows one product from supplier to catalogue, using screenshots of the running app.

## How the pieces connect

![How the pieces connect](wiki/images/connections.png)

The app also manages employees, absences and fortnight payroll with Costa Rican social-security rates ([details](https://github.com/Pamartinez/Filtec-Admin/wiki/Administracion)).

## Stack

| Area | Technology |
|---|---|
| App | ASP.NET Core on .NET 10, Blazor Server (interactive server components) |
| UI | Ant Design for Blazor |
| Data | SQL Server 2022 (Docker), scripts in `SQL/` |
| Auth | Cookie authentication |
| Tests | xUnit, Moq, FluentAssertions and bUnit for the services and components; Playwright for browser tests |
| Deploy | Docker (`Dockerfile`, `docker-compose.yml`) |

The solution is layered: `Filtec.Admin` (the web app), `Filtec.Services` and `Filtec.Services.Interface`, `Filtec.Data.Interface` and `Filtec.Data.Sql`, `Filtec.Models`, `Filtec.Converters` and `Filtec.Library`.

## Run it locally

You need the .NET 10 SDK and Docker.

1. Copy `.env.example` to `.env` and set `MSSQL_SA_PASSWORD` and `FILTEC_DB_PASSWORD`.
2. Start SQL Server and create the database. `doc/40-sql-server-docker.md` has the exact order and the commands.
3. Run the app:

   ```powershell
   dotnet run --project src/Filtec.Admin
   ```

The connection string is in `src/Filtec.Admin/appsettings.json`. The development database starts nearly empty on purpose, so you add your own catalogue data.

## Tests

```powershell
dotnet test src/Filtec.Admin.Tests     # unit and component tests, 281 at the time of writing
npm ci
npm run qa                             # Playwright browser tests against a separate Filtec_QA database
```

The browser suite wipes and reseeds `Filtec_QA` on every run. Never point it at the `Filtec` database. `doc/10-test-cases.md` explains what the tests cover.

## Documentation

Some of it is in Spanish.

| File | What it covers |
|---|---|
| `doc/39-app-behavior-map.md` | What the app actually does: every list, modal, tab, validation rule and the module connections |
| `doc/40-sql-server-docker.md` | SQL Server in Docker: databases, provisioning order, backups |
| `doc/27-service-layer.md` | The service layer |
| `doc/23-ui-conventions.md`, `doc/29-adaptive-ui.md`, `doc/31-list-modal-pattern.md` | UI conventions and patterns |
| `doc/42-preparacion-maquina-despliegue.md` | Preparing a machine for deployment |
| `doc/00-progress.md` | The migration progress log |

## Module relationships (technical)

![Product chain: how the modules connect](doc/44-module-connections.svg)

Open [44-module-connections.html](doc/44-module-connections.html) in a browser for the version with the intended fonts. The full relationship table, with every foreign key, is in [39-app-behavior-map.md](doc/39-app-behavior-map.md) section 4.

### Reading the diagram

| From | To | Link | What it means |
|---|---|---|---|
| Materiales | Fórmulas | M:N | A fórmula is a list of materials, each with an amount, unit and rounding. Stored in `Formulas_Materials`. |
| Fórmulas | Presentaciones | 1:N | A presentación points at one fórmula (`FormulaId`). |
| Empaques | Presentaciones | 1:N | A presentación points at one empaque (`PackingId`). |
| Proveedores | Materiales, Empaques, Productos | M:N | Suppliers are linked through three join tables. |
| Productos, Presentaciones | Catálogo | read-only | Catálogo is a union of the two, not a table of its own. |

### Two links that do not exist

- **Fórmulas and Empaques are not linked.** They only meet inside a Presentación, which is the one place that holds both foreign keys.
- **Materiales and Productos are not linked.** A Producto is a resold item with a hand-typed price and no ingredients. They share only Proveedores.

### What the links block

- A Material used by any Fórmula cannot be deleted.
- A Fórmula used by any Presentación cannot be deleted.
- An Empaque used by any Presentación cannot be deleted.
- A Proveedor used by any Material, Empaque or Producto cannot be deleted.

### Left out on purpose

Search Tags (they attach to six modules and would bury the chain), Empleados, Ausencias and login accounts.
