# Phase 8 — Catálogo Module

> **Status:** Planning — implementation ready to start.
> **Depends on:** Presentaciones (Phase 5c) ✅ + Productos (Phase 7) ✅
> **Position in nav:** **Catálogo** (FIRST) → Producción → Precios → Gestión

---

## Purpose

Catálogo is a **read-only unified price list** combining all Presentaciones and Productos in one view.  
It answers: *"What do we sell, at what cost, and at what price?"*

No CRUD happens here — users go to Productos or Presentaciones to manage items.  
Catálogo is the combined view handed to a salesperson or used for pricing decisions.

---

## Navigation

- **Tab label:** Catálogo
- **Tab icon:** `wwwroot/img/icons8-catalog-64.png`
- **Tab order:** FIRST (already the default `_activeModule = "catalogo"` in MainLayout)
- **Nav key:** `"catalogo"` — already wired in MainLayout as a top-level `MenuItem`

---

## List View

### Columns

| Column | Width | Producto source | Presentación source | Notes |
|---|---|---|---|---|
| Código | 90px fixed-left | `LogicalId` e.g. P1 | `LogicalId` e.g. PR1 | |
| Tipo | 130px | Badge "Producto" | Badge "Presentación" | Color badge to distinguish |
| Nombre | 200px fixed-left | `Name` | `Name` | Sortable |
| Precio Com. | 130px right-align | `GrossPrice` | `CostoTotal` | Raw cost before margin |
| Precio Venta | 130px right-align fixed-right | `SalePrice` | `SalePrice` | Final calculated price |
| Descuentos | 100px | count of `Discounts` | count of `Discounts` | Number of tiers |

### Toolbar

| Button | Color | Behavior |
|---|---|---|
| Refrescar | Blue | Reload both lists and re-merge |

**No Agregar, Actualizar, Borrar, Exportar** — read-only view.  
**Tag filter** — uses the same `<TagFilter>` component; merges tags from both types.

### Badge styling

```css
/* in CatálogoList.razor.css */
.badge-producto    { background: #e6f4ff; color: #1890ff; border: 1px solid #91caff; }
.badge-presentacion{ background: #f9f0ff; color: #722ed1; border: 1px solid #d3adf7; }
.tipo-badge {
    border-radius: 10px; padding: 2px 10px;
    font-size: 12px; font-weight: 600; white-space: nowrap;
}
```

---

## Data Model

```csharp
// Filtec.Admin/Models/CatalogItem.cs  (Admin-layer view model — not in Filtec.Models)
namespace Filtec.Admin.Models;

public class CatalogItem
{
    public Guid         Id           { get; set; }
    public string       Codigo       { get; set; } = "";   // "P1" | "PR3"
    public string       Tipo         { get; set; } = "";   // "Producto" | "Presentación"
    public string       Nombre       { get; set; } = "";
    public double       PrecioCom    { get; set; }  // GrossPrice or CostoTotal
    public double       PrecioVenta  { get; set; }  // SalePrice (computed)
    public int          Descuentos   { get; set; }  // Discounts.Count
    public List<Guid>   SearchTagsIds{ get; set; } = [];
}
```

`CatalogItem` lives in `Filtec.Admin/Models/` — it is a pure UI view model derived at runtime, never stored.

---

## Service Layer

### Interface

```csharp
// Filtec.Admin/Services/ICatalogoService.cs
namespace Filtec.Admin.Services;

public interface ICatalogoService
{
    Task<List<CatalogItem>> GetListAsync(List<Guid> tagIds);
}
```

### Implementation

```csharp
// Filtec.Admin/Services/CatalogoService.cs
internal sealed class CatalogoService(
    IProductosService        productosService,
    IPresentacionesService   presentacionesService) : ICatalogoService
{
    public async Task<List<CatalogItem>> GetListAsync(List<Guid> tagIds)
    {
        var productsTask       = productosService.GetListWithPricesAsync(tagIds);
        var presentacionesTask = presentacionesService.GetListWithPricesAsync(tagIds);
        await Task.WhenAll(productsTask, presentacionesTask);

        var items = new List<CatalogItem>();

        foreach (var p in productsTask.Result)
            items.Add(new CatalogItem
            {
                Id            = p.Id,
                Codigo        = p.LogicalId,
                Tipo          = "Producto",
                Nombre        = p.Name,
                PrecioCom     = p.GrossPrice,
                PrecioVenta   = p.SalePrice,
                Descuentos    = p.Discounts.Count,
                SearchTagsIds = p.SearchTagsIds,
            });

        foreach (var pr in presentacionesTask.Result)
            items.Add(new CatalogItem
            {
                Id            = pr.Id,
                Codigo        = pr.LogicalId,
                Tipo          = "Presentación",
                Nombre        = pr.Name,
                PrecioCom     = pr.CostoTotal,   // CostoFormula + CostoEmpaque
                PrecioVenta   = pr.SalePrice,
                Descuentos    = pr.Discounts.Count,
                SearchTagsIds = pr.SearchTagsIds,
            });

        return items
            .OrderBy(i => i.Tipo)       // Presentaciones before Productos alphabetically
            .ThenBy(i => i.Nombre)
            .ToList();
    }
}
```

**Registration** — add to `Program.cs` (not through `Filtec.Services` DI, since this is Admin-only):

```csharp
// in Program.cs
builder.Services.AddSingleton<ICatalogoService, CatalogoService>();
```

---

## Component Files

| File | Role |
|---|---|
| `Filtec.Admin/Services/ICatalogoService.cs` | Service interface |
| `Filtec.Admin/Services/CatalogoService.cs` | Merges Productos + Presentaciones |
| `Filtec.Admin/Models/CatalogItem.cs` | UI view model |
| `Components/Catalogo/CatálogoList.razor` | Read-only list with tag filter |
| `Components/Catalogo/CatálogoList.razor.css` | Badge styles + layout |

---

## CatálogoList Component

```razor
<div class="module-page">

    <div class="module-header"><h2>Catálogo</h2></div>

    <BaseTable TItem="CatalogItem"
               TestId="Catalogo"
               Columns="_columns"
               Data="_items"
               Loading="_loading"
               ScrollX="1100px"
               RowKey="@(i => i.Id.ToString())"
               OnRefresh="@(() => LoadData([]))"
               ShowSelect="false">
        <FilterContent>
            <TagFilter AllTags="_state.Tags" OnSearch="LoadData" />
        </FilterContent>
    </BaseTable>

</div>

@code {
    [Inject] private ICatalogoService _service { get; set; } = default!;
    [Inject] private SearchTagsState  _state   { get; set; } = default!;

    private List<CatalogItem> _items   = [];
    private bool              _loading = true;

    private List<BaseTableColumn<CatalogItem>> _columns = [];

    protected override void OnInitialized()
    {
        _columns =
        [
            new() { Title = "Código",       Property = i => i.Codigo,      Fixed = "left",  Width = "90px" },
            new() { Title = "Tipo",         CustomCell = TipoBadge,                         Width = "130px" },
            new() { Title = "Nombre",       Property = i => i.Nombre,      Fixed = "left",  Width = "200px", Sortable = true },
            new() { Title = "Precio Com.",  Property = i => i.PrecioCom,   Type = ColumnType.CurrencyCRC, Width = "130px" },
            new() { Title = "Precio Venta", Property = i => i.PrecioVenta, Type = ColumnType.CurrencyCRC, Width = "130px", Fixed = "right" },
            new() { Title = "Descuentos",   Property = i => i.Descuentos,  Type = ColumnType.Number, Width = "100px" },
        ];

        _ = _service.GetListAsync([]).ContinueWith(t =>
        {
            _items   = t.Result;
            _loading = false;
            _ = InvokeAsync(StateHasChanged);
        });
    }

    private async Task LoadData(List<Guid> tagIds)
    {
        _loading = true;
        StateHasChanged();
        _items   = await _service.GetListAsync(tagIds);
        _loading = false;
    }

    private RenderFragment<CatalogItem> TipoBadge => item => __builder =>
    {
        var css = item.Tipo == "Producto" ? "badge-producto" : "badge-presentacion";
        <span class="tipo-badge @css">@item.Tipo</span>;
    };
}
```

**Key design points:**
- `ShowSelect="false"` (or `@bind-Selected` not wired) — no row selection, no toolbar CRUD buttons.
- Only **Refrescar** button appears (from `OnRefresh`).
- Tag filter applies `tagIds` to `ICatalogoService.GetListAsync(tagIds)` which passes them to both child services.

---

## MainLayout Integration

Replace the "próximamente" placeholder in `MainLayout.razor`:

```razor
<!-- BEFORE -->
<div class="module-pane @(_activeModule == "catalogo" ? "module-active" : "")">
    <div class="module-coming-soon">
        <img src="img/icons8-catalog-64.png" class="coming-soon-icon" />
        <p>Catálogo — próximamente</p>
    </div>
</div>

<!-- AFTER -->
<div class="module-pane @(_activeModule == "catalogo" ? "module-active" : "")">
    <CatálogoList />
</div>
```

Add `@using Filtec.Admin.Components.Catalogo` to `_Imports.razor`.

---

## Tag Filtering Notes

Both `Product` and `Presentacion` have `SearchTagsIds`. When `tagIds` is non-empty, `GetListWithPricesAsync(tagIds)` on each service already filters by tag. The merged list naturally shows only items matching the tag filter — no extra logic needed in `CatalogoService`.

---

## No SQL / No JSON

Catálogo has no data file and no SQL table. It is 100% derived at runtime from:
- `IProductosService.GetListWithPricesAsync()` → Productos with SalePrice computed
- `IPresentacionesService.GetListWithPricesAsync()` → Presentaciones with CostoTotal + SalePrice computed

---

## QA Checklist

- [ ] Catálogo loads on app startup (it is the default active module)
- [ ] All Productos rows show Código (P1…), Tipo badge "Producto" (blue), Precio Com. = GrossPrice, Precio Venta = SalePrice
- [ ] All Presentaciones rows show Código (PR1…), Tipo badge "Presentación" (purple), Precio Com. = CostoTotal, Precio Venta = SalePrice
- [ ] Sorted: Presentaciones then Productos, each alphabetically by Nombre
- [ ] Tag filter: selecting a tag reduces both Productos and Presentaciones to only tagged items
- [ ] Clearing tag filter restores all items
- [ ] Refrescar button: shows skeleton, reloads both lists
- [ ] No Agregar/Actualizar/Borrar buttons visible
- [ ] Row click does nothing (no selection, no modal)
- [ ] Descuentos column shows count (0, 1, 2…)
- [ ] ⏸ **User QA** — review merged list, badge colors, prices; approve before post-migration cleanup

---

## Open Questions

1. **Sort order** — current plan: Presentaciones before Productos, then alphabetically within each type. Alternative: sort purely by Nombre (mixed types).
   - Recommendation: sort by Tipo first so salespeople can quickly scan "all Presentaciones" then "all Productos".

2. **Export button** — should Catálogo have an Exportar button exporting the merged list to Excel?
   - Recommendation: yes, add in Phase 8 or as a follow-up. Skip for MVP.

3. **Precio Com. label** — for Presentaciones, `PrecioCom` = `CostoTotal` (formula ingredient cost + packing cost). For Productos it is `GrossPrice` (manual entry). Both represent "cost before markup". The column label "Precio Com." covers both cases.
