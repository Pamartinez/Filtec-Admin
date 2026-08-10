# API Endpoints — Filtec.Admin

> **Architecture:** There is no separate `Filtec.Api` project. All CRUD operations are handled by Blazor Server components calling C# services directly (no HTTP). The only HTTP endpoints are **file downloads** (Excel export).
>
> These endpoints live **inside** `Filtec.Admin` as a standard ASP.NET Core `ApiController` — Blazor Server and API controllers coexist in the same project.

---

## Why Only Export Endpoints

Blazor Server components run on the server. They call `await _materialesService.GetListAsync()` directly — no HTTP round-trip needed. The only operation that requires an HTTP endpoint is:

**File downloads** — browsers must receive an HTTP response stream to trigger a save-as dialog. A Blazor component cannot stream bytes to the browser as a file without an HTTP endpoint.

---

## Export Controller

`Filtec/Filtec.Admin/Controllers/ExportController.cs`

Injects `IExportServices` directly — no separate builder class. The async export methods return `byte[]` (added during the async migration layer, see `doc/archive/09-async-migration.md`).

```csharp
[ApiController]
[Route("api/export")]
public class ExportController : ControllerBase
{
    private readonly IExportServices _export;

    public ExportController(IExportServices export) => _export = export;

    [HttpGet("materials")]
    public async Task<IActionResult> Materials()
    {
        var bytes = await _export.ExportMaterialsAsync();
        return File(bytes, Xlsx, "materiales.xlsx");
    }

    [HttpGet("products")]
    public async Task<IActionResult> Products()
    {
        var bytes = await _export.ExportProductsAsync();
        return File(bytes, Xlsx, "productos.xlsx");
    }

    [HttpGet("formulas")]
    public async Task<IActionResult> Formulas()
    {
        var bytes = await _export.ExportFormulasAsync();
        return File(bytes, Xlsx, "formulas.xlsx");
    }

    [HttpGet("formulas/detail")]
    public async Task<IActionResult> FormulasDetail()
    {
        var bytes = await _export.ExportFormulasSeparateAsync();
        return File(bytes, "application/zip", "formulas-detalle.zip");
        // ZIP contains one .xlsx per formula (formula name = filename)
        // Equivalent to WinForms FolderBrowserDialog behavior — one file per formula
    }

    [HttpGet("suppliers")]
    public async Task<IActionResult> Suppliers()
    {
        var bytes = await _export.ExportSuppliersAsync();
        return File(bytes, Xlsx, "proveedores.xlsx");
    }

    [HttpGet("all")]
    public async Task<IActionResult> All()
    {
        var bytes = await _export.ExportAllAsync();
        return File(bytes, Xlsx, "filtec-export.xlsx");
    }

    private const string Xlsx =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
```

---

## IExportServices — Async Methods (added during async migration)

```csharp
// Filtec.Services.Interface / IExportServices.cs
// Sync methods kept for WinForms backward compat — Async variants added
Task<byte[]> ExportMaterialsAsync();         // 2-sheet workbook: Materiales + Materiales Proveedores
Task<byte[]> ExportProductsAsync();          // 2-sheet workbook: Productos + Productos Proveedores
Task<byte[]> ExportFormulasAsync();          // 1-sheet workbook: Formulas (all formulas, grouped discounts)
Task<byte[]> ExportFormulasSeparateAsync();  // ZIP: one .xlsx per formula (formula name = filename)
Task<byte[]> ExportSuppliersAsync();         // 1-sheet workbook: Proveedores (grouped contacts)
Task<byte[]> ExportAllAsync();               // 6-sheet workbook: Formulas, Productos, Productos Proveedores, Materiales, Materiales Proveedores, Proveedores
```

The existing `ExportServices.cs` implementation wraps ClosedXML workbook generation. The Async versions run the same logic and return `ms.ToArray()` instead of opening a save dialog.

> **Formulas export column bug (fix on implementation):** WinForms `CreateWorkSheetForFormulas` writes header `Nombre | Cantidad | Unidad` but the data rows write `UnitOf` in column 2 and `Amount` in column 3 (swapped). The Blazor async implementation must write columns in header order: `Nombre` (col 1), `Cantidad` (col 2), `Unidad` (col 3).

---

## Browser-Side Trigger — NavigationManager

Blazor components trigger the download via `NavigationManager.NavigateTo`. No JSInterop needed — the browser handles the file download natively when it receives a `Content-Disposition: attachment` response.

```csharp
// Injected in the page
@inject NavigationManager Nav

// Called by the OnExport callback passed to BaseTable
private void ExportMaterials()
{
    Nav.NavigateTo("/api/export/materials");
}

// Formulas — two buttons
private void ExportFormulas()       => Nav.NavigateTo("/api/export/formulas");
private void ExportFormulasDetail() => Nav.NavigateTo("/api/export/formulas/detail");
```

No `await` needed — `NavigateTo` is synchronous. The browser opens the URL, the controller streams the file, the browser saves it.

---

## Program.cs — Required to Enable API Controllers

```csharp
// Filtec.Admin/Program.cs
builder.Services.AddControllers();   // enables ExportController

// ...

app.MapControllers();                // registers /api/export/* routes
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
```

---

## All Service Interfaces — Used Directly by Blazor Components

| Interface | Key async methods |
|---|---|
| `IFormulasService` | `GetListWithPricesAsync(tags)`, `GetAsync(id)`, `AddAsync(f)`, `UpdateAsync(f)`, `RemoveAsync(id)`, `GetByMaterialIdAsync(materialId)` |
| `IMaterialesService` | `GetListAsync(tagIds?)`, `GetAsync(id)`, `AddAsync(m)`, `UpdateAsync(m)`, `RemoveAsync(id)`, `CanByDeletedAsync(id)`, `GetAllTagsAsync()` |
| `IProductosService` | `GetListWithPricesAsync(tagIds?)`, `GetAsync(id)`, `AddAsync(p)`, `UpdateAsync(p)`, `RemoveAsync(id)` |
| `ISuppliersServices` | `GetListAsync(tagIds?)`, `GetAsync(id)`, `AddAsync(s)`, `UpdateAsync(s)`, `RemoveAsync(id)` |
| `ISearchTagsServices` | `GetListAsync()`, `GetAsync(id)`, `AddAsync(t)`, `UpdateAsync(t)`, `RemoveAsync(id)`, `ResolveTagsAsync(ids, newNames)` |
| `IExportServices` | `ExportMaterialsAsync()`, `ExportProductsAsync()`, `ExportFormulasAsync()`, `ExportFormulasSeparateAsync()`, `ExportSuppliersAsync()`, `ExportAllAsync()` |
| `IDiscountService` | `ValidateDiscount(discount, existing)`, `GetNextDiscountFrom(existing)`, `SortDiscounts(discounts)` (singleton, stateless — used by FormulasService + ProductosService internally) |
| `IUnitOfTypesService` | `GetUnitTypes()`, `GetUnitTypesSymbols()` (sync — pure in-memory data) |

All async methods follow the patterns in `doc/archive/09-async-migration.md`.

---

## Authentication — TODO

Auth is explicitly deferred. All endpoints run open during migration.

When ready, add to `Program.cs`:
```csharp
builder.Services.AddAuthentication(/* Windows or JWT */).Add...();
builder.Services.AddAuthorization();
app.UseAuthentication();
app.UseAuthorization();
```

Add `[Authorize]` to `ExportController` and `<AuthorizeView>` in Blazor components.
