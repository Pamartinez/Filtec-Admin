# Blazor Architecture — Filtec.Admin

> **Stack change from original plan:** React + TypeScript + Ant Design → **Blazor Server + AntBlazor**

---

## Stack

| Tool | Version | Purpose |
|---|---|---|
| .NET | **10.0** | Runtime + SDK |
| Blazor Server | built-in | UI framework — runs on server, communicates via SignalR |
| AntBlazor | **0.21.x** | Component library (antblazor.com) — mirrors Ant Design visually |
| ClosedXML | **0.104.x** | Server-side Excel generation (Plan B export fallback) |

No TypeScript. No React. No Redux. No NSwag. No SCSS/Tailwind. Blazor components are written entirely in C# and Razor syntax.

---

## Blazor Server Architecture

Blazor Server runs all C# component logic **on the server**. The browser receives HTML diffs over a persistent SignalR connection.

```
Browser (HTML + SignalR) ←→ Filtec.Admin Server
                                ├── Blazor components (.razor)
                                ├── Scoped state services
                                └── Filtec.Services (direct C# calls — no HTTP)
```

**Key implication:** Components can call `await _materialsService.GetListAsync()` directly in `OnInitializedAsync`. No Axios, no HTTP client, no API layer for CRUD.

---

## Theming — CSS Custom Properties

AntBlazor's `<ConfigProvider>` does not support theme token customization. Theme is applied via CSS variable overrides in `wwwroot/css/app.css`:

```css
:root {
    /* Primary color — MediumSlateBlue, matches WinForms exactly */
    --ant-primary-color:           #7B68EE;
    --ant-primary-color-hover:     #6a57e0;
    --ant-primary-color-active:    #5a47d0;
    --ant-primary-1:               #f0eeff;   /* row hover tint */

    /* Typography — fluid scaling via clamp(min, preferred, max) */
    --ant-font-family:             'Segoe UI', sans-serif;
    --ant-font-size-base:          clamp(12px, 1.5vw, 14px);   /* 12px mobile → 14px desktop */
    --font-size-sm:                clamp(11px, 1.2vw, 12px);   /* captions, table metadata */
    --font-size-lg:                clamp(14px, 2vw, 16px);     /* drawer/modal titles */
    --font-size-title:             clamp(1rem, 2.5vw, 1.25rem); /* page section headings */
    --font-size-hero:              clamp(1.25rem, 3vw, 1.75rem); /* top-level page title */

    /* Table */
    --ant-table-header-bg:         #e8e8e8;
    --ant-table-header-color:      #262626;

    /* Borders + radius */
    --ant-border-radius-base:      6px;
    --ant-border-color-base:       #d9d9d9;

    /* Body */
    --ant-body-background:         #f8f9fa;
}
```

### Fluid Typography — `clamp()` pattern

All font sizes use `clamp(min, preferred, max)`:
- **min** — smallest size on narrow mobile viewports
- **preferred** — fluid `vw`-based value that scales with viewport width
- **max** — caps out on wide desktop screens

| Variable | Mobile | Desktop | Used for |
|---|---|---|---|
| `--ant-font-size-base` | 12px | 14px | All body text, table cells, form inputs |
| `--font-size-sm` | 11px | 12px | Captions, timestamps, metadata |
| `--font-size-lg` | 14px | 16px | Drawer/modal titles, tab labels |
| `--font-size-title` | 1rem | 1.25rem | Section headings inside pages |
| `--font-size-hero` | 1.25rem | 1.75rem | Top-level app title |

AntBlazor picks up `--ant-font-size-base` automatically for all its components. The custom variables (`--font-size-*`) are used directly in component CSS:

```css
/* e.g. BaseTable.razor.css */
.base-table-footer {
    font-size: var(--font-size-sm);
}

/* e.g. MainLayout.razor.css */
.app-title {
    font-size: var(--font-size-hero);
}
```

---

## State Management — Scoped Services

**No Redux.** State is managed through scoped DI services (one instance per SignalR circuit = one per browser tab/session).

### Pattern — per-module state service

```csharp
// State/MaterialsState.cs
public class MaterialsState
{
    private List<Material>? _items;
    private bool _loaded;

    public IReadOnlyList<Material> Items => _items ?? [];
    public bool IsLoading { get; private set; }
    public string? ErrorMessage { get; private set; }

    public event Action? OnChange;

    public async Task LoadAsync(IMaterialesService service, List<Guid>? tagIds = null)
    {
        if (_loaded && tagIds == null) return;   // fetch-once guard (no reload unless tags filter)
        IsLoading = true;
        OnChange?.Invoke();

        try
        {
            _items = tagIds?.Count > 0
                ? (await service.GetListAsync(tagIds))?.ToList()
                : (await service.GetListAsync())?.ToList();
            _loaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
            OnChange?.Invoke();
        }
    }

    public void Invalidate() => _loaded = false;   // call after create/update/delete
}
```

**Registered in Program.cs as scoped:**
```csharp
builder.Services.AddScoped<MaterialsState>();
builder.Services.AddScoped<FormulasState>();
builder.Services.AddScoped<ProductsState>();
builder.Services.AddScoped<SuppliersState>();
builder.Services.AddScoped<SearchTagsState>();
```

**Used in a component:**
```razor
@inject MaterialsState MaterialsState
@inject IMaterialesService MaterialsService
@implements IDisposable

@code {
    protected override async Task OnInitializedAsync()
    {
        MaterialsState.OnChange += StateHasChanged;
        await MaterialsState.LoadAsync(MaterialsService);
    }

    public void Dispose() => MaterialsState.OnChange -= StateHasChanged;
}
```

### Fetch-once pattern

Same principle as the original Redux design — avoid redundant server calls within a session:

```
Tab visit 1  →  _loaded = false  →  service call fires  →  _loaded = true
Tab visit 2  →  _loaded = true   →  no service call
After CRUD   →  Invalidate()     →  _loaded = false
Tab revisit  →  _loaded = false  →  service call fires once to refresh
```

---

## Routing — Blazor Router

Each module is a Blazor page with a `@page` directive:

```razor
@page "/materials"
@page "/products"
@page "/formulas"
@page "/suppliers"
@page "/search-tags"
```

Edit / New open AntBlazor `<Modal>` or `<Drawer>` — no separate routes for forms.

---

## App Navigation — AntBlazor Tabs

Top-level navigation uses `<Tabs>` matching the WinForms `tabControl2` pattern:

```
┌────────────────────────────────────────────────────────────────┐
│ [🧪 Materiales] [📦 Productos] [🔬 Fórmulas] [🏢 Proveedores] [🏷️ Search Tags]  [📊 Exportar Todo] │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│   <active module page>                                         │
│                                                                │
└────────────────────────────────────────────────────────────────┘
```

**Tab order** (left → right, matches WinForms):
1. Materiales
2. Productos
3. Fórmulas
4. Proveedores
5. Search Tags

**"Exportar Todo"** — right-aligned extra content in tab bar, always visible.

```razor
<!-- Layout/MainLayout.razor (sketch) -->
<Tabs ActiveKey="@_activeTab" OnChange="OnTabChange">
    <TabPane Key="materials"   Tab="Materiales"   Icon="experiment" />
    <TabPane Key="products"    Tab="Productos"    Icon="shopping" />
    <TabPane Key="formulas"    Tab="Fórmulas"     Icon="function" />
    <TabPane Key="suppliers"   Tab="Proveedores"  Icon="team" />
    <TabPane Key="search-tags" Tab="Search Tags"  Icon="tags" />
    <TabPane Tab="@exportButton" />   @* right-aligned extra content workaround *@
</Tabs>

@Body

@code {
    private string _activeTab = "materials";

    private void OnTabChange(string key)
    {
        _activeTab = key;
        Nav.NavigateTo($"/{key}");
    }
}
```

---

## Component Structure

Every feature module follows this pattern:

```
Pages/
└── Materials/
    ├── MaterialsList.razor        ← @page "/materials", uses BaseTable
    ├── MaterialsList.razor.css    ← scoped CSS for this page
    └── MaterialForm.razor         ← Modal or Drawer with EditForm
```

Every **shared** component:

```
Components/
└── BaseTable/
    ├── BaseTable.razor            ← <Table> wrapper with toolbar
    ├── BaseTable.razor.css        ← scoped CSS
    └── BaseTableColumn.cs         ← column definition C# class (not .razor)
```

### Scoped CSS (`.razor.css`)

Blazor supports component-scoped CSS via `.razor.css` files — no CSS Modules, no Emotion needed:

```css
/* MaterialsList.razor.css — only applies to MaterialsList.razor */
.toolbar {
    display: flex;
    align-items: center;
    gap: 8px;
    padding: 8px 0;
    border-bottom: 1px solid #dee2e6;
}

.table-container {
    flex: 1;
    overflow: hidden;
}
```

---

## Forms — Blazor EditForm + AntBlazor

Blazor forms use `EditForm` with `DataAnnotationsValidator`. AntBlazor provides the visual form components.

```razor
<Modal @bind-Visible="_modalVisible" Title="@(isEdit ? "Editar Material" : "Nuevo Material")">
    <EditForm Model="_model" OnValidSubmit="HandleSubmit">
        <DataAnnotationsValidator />

        <FormItem Label="Nombre">
            <Input @bind-Value="_model.Name" />
            <ValidationMessage For="@(() => _model.Name)" />
        </FormItem>

        <FormItem Label="Cantidad">
            <InputNumber<decimal> @bind-Value="_model.Amount" Min="0" Precision="3" />
        </FormItem>

        <div class="modal-footer">
            <Button OnClick="Cancel">Cancelar</Button>
            <Button Type="@ButtonType.Primary" HtmlType="submit" Loading="_saving">Guardar</Button>
        </div>
    </EditForm>
</Modal>
```

**Model classes** use standard .NET data annotations:

```csharp
// Filtec.Admin/Models/MaterialFormModel.cs  (view-model, separate from domain model)
public class MaterialFormModel
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(200)]
    public string Name { get; set; } = "";

    [Required]
    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public decimal Amount { get; set; }
    // ...
}
```

---

## Export — Plan A (JSInterop + SheetJS) and Plan B (ClosedXML)

### Plan A — Browser-side (primary)

SheetJS runs in the browser via JSInterop. C# passes data to JavaScript; JS generates the `.xlsx` and triggers the download.

```javascript
// wwwroot/js/export.js
window.exportToExcel = function(data, filename) {
    const wb = XLSX.utils.book_new();
    const ws = XLSX.utils.json_to_sheet(data);
    XLSX.utils.book_append_sheet(wb, ws, "Sheet1");
    XLSX.writeFile(wb, filename + ".xlsx");
};
```

```razor
@inject IJSRuntime JS

private async Task HandleExport()
{
    var data = MaterialsState.Items.Select(m => new { m.Name, m.Amount, m.Price });
    await JS.InvokeVoidAsync("exportToExcel", data, "materiales");
}
```

For complex formatting (grouped rows, colors, borders matching WinForms output), see `doc/11-export-frontend.md`.

### Plan B — Server-side ClosedXML (fallback)

An `ExportController` inside Filtec.Admin returns a file stream:

```csharp
// Controllers/ExportController.cs
[ApiController]
[Route("api/export")]
public class ExportController : ControllerBase
{
    [HttpGet("materials")]
    public async Task<IActionResult> ExportMaterials([FromServices] IMaterialesService svc)
    {
        var items = await svc.GetListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Materiales");
        // ... build sheet
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "materiales.xlsx");
    }
}
```

The Blazor component triggers this via a plain anchor tag or `NavigationManager.NavigateTo`:

```razor
<a href="/api/export/materials" download>Exportar</a>
```

---

## Project Structure

```
Filtec/Filtec.Admin/
├── Filtec.Admin.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Log4Net/log4net.config
├── wwwroot/
│   ├── css/app.css                    ← global + CSS variable overrides
│   └── js/
│       ├── export.js                  ← SheetJS helpers
│       └── download.js                ← anchor-click download helper
├── State/                             ← scoped state services
│   ├── MaterialsState.cs
│   ├── FormulasState.cs
│   ├── ProductsState.cs
│   ├── SuppliersState.cs
│   └── SearchTagsState.cs
├── Controllers/                       ← API controllers (Plan B export only)
│   └── ExportController.cs
├── Components/                        ← shared Blazor components
│   ├── BaseTable/
│   ├── ListToolbar/
│   ├── TagFilter/
│   ├── UnitSelect/
│   ├── PriceDisplay/
│   └── VolumeDiscountList/
├── Pages/                             ← feature module pages
│   ├── Materials/
│   ├── Products/
│   ├── Formulas/
│   ├── Suppliers/
│   └── SearchTags/
├── Layout/
│   ├── MainLayout.razor
│   ├── MainLayout.razor.css
│   └── NavMenu.razor
└── _Imports.razor                     ← global @using for AntDesign, etc.
```

---

## _Imports.razor (Global Usings)

```razor
@using System.Net.Http
@using Microsoft.AspNetCore.Components
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using AntDesign
@using Filtec.Admin.Components.BaseTable
@using Filtec.Admin.Components.ListToolbar
@using Filtec.Admin.State
@using Filtec.Models
@using Filtec.Services.Interface
```

---

## Program.cs (skeleton)

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAntDesign();
builder.Services.AddControllers();   // for ExportController

// Data source switching
if (builder.Configuration["DataSource"] == "Sql")
    builder.Services.RegistryHandlers(builder.Configuration);   // Filtec.Data.Sql
else
    builder.Services.RegistryHandlers(builder.Configuration);   // Filtec.Data.Json

builder.Services.RegistryServices();   // Filtec.Services

// Scoped state services
builder.Services.AddScoped<MaterialsState>();
builder.Services.AddScoped<FormulasState>();
builder.Services.AddScoped<ProductsState>();
builder.Services.AddScoped<SuppliersState>();
builder.Services.AddScoped<SearchTagsState>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
```
