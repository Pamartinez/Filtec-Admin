# Main Navigation — WinForms Reference + Blazor Plan

## Blazor Component Files

| File | Role |
|---|---|
| `Filtec/Filtec.Admin/Shared/MainLayout.razor` | App shell — tab bar + header Exportar button |
| `Filtec/Filtec.Admin/Shared/MainLayout.razor.css` | Full-height layout, header strip, tab styles |

**Phase:** Phase 1 in `doc/archive/00-progress.md` — the first thing built.

**WinForms visual reference:** `doc/ui-screenshots/00-main-form.md` — main form layout, button sizes, colors, Exportar position.

**Tab content (each `<TabPane>` renders one full module page):**
| Tab key | Component | Phase |
|---|---|---|
| `materiales` | `Pages/MaterialesList.razor` | Phase 5 |
| `productos` | `Pages/ProductosList.razor` | Phase 7 |
| `formulas` | `Pages/FormulasList.razor` | Phase 6 |
| `proveedores` | `Pages/ProveedoresList.razor` | Phase 4 |
| `etiquetas` | `Pages/EtiquetasList.razor` | Phase 3 |

---

## WinForms Source

```
┌──────────────────────────────────────────────────────────────────────────────────────┐
│  [📦 Materiales]  [🧴 Productos]  [🧪 Formulas]  [🚚 Proveedores]  [🏷 Search Tags]   [📊 Exportar] │
└──────────────────────────────────────────────────────────────────────────────────────┘
```

- 5 large icon tiles — clicking one opens that module as an MDI child window
- **Exportar** tile far right — separate from the 5 modules (global export)
- Active module tile is highlighted (purple/primary background, white text)
- Icons are large, colorful, centered above the label

---

## In Blazor — `<Tabs>` as top navigation

AntBlazor `<Tabs>` is the direct equivalent. Each `<TabPane>` renders the full module page. No Blazor router needed — state is preserved across tab switches via scoped services.

### Layout

```
┌─ MainLayout ──────────────────────────────────────────────────────────────────────┐
│  App title                                                              [Exportar] │
│─────────────────────────────────────────────────────────────────────────────────  │
│  [📦 Materiales] [🧴 Productos] [🧪 Formulas] [🚚 Proveedores] [🏷 Search Tags]   │
│═══════════════════════════════════════════════════════════════════════════════════ │
│                                                                                    │
│  (active module content — BaseTable + list)                                        │
│                                                                                    │
└────────────────────────────────────────────────────────────────────────────────────┘
```

### `MainLayout.razor`

```razor
@inherits LayoutComponentBase

<div class="app-layout">

    <div class="app-header">
        <span class="app-title">Filtec</span>
        <ActionButton CssClass="btn-export-detail" Icon="file-excel"
                      OnClick="ExportAll">Exportar</ActionButton>
    </div>

@* No @inject NavigationManager Nav needed in layouts — use [Inject] in @code *@

    <Tabs ActiveKey="@_activeTab"
          OnChange="@(key => _activeTab = key)"
          Size="@TabSize.Large"
          Class="app-nav-tabs">

        <TabPane Key="materiales" Tab="@TabLabel("Materiales", "materiales-icon.png")">
            <MaterialesList />
        </TabPane>

        <TabPane Key="productos" Tab="@TabLabel("Productos", "productos-icon.png")">
            <ProductosList />
        </TabPane>

        <TabPane Key="formulas" Tab="@TabLabel("Formulas", "formulas-icon.png")">
            <FormulasList />
        </TabPane>

        <TabPane Key="proveedores" Tab="@TabLabel("Proveedores", "proveedores-icon.png")">
            <ProveedoresList />
        </TabPane>

        <TabPane Key="etiquetas" Tab="@TabLabel("Search Tags", "tags-icon.png")">
            <EtiquetasList />
        </TabPane>

    </Tabs>

</div>

@code {
    [Inject] private NavigationManager Nav { get; set; } = default!;

    private string _activeTab = "materiales";

    private void ExportAll() => Nav.NavigateTo("/api/export/all");

    private RenderFragment TabLabel(string text, string icon) =>
        @<div class="nav-tab-label">
            <img src="/img/nav/@icon" alt="@text" class="nav-tab-icon" />
            <span>@text</span>
        </div>;
}
```

### CSS — `MainLayout.razor.css`

```css
.app-layout {
    display: flex;
    flex-direction: column;
    height: 100vh;
    overflow: hidden;
}

.app-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 8px 20px;
    background: #ffffff;
    border-bottom: 1px solid #e8e8e8;
}

.app-title {
    font-size: var(--font-size-hero);
    font-weight: 600;
    color: #7B68EE;
}

/* Nav tabs — match WinForms tile style */
.app-nav-tabs .ant-tabs-nav {
    background: #f5f5f5;
    padding: 8px 12px 0;
    margin: 0;
}

.app-nav-tabs .ant-tabs-tab {
    padding: 8px 20px !important;
    border-radius: 8px 8px 0 0 !important;
}

.app-nav-tabs .ant-tabs-tab-active {
    background: #7B68EE !important;
}

.app-nav-tabs .ant-tabs-tab-active .ant-tabs-tab-btn {
    color: #ffffff !important;
}

.app-nav-tabs .ant-tabs-content-holder {
    flex: 1;
    overflow: hidden;  /* each module page manages its own scroll */
}

/* Icon + label inside each tab */
.nav-tab-label {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 4px;
    min-width: 80px;
}

.nav-tab-icon {
    width: 32px;
    height: 32px;
    object-fit: contain;
}

.nav-tab-label span {
    font-size: var(--font-size-sm);
    font-weight: 500;
}
```

---

## Exportar button — top right

The **Exportar** tile calls `_exportServices.ExportAll()` — a **single Excel file with 6 sheets** covering every module. It is NOT the same as the per-module Exportar buttons.

```csharp
// ExportServices.cs
public void ExportAll()
{
    var all = (ExcelType[])Enum.GetValues(typeof(ExcelType));
    CreateExcel(all);   // one .xlsx, all 6 sheets
}
```

### ExportAll — 6 sheets produced

| Sheet name | Content | Source method |
|---|---|---|
| `Formulas` | Name, Presentación, Precio Unitario, Precio Bruto, Precio Venta + discounts (grouped/collapsed) | `CreateWorkSheetForIProducts<Formula>` |
| `Productos` | Same columns as Formulas + Proveedores count + discounts | `CreateWorkSheetForIProducts<Product>` |
| `Productos Proveedores` | LogicalId → count + list of supplier names (grouped/collapsed) | `CreateWorkSheetForSupplierAndItems<ProductSupplier>` |
| `Materiales` | Codigo, Nombre, Presentación, Cantidad, Precio de venta, Proveedores count | `CreateWorkSheetForMaterials` |
| `Materiales Proveedores` | LogicalId → count + list of supplier names (grouped/collapsed) | `CreateWorkSheetForSupplierAndItems<MaterialSupplier>` |
| `Proveedores` | Nombre, Desde, Hasta, Dias, Descripción + contacts (grouped/collapsed) | `CreateWorkSheetForSuppliers` |

### In Blazor — `ExportController` + `NavigationManager`

The header Exportar button triggers the global export via `Nav.NavigateTo` — no JSInterop, no async loading state needed. The browser receives the HTTP response from `ExportController.All()` and handles the file download natively.

```csharp
// MainLayout.razor @code — see component files section above
private void ExportAll() => Nav.NavigateTo("/api/export/all");
```

`GET /api/export/all` → `ExportController.All()` → `IExportServices.ExportAllAsync()` → 6-sheet workbook → `File(bytes, xlsx, "filtec-export.xlsx")`.

See `doc/01-backend-api.md` for the full `ExportController` implementation.

---

## Tab state and data

Because Blazor Tabs render all `<TabPane>` children at mount time (or lazily on first visit), and state is managed by **scoped services** (`MaterialsState`, `FormulasState`, etc.), switching tabs preserves the loaded data:

- First visit to Materiales tab → `MaterialsState.LoadAsync()` fetches from DB
- Switch to Formulas tab → `FormulasState.LoadAsync()` fetches
- Switch back to Materiales → state already loaded, renders immediately (fetch-once guard)

No re-fetch on every tab switch.

---

## Key Invariants

1. **5 module tabs** — Materiales, Productos, Formulas, Proveedores, Search Tags
2. **Active tab highlighted** — purple background, white text (matches WinForms active tile)
3. **Icon above label** — `flex-direction: column` in `.nav-tab-label`
4. **Exportar in header** — far right, separate from module tabs; calls `Nav.NavigateTo("/api/export/all")` — no JSInterop, no async state
5. **No page routing** — `<Tabs>` manages navigation; no `@page` directives on module pages
6. **State preserved on tab switch** — scoped services cache loaded data
