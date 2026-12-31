# GitHub Copilot Instructions — Filtec Formula Calculator

> **All coding standards, naming conventions, SQL rules, and test requirements are in `.github/CODE_STANDARDS.md`.**
> Read that file before suggesting any code.

---

## Project Context

.NET 10 **Blazor Server + AntBlazor** solution — a chemical/packaging costing tool for an es-CR business. Active branch: `feature/web-migration`.

**Projects:**
- `Filtec.Models` — domain models
- `Filtec.Data.Interface` — handler interfaces
- `Filtec.Data.Sql` — Dapper SQL handlers (SQL Server), used with `DataSource=Sql` (production, QA)
- `Filtec.Data.Json` — JSON file handlers, the default for local development; must behave like the SQL ones
- `Filtec.Services.Interface` — service interfaces
- `Filtec.Services` — business logic (price calculation, validation, export)
- `Filtec.Admin` — Blazor Server app (migration target)
- `Filtec.Admin.Tests` — xUnit + Moq + FluentAssertions + bUnit

**Module development order:**
```
Search Tags → Proveedores → Materiales → Productos → Fórmulas
```

**Planning docs:** All implementation details are in `doc/`. Read the relevant doc before suggesting code for any module.

| Module | Doc |
|---|---|
| Every module — what the app actually does | `doc/39-app-behavior-map.md` |
| Shared components | `doc/03-shared-datatable-component.md` |
| Service layer | `doc/27-service-layer.md` |
| Async patterns | `doc/archive/09-async-migration.md` |
| Test cases | `doc/archive/10-test-cases.md` |
