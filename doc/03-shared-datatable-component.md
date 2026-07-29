# BaseTable & ListToolbar — Blazor Components

## Overview

Two Blazor components work together to build every list view in the application:

| Component | File | Responsibility |
|---|---|---|
| `ListToolbar` | `Components/ListToolbar/ListToolbar.razor` | Filter slot + action buttons (New / Edit / Delete / Export + extras) |
| `BaseTable<TItem>` | `Components/BaseTable/BaseTable.razor` | Owns toolbar + AntBlazor `<Table>` + footer row. Every list page uses this. |

**Design decisions:**
- Columns defined as `List<BaseTableColumn<TItem>>` (C# class, not markup) — centralizes formatting logic
- `BaseTable` owns `ListToolbar` internally — page passes `OnNew`/`OnEdit`/`OnDelete`/`OnExport` callbacks
- `BaseTable` manages row selection state and passes the selected row to the toolbar automatically

---

## Visual Layout

```
┌─ BaseTable ────────────────────────────────────────────────────────────────────┐
│                                                                                │
│  ┌─ ListToolbar ───────────────────────────────────────────────────────────┐  │
│  │  Etiquetas de Busqueda                                                  │  │  ← FilterContent slot (optional)
│  │  [Select multi-tag picker          ]  □ Búsqueda automática  [Buscar]   │  │
│  │                                                                         │  │
│  │  Action row — one row, each button gated on its own callback/slot:      │  │
│  │  [+ Agregar] [👁 Ver] [✏ Actualizar] [🗑 Borrar] [⟳ Refrescar]          │  │
│  │  [extra module button...]  [X Exportar]                                 │  │
│  └─────────────────────────────────────────────────────────────────────────┘  │
│                                                                                │
│  ┌─ AntBlazor <Table> (scrollable, fills remaining height) ───────────────┐  │
│  │  ○ │ Col 1        │ Col 2    │ Col 3      │ ...              ← header  │  │
│  │────┼──────────────┼──────────┼────────────┼────────────────────────────│  │
│  │  ○ │ row          │ value    │ ₡1,234.567 │                            │  │
│  │  ● │ row selected │ value    │ ₡8,200.000 │          ↕ scrollable body │  │
│  │  ○ │ row          │ value    │ —          │                            │  │
│  └─────────────────────────────────────────────────────────────────────────┘  │
│                                                                                │
│  ┌─ Footer <div> (when ShowFooter=true) ──────────────────────────────────┐  │
│  │  Total │            │ ₡23,080.000 │ ₡17,310.000 │                      │  │
│  └─────────────────────────────────────────────────────────────────────────┘  │
└────────────────────────────────────────────────────────────────────────────────┘
```

### Toolbar layout

`ListToolbar.razor` renders an **optional filter row** followed by a **single action row** — every
button lives in the same `.list-toolbar-crud` div. There is no second row.

| Element | Rendered when |
|---|---|
| `.list-toolbar-filter` | `FilterContent` is provided — `<TagFilter>` in 4 modules, omitted for Etiquetas |
| **Agregar** | `OnNew.HasDelegate && CanCreate` |
| **Ver** | `OnView.HasDelegate` — `Disabled` when `SelectedRow is null` |
| **Actualizar** | `OnEdit.HasDelegate && CanEdit` — `Disabled` when `SelectedRow is null` |
| **Borrar** | `OnDelete is not null && CanDelete` — `Disabled` when `SelectedRow is null` |
| **Refrescar** | `OnRefresh.HasDelegate` |
| `ExtraButtons` | slot is provided — Formulas button (Materiales), second export (Formulas) |
| **Exportar** | `OnExport is not null && CanExport` — `Disabled` when `!HasData` |

The `CanCreate` / `CanEdit` / `CanDelete` / `CanExport` gates default to `true` and are driven by
`BaseTable` from the current role, so an access level removes a button from the DOM rather than
disabling it.

Borrar opens a confirmation `Modal` rather than deleting immediately; `DeleteLabel` supplies the
record name for the prompt.

**Layout rules:**
- No pagination — `HidePagination="true"` always
- Vertical scroll: `ScrollY="calc(100vh - {ScrollOffsetPx}px)"` — header stays fixed, body scrolls
- Horizontal scroll: `ScrollX` set per module (see Responsive section) — enables fixed left/right columns
- Footer row: custom `<div>` below the table (AntBlazor has no built-in summary row)

---

## Column Definition — `BaseTableColumn<TItem>`

```csharp
// Components/BaseTable/BaseTableColumn.cs
public class BaseTableColumn<TItem>
{
    /// Column header text
    public string Title { get; init; } = "";

    /// Property expression for standard fields — renders as PropertyColumn (type-aware sort).
    /// Use this for all direct model properties where sort correctness matters.
    /// e.g. Property = f => f.Name,  Property = f => f.GrossPrice
    public Expression<Func<TItem, object?>>? Property { get; init; }

    /// Function to extract the cell value for computed/derived fields — renders as TableColumn.
    /// Use when the value cannot be expressed as a direct property (e.g. "HH:mm – HH:mm" schedule string).
    /// Ignored when CustomCell is set.
    public Func<TItem, object?>? GetValue { get; init; }

    /// Controls auto-formatting (FormatHelper) and fallback sort strategy
    public ColumnType Type { get; init; } = ColumnType.Text;

    /// Only used when Type = CurrencyCRC or CurrencyUSD
    public CurrencyCode Currency { get; init; } = CurrencyCode.CRC;

    /// Enables AntBlazor's built-in column sort (click header to sort)
    public bool Sortable { get; init; }

    /// Custom column header content — use when the header needs an icon or rich markup.
    /// When set, Title is ignored for rendering (still used for accessibility/tooltip).
    /// e.g. TitleTemplate = @<span><Icon Type="@IconType.Outline.Environment" /> Dirección</span>
    public RenderFragment? TitleTemplate { get; init; }

    /// Custom sort comparer for this column. Overrides the default GetDefaultSorter(ColumnType).
    /// Nulls should always be handled: if (a is null && b is null) return 0; if (a is null) return -1; ...
    /// e.g. SorterCompare = (a, b) => (int)a! - (int)b!
    public Func<object?, object?, int>? SorterCompare { get; init; }

    /// Optional fixed pixel or percent width, e.g. "120px" or "15%"
    public string? Width { get; init; }

    /// Pins column to left or right viewport edge. Requires ScrollX set on BaseTable.
    public ColumnFixPlacement? Fixed { get; init; }

    /// Content alignment within the cell. Defaults to Left; use Right for numbers/currency.
    public ColumnAlign? Align { get; init; }

    /// Truncate overflowing text with ellipsis. Useful for long Description columns.
    public bool Ellipsis { get; init; }

    /// Hide this column without removing it from the column list.
    public bool Hidden { get; init; }

    /// Override for complex cell content (Tags, badges, etc.)
    /// Receives the row item. If provided, Type/Currency/GetValue are ignored for rendering.
    public RenderFragment<TItem>? CustomCell { get; init; }

    /// For the footer row: compute a display value from all rows.
    /// e.g. col with Type=CurrencyCRC: sum => FormatHelper.AsCRC(items.Sum(i => i.Price))
    public Func<IEnumerable<TItem>, object?>? FooterValue { get; init; }
}
```

### Property vs GetValue — when to use which

| Scenario | Use |
|---|---|
| Direct model property (`f.Name`, `f.GrossPrice`, `f.CreateDateTime`) | `Property = f => f.Name` |
| Computed/derived display value (`"HH:mm – HH:mm"`, `count.ToString()`) | `GetValue = f => ...` |
| Complex cell content (Tags chips, badges, icons) | `CustomCell = f => @<.../>` |

`Property` enables `PropertyColumn` which sorts by the actual .NET type (decimal sorts as decimal, DateTime as DateTime). `GetValue` falls back to `TableColumn` with a type-aware `SorterCompare` derived from `ColumnType`.

### ColumnType enum

```csharp
// Components/BaseTable/ColumnType.cs
public enum ColumnType
{
    Text,
    Number,
    CurrencyCRC,   // ₡ — es-CR locale
    CurrencyUSD,   // $ — en-US locale
    Percent,
    Date,
    Tags           // renders List<string> as <Tag> chips
}
```

### CurrencyCode enum

```csharp
public enum CurrencyCode { CRC, USD }
```

### FormatHelper — cell value formatting

```csharp
// Helpers/FormatHelper.cs
public static class FormatHelper
{
    private static readonly CultureInfo CRC = new("es-CR");
    private static readonly CultureInfo USD = new("en-US");

    public static string Format(object? value, ColumnType type, CurrencyCode currency = CurrencyCode.CRC)
    {
        if (value is null) return "—";

        return type switch
        {
            ColumnType.Text        => value.ToString() ?? "—",
            ColumnType.Number      => Convert.ToDouble(value).ToString("N3", CRC),
            ColumnType.CurrencyCRC => Convert.ToDouble(value).ToString("C3", CRC),   // ₡1.234,567
            ColumnType.CurrencyUSD => Convert.ToDouble(value).ToString("C3", USD),   // $1,234.567
            ColumnType.Percent     => FormatPercent(Convert.ToDouble(value)),
            ColumnType.Date        => FormatDate(value),
            _                      => value.ToString() ?? "—"
        };
    }

    private static string FormatPercent(double value)
    {
        if (value == 0) return "0%";
        var pct = (value * 100).ToString("F2", CRC) + "%";
        // Guard: very small positives rounding to "0.00%" → show "0.01%"
        return pct == "0,00%" && value > 0 ? "0,01%" : pct;
    }

    private static string FormatDate(object value)
    {
        if (value is DateTime dt)      return dt.ToString("dd/MM/yyyy");
        if (value is DateTimeOffset dto) return dto.ToString("dd/MM/yyyy");
        return DateTime.TryParse(value.ToString(), out var parsed)
            ? parsed.ToString("dd/MM/yyyy") : "—";
    }

    // Shorthand helpers for direct use in Blazor markup
    public static string AsCRC(double? value)   => value.HasValue ? value.Value.ToString("C3", CRC) : "—";
    public static string AsUSD(double? value)   => value.HasValue ? value.Value.ToString("C3", USD) : "—";
    public static string AsNumber(double? value) => value.HasValue ? value.Value.ToString("N3", CRC) : "—";
    public static string AsDate(DateTime? value) => value.HasValue ? value.Value.ToString("dd/MM/yyyy") : "—";
}
```

**Null rule:** `null` always renders as `"—"`. Zero (`0`) is a valid value and renders as formatted number — never `"—"`.

---

## Usage — Defining Columns

```csharp
// Pages/Formulas/FormulasList.razor — @code section
private readonly List<BaseTableColumn<Formula>> _columns =
[
    // Property = direct model field → PropertyColumn (type-aware sort)
    new() { Title = "Nombre",          Property = f => f.Name,           Type = ColumnType.Text,        Sortable = true },
    new() { Title = "Cantidad",        Property = f => f.Amount,         Type = ColumnType.Number },
    new() { Title = "Precio Bruto",    Property = f => f.GrossPrice,     Type = ColumnType.CurrencyCRC, Sortable = true,
            Align = ColumnAlign.Right, FooterValue = items => items.Sum(f => f.GrossPrice) },
    new() { Title = "Precio Venta",    Property = f => f.SalePrice,      Type = ColumnType.CurrencyCRC,
            Align = ColumnAlign.Right, FooterValue = items => items.Sum(f => f.SalePrice) },
    new() { Title = "Precio Unitario", Property = f => f.UnitPrice,      Type = ColumnType.CurrencyCRC, Align = ColumnAlign.Right },
    new() { Title = "Creado",          Property = f => f.CreateDateTime, Type = ColumnType.Date },

    // CustomCell — for Tags (no Property/GetValue needed)
    new() { Title = "Etiquetas", CustomCell = f => @<TagList Tags="f.Tags" /> },
];
```

**Fixed columns example (Formulas list — wide table):**
```csharp
new() { Title = "Nombre",       Property = f => f.Name,       Type = ColumnType.Text,
        Fixed = ColumnFixPlacement.Left, Width = "180px", Sortable = true },
// ... middle columns ...
new() { Title = "Precio Venta", Property = f => f.SalePrice,  Type = ColumnType.CurrencyCRC,
        Fixed = ColumnFixPlacement.Right, Width = "130px", Align = ColumnAlign.Right },
```
```razor
<BaseTable ... ScrollX="1400px" />
```

---

## BaseTable.razor — Component Design

```razor
@* Components/BaseTable/BaseTable.razor *@
@typeparam TItem where TItem : class

<div class="base-table-container">

    @* Toolbar — always rendered; page controls visibility via callbacks *@
    <ListToolbar TItem="TItem"
                 SelectedRow="@SelectedRow"
                 HasData="@(Data?.Any() == true)"
                 OnNew="@OnNew"
                 OnEdit="@(OnEdit is not null ? () => OnEdit(SelectedRow!) : null)"
                 OnDelete="@(OnDelete is not null ? () => OnDelete(SelectedRow!) : null)"
                 OnExport="@OnExport"
                 LoadingExport="@LoadingExport"
                 ExtraButtons="@ExtraButtons"
                 FilterContent="@FilterContent" />

    @* Table *@
    @if (Loading)
    {
        <TableSkeleton Rows="8" Columns="@Columns.Count" />
    }
    else
    {
        <Table TItem="TItem"
               DataSource="@Data"
               HidePagination
               RowKey="@RowKey"
               ScrollX="@ScrollX"
               ScrollY="@($"calc(100vh - {ScrollOffsetPx}px)")"
               OnRow="GetRowAttrs"
               @bind-SelectedRows="_selectedRows"
               RowClassName="@GetRowClass">

            @foreach (var col in Columns)
            {
                var c = col;   @* capture for lambda *@

                @if (c.Property is not null)
                {
                    @* PropertyColumn — type-aware sort by default; custom SorterCompare overrides *@
                    <PropertyColumn TItem="TItem" TProp="object"
                                    Property="@c.Property"
                                    Title="@c.Title"
                                    Width="@c.Width"
                                    Fixed="@c.Fixed"
                                    Align="@c.Align"
                                    Ellipsis="@c.Ellipsis"
                                    Hidden="@c.Hidden"
                                    Sortable="@c.Sortable"
                                    SorterCompare="@c.SorterCompare">
                        @if (c.TitleTemplate is not null)
                        {
                            <TitleTemplate>@c.TitleTemplate</TitleTemplate>
                        }
                        <CellRender Context="cell">
                            @if (c.CustomCell is not null)
                            {
                                @c.CustomCell(cell.Row)
                            }
                            else
                            {
                                @FormatHelper.Format(c.Property.Compile()(cell.Row), c.Type, c.Currency)
                            }
                        </CellRender>
                    </PropertyColumn>
                }
                else
                {
                    @* TableColumn — for computed/custom values; sort via custom or ColumnType comparer *@
                    <TableColumn TData="object"
                                 Title="@c.Title"
                                 Width="@c.Width"
                                 Fixed="@c.Fixed"
                                 Align="@c.Align"
                                 Ellipsis="@c.Ellipsis"
                                 Hidden="@c.Hidden"
                                 Sortable="@c.Sortable"
                                 SorterCompare="@(c.SorterCompare ?? GetDefaultSorter(c.Type))">
                        <CellRender Context="cell">
                            @if (c.CustomCell is not null)
                            {
                                @c.CustomCell(cell.Row)
                            }
                            else
                            {
                                @FormatHelper.Format(c.GetValue?.Invoke(cell.Row), c.Type, c.Currency)
                            }
                        </CellRender>
                    </TableColumn>
                }
            }
        </Table>

        @* Footer row — AntBlazor has no built-in summary row; rendered as a styled div *@
        @if (ShowFooter && Data?.Any() == true)
        {
            <div class="base-table-footer">
                @foreach (var col in Columns)
                {
                    <div class="base-table-footer-cell" style="width: @(col.Width ?? "auto")">
                        @if (col.FooterValue is not null)
                        {
                            @FormatHelper.Format(col.FooterValue(Data), col.Type, col.Currency)
                        }
                    </div>
                }
            </div>
        }
    }
</div>

@code {
    [Parameter, EditorRequired] public List<BaseTableColumn<TItem>> Columns { get; set; } = [];
    [Parameter] public IEnumerable<TItem>? Data { get; set; }
    [Parameter] public bool Loading { get; set; }
    [Parameter] public Func<TItem, string>? RowKey { get; set; }
    [Parameter] public bool ShowFooter { get; set; }
    [Parameter] public int ScrollOffsetPx { get; set; } = 220;   // tune per module if needed
    [Parameter] public string? ScrollX { get; set; }             // required when any column uses Fixed
    [Parameter] public bool LoadingExport { get; set; }
    [Parameter] public RenderFragment? ExtraButtons { get; set; }
    [Parameter] public RenderFragment? FilterContent { get; set; }

    // Callbacks — toolbar buttons only shown when these are provided
    [Parameter] public Action? OnNew { get; set; }
    [Parameter] public Action<TItem>? OnEdit { get; set; }
    [Parameter] public Func<TItem, Task>? OnDelete { get; set; }
    [Parameter] public Func<Task>? OnExport { get; set; }

    private IEnumerable<TItem> _selectedRows = [];

    private TItem? SelectedRow => _selectedRows.FirstOrDefault();

    private Dictionary<string, object> GetRowAttrs(RowData<TItem> row) => new()
    {
        ["onclick"] = EventCallback.Factory.Create(this, () =>
        {
            // Click same row again → deselect; otherwise select only this row
            _selectedRows = SelectedRow is not null &&
                            EqualityComparer<TItem>.Default.Equals(SelectedRow, row.Data)
                ? []
                : [row.Data];
            StateHasChanged();
        })
    };

    private string GetRowClass(TItem row, int index) =>
        SelectedRow is not null && EqualityComparer<TItem>.Default.Equals(SelectedRow, row) ? "row-selected" : "";

    private static Func<object?, object?, int>? GetDefaultSorter(ColumnType type) => type switch
    {
        ColumnType.Number or ColumnType.CurrencyCRC or ColumnType.CurrencyUSD or ColumnType.Percent
            => (a, b) =>
            {
                if (a is null && b is null) return 0;
                if (a is null) return -1;
                if (b is null) return 1;
                return Convert.ToDouble(a).CompareTo(Convert.ToDouble(b));
            },
        ColumnType.Date
            => (a, b) =>
            {
                if (a is null && b is null) return 0;
                if (a is null) return -1;
                if (b is null) return 1;
                return DateTime.Compare(Convert.ToDateTime(a), Convert.ToDateTime(b));
            },
        _ => null   // string default — AntBlazor handles null strings safely
    };
}
```

---

## ListToolbar.razor — Component Design

> **Label convention**: Agregar / Actualizar / Borrar / Exportar — NOT Nuevo/Editar/Eliminar.
> **Borrar uses plain ActionButton, not Popconfirm** — `ListToolbar` itself renders the confirmation `Modal` (`ListToolbar.razor:46-60`) and only invokes `OnDelete` once the user confirms. The page's `OnDelete` therefore owns the rest: CanBeDeleted check → RemoveAsync → remove from list. Do not add a second confirm there.
> **All button styles come from CSS classes** — see `doc/23-ui-conventions.md`. No inline `Style=""` inside ListToolbar.

```razor
@* Components/ListToolbar/ListToolbar.razor *@
@typeparam TItem where TItem : class

<div class="list-toolbar">

    @* Filter row — shown only when FilterContent is provided (omitted for Etiquetas) *@
    @if (FilterContent is not null)
    {
        <div class="list-toolbar-filter">
            @FilterContent
        </div>
    }

    @* One action row — every button gated on its own callback plus its access flag *@
    <div class="list-toolbar-row list-toolbar-crud">
        @if (OnNew.HasDelegate && CanCreate)      { <BtnAgregar    Loading="@Loading" Id="@GetId("add")" OnClick="OnNew" /> }
        @if (OnView.HasDelegate)                  { <BtnVer        Loading="@Loading" Id="@GetId("view")"   Disabled="@(SelectedRow is null)" OnClick="OnView" /> }
        @if (OnEdit.HasDelegate && CanEdit)       { <BtnActualizar Loading="@Loading" Id="@GetId("edit")"   Disabled="@(SelectedRow is null)" OnClick="OnEdit" /> }
        @* No Popconfirm — HandleDelete opens the Modal below, and OnDelete only runs after confirming *@
        @if (OnDelete is not null && CanDelete)   { <BtnBorrar     Loading="@Loading" Id="@GetId("delete")" Disabled="@(SelectedRow is null)" OnClick="HandleDelete" /> }
        @if (OnRefresh.HasDelegate)
        {
            <ActionButton CssClass="btn-refresh" Id="@GetId("refresh")" Loading="@Loading"
                          ImageSrc="@Images.Refresh" OnClick="OnRefresh">Refrescar</ActionButton>
        }

        @ExtraButtons   @* module button — e.g. Formulas on Materiales *@

        @if (OnExport is not null && CanExport)
        {
            <BtnExportar Disabled="@(!HasData)" Id="@GetId("export")"
                         Loading="@(LoadingExport || Loading)" OnClick="HandleExport" />
        }
    </div>
</div>

@* Confirmation lives in the toolbar, not the page *@
<Modal Title="Confirmar eliminación" @bind-Visible="_confirmVisible" Width="400"
       OnCancel="@(() => _confirmVisible = false)" Footer="@((RenderFragment?)null)">
    ...
</Modal>

@code {
    [Parameter] public TItem? SelectedRow { get; set; }
    [Parameter] public bool HasData { get; set; }               // ← disables Exportar when list is empty
    [Parameter] public Action? OnNew { get; set; }
    [Parameter] public Action? OnEdit { get; set; }
    [Parameter] public Func<TItem, Task>? OnDelete { get; set; } // receives selected item
    [Parameter] public Func<Task>? OnExport { get; set; }
    [Parameter] public bool LoadingExport { get; set; }
    [Parameter] public RenderFragment? ExtraButtons { get; set; }        // module button (Formulas on Materiales)
    [Parameter] public RenderFragment? FilterContent { get; set; }       // <TagFilter> or null (Etiquetas)

    private bool _loadingDelete;

    private async Task HandleDelete()
    {
        if (OnDelete is null || SelectedRow is null) return;
        _loadingDelete = true;
        try   { await OnDelete(SelectedRow); }
        finally { _loadingDelete = false; }
    }

    private async Task HandleExport()
    {
        if (OnExport is null) return;
        await OnExport();
    }
}
```

### CSS for 2-row toolbar

```css
/* ListToolbar.razor.css */
.list-toolbar { display: flex; flex-direction: column; gap: 8px; padding: 12px 16px; }
.list-toolbar-filter { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; }
.list-toolbar-row { display: flex; flex-wrap: wrap; gap: 8px; }
/* Buttons absent from the DOM entirely when their callback or access flag is not set */
```

The `flex-wrap: wrap` on each row means buttons reflow naturally on narrow screens — no media queries needed.

### Delete sequence — every page implements this pattern

```csharp
// Example: MaterialesPage.razor @code
private async Task HandleDelete(Material item)
{
    // Step 1: CanBeDeleted check
    if (!await _materialesService.CanBeDeletedAsync(item.Id))
    {
        await _modal.InfoAsync(new ConfirmOptions
        {
            Title = "No se puede eliminar",
            Content = "El material no se puede eliminar porque ha sido utilizado en una fórmula."
        });
        return;
    }
    // Step 2: User confirmation
    var confirmed = await _modal.ConfirmAsync(new ConfirmOptions
    {
        Title = "¿Eliminar material?",
        Content = "Esta acción no se puede deshacer."
    });
    if (!confirmed) return;
    // Step 3: Delete + UI update
    var ok = await _materialesService.RemoveAsync(item.Id);
    if (ok) _materials.Remove(item);
    else await _modal.ErrorAsync(new ConfirmOptions { Content = "Error al eliminar el registro." });
}
```

> Etiquetas de Busqueda `CanBeDeleted` check: verify the tag is not referenced by any Material/Product/Formula/Supplier before confirming.

### Formulas — two export buttons

```razor
<BaseTable ...>
    <ExtraButtons>
        <ActionButton CssClass="btn-export-detail" Icon="file-excel"
                      Loading="@_isExportingDetail"
                      OnClick="HandleExportDetail">
            Exportar Detalle
        </ActionButton>
    </ExtraButtons>
</BaseTable>
```

Both exports render in the single action row. The primary `OnExport` (summary) uses `.btn-export` (`#00A651`); the detail export uses `.btn-export-detail` (`#217346` Excel dark green) — both defined in `wwwroot/css/app.css`.

---

## Row Selection — Null / Deselect Behavior

| User action | Result |
|---|---|
| Click unselected row | Row selected; Edit + Delete enabled |
| Click already-selected row | Row deselected (`_selectedRow = null`); Edit + Delete disabled |
| CRUD operation completes | Selected row stays selected (page decides whether to clear it) |

---

## Footer Row

AntBlazor `<Table>` has no built-in summary/footer row. The footer is a `<div>` rendered below the table with matching column widths via CSS grid or flex.

**Usage — Formulas list (total GrossPrice + SalePrice):**
```csharp
new() { Title = "Precio Bruto", Property = f => f.GrossPrice, Type = ColumnType.CurrencyCRC,
        Align = ColumnAlign.Right, FooterValue = items => items.Sum(f => f.GrossPrice) },
new() { Title = "Precio Venta", Property = f => f.SalePrice,  Type = ColumnType.CurrencyCRC,
        Align = ColumnAlign.Right, FooterValue = items => items.Sum(f => f.SalePrice) },
```

When `ShowFooter="true"`, BaseTable renders the footer automatically using each column's `FooterValue` func. Columns without `FooterValue` render an empty cell.

**Visual output:**
```
┌──────────────┬──────────────┬──────────────┐
│ Fórmula Base │ ₡14,880.000  │ ₡17,856.000  │
│ Crema A      │  ₡8,200.000  │  ₡9,840.000  │
├──────────────┼──────────────┼──────────────┤  ← footer <div>
│              │ ₡23,080.000  │ ₡27,696.000  │
└──────────────┴──────────────┴──────────────┘
```

---

## Responsive Behavior

**Strategy: horizontal scroll + fixed left column.**

On mobile and tablet, the table scrolls horizontally. The primary identifier column (Nombre, ID, etc.) is pinned to the left so it stays visible at all viewport sizes. No card/stack mode — data tables work best as tables.

### Rules

- Every module with more than 4 columns sets `ScrollX` on `BaseTable`.
- The first meaningful column (name or ID) uses `Fixed = ColumnFixPlacement.Left`.
- Action/summary columns that should always be visible use `Fixed = ColumnFixPlacement.Right`.
- All fixed columns must have an explicit `Width` — AntBlazor requires it for correct pinning.

### Per-module ScrollX values

| Module | ScrollX | Fixed Left | Fixed Right |
|---|---|---|---|
| Search Tags | — (3 cols, fits) | — | — |
| Suppliers | `"900px"` | Nombre | — |
| Materials | `"1000px"` | Nombre | — |
| Formulas | `"1200px"` | Nombre | Precio Venta |
| Products | `"1200px"` | Nombre | Precio Venta |

### Example — Formulas list

```csharp
new() { Title = "Nombre",       Property = f => f.Name,      Type = ColumnType.Text,
        Fixed = ColumnFixPlacement.Left,  Width = "180px", Sortable = true },
new() { Title = "Presentación", Property = f => f.Amount,    Type = ColumnType.Number,   Width = "120px" },
new() { Title = "Ingreso",      Property = f => f.Revenue,   Type = ColumnType.Percent,  Width = "100px" },
new() { Title = "Precio Bruto", Property = f => f.GrossPrice,Type = ColumnType.CurrencyCRC, Width = "140px",
        Align = ColumnAlign.Right, FooterValue = items => items.Sum(f => f.GrossPrice) },
new() { Title = "Precio Venta", Property = f => f.SalePrice, Type = ColumnType.CurrencyCRC, Width = "140px",
        Fixed = ColumnFixPlacement.Right, Align = ColumnAlign.Right,
        FooterValue = items => items.Sum(f => f.SalePrice) },
```

```razor
<BaseTable TItem="Formula"
           Columns="_columns"
           Data="FormulasState.Items"
           ScrollX="1200px"
           ShowFooter="true"
           ... />
```

---

## Inline Row Actions — ActionColumn

For per-row actions that are not Edit/Delete (those live in the toolbar), use `<ActionColumn>` pinned to the right. Add it via the `RowActions` RenderFragment parameter on `BaseTable`:

```csharp
// BaseTable parameter
[Parameter] public RenderFragment<TItem>? RowActions { get; set; }
```

Rendered inside the table after all data columns:
```razor
@if (RowActions is not null)
{
    <ActionColumn Title="" Width="80px" Fixed="ColumnFixPlacement.Right">
        <CellRender Context="cell">
            @RowActions(cell.Row)
        </CellRender>
    </ActionColumn>
}
```

**Usage — Materials list "Ver fórmulas" per row:**
```razor
<BaseTable ...>
    <RowActions Context="material">
        <Button Size="@ButtonSize.Small" Icon="eye"
                OnClick="@(() => OpenFormulasModal(material))">
            Ver
        </Button>
    </RowActions>
</BaseTable>
```

This replaces the `ExtraButtons` toolbar slot for actions that apply to a specific row (not just the selected row).

| Pattern | Use when |
|---|---|
| `ExtraButtons` (toolbar) | Action applies to the selected row and requires confirmation first |
| `RowActions` (inline column) | Quick per-row action — visible on every row, no selection step needed |

---

## Sorting

Two rendering paths, both support click-to-sort:

| Column has | Renders as | Sort behavior |
|---|---|---|
| `Property` expression | `PropertyColumn` | Type-aware — decimal sorts as decimal, DateTime as DateTime |
| `GetValue` / `CustomCell` only | `TableColumn` | `GetDefaultSorter(ColumnType)` — numeric comparer for Number/Currency/Percent, DateTime comparer for Date, string default for Text |

`GetDefaultSorter` is a private helper on `BaseTable`. All comparers are null-safe — nulls sort last regardless of direction:
```csharp
private static Func<object?, object?, int>? GetDefaultSorter(ColumnType type) => type switch
{
    ColumnType.Number or ColumnType.CurrencyCRC or ColumnType.CurrencyUSD or ColumnType.Percent
        => (a, b) =>
        {
            if (a is null && b is null) return 0;
            if (a is null) return -1;
            if (b is null) return 1;
            return Convert.ToDouble(a).CompareTo(Convert.ToDouble(b));
        },
    ColumnType.Date
        => (a, b) =>
        {
            if (a is null && b is null) return 0;
            if (a is null) return -1;
            if (b is null) return 1;
            return DateTime.Compare(Convert.ToDateTime(a), Convert.ToDateTime(b));
        },
    _ => null   // string — AntBlazor handles null strings safely
};
```

### Custom sort per column

Set `SorterCompare` on any column to override the default. Always handle nulls:

```csharp
// Suppliers list — sort by contact count (computed int, not a direct property)
new() { Title = "Contactos", GetValue = s => s.Contacts.Count, Type = ColumnType.Number,
        Sortable = true,
        SorterCompare = (a, b) =>
        {
            if (a is null && b is null) return 0;
            if (a is null) return -1;
            if (b is null) return 1;
            return (int)a - (int)b;
        }},

// Formulas list — sort Ganancia as double (Revenue stored as 0–100, e.g. 10 = 10%)
new() { Title = "Ingreso", Property = f => f.Revenue, Type = ColumnType.Percent, Sortable = true,
        SorterCompare = (a, b) =>
        {
            if (a is null && b is null) return 0;
            if (a is null) return -1;
            if (b is null) return 1;
            return Convert.ToDouble(a).CompareTo(Convert.ToDouble(b));
        }},
```

When `SorterCompare` is `null` (most columns), `GetDefaultSorter(ColumnType)` is used automatically.

---

### Date columns — `Format` vs `FormatHelper`

For standard date display, `Column` has a built-in `Format` property. For `ColumnType.Date` columns using `TableColumn`, prefer:
```razor
<TableColumn ... Format="dd/MM/yyyy">
    <CellRender Context="cell">
        @(cell.FieldValue == default ? "—" : cell.FormattedValue)
    </CellRender>
</TableColumn>
```
`cell.FieldValue` is the raw typed value; `cell.FormattedValue` is the formatted string. This avoids a `FormatHelper` call for null-checking.

---

## File Structure

```
Filtec/Filtec.Admin/
├── Components/
│   ├── BaseTable/
│   │   ├── BaseTable.razor
│   │   ├── BaseTable.razor.css      ← scoped CSS (.base-table-container, .base-table-footer)
│   │   ├── BaseTableColumn.cs       ← column definition class
│   │   ├── ColumnType.cs            ← enum
│   │   ├── CurrencyCode.cs          ← enum
│   │   ├── TableSkeleton.razor      ← loading placeholder
│   │   └── FormSkeleton.razor       ← form loading placeholder
│   └── ListToolbar/
│       ├── ListToolbar.razor
│       └── ListToolbar.razor.css    ← scoped CSS (.list-toolbar, .list-toolbar-buttons, etc.)
└── Helpers/
    └── FormatHelper.cs              ← AsCRC, AsUSD, AsNumber, AsDate, Format(value, type)
```

---

## Button Colors

Button colors and variants are defined in `wwwroot/css/app.css` and used via `ActionButton CssClass`. See `doc/23-ui-conventions.md` for the full reference.

---

## TagFilter — Shared Filter Component

All list screens except Etiquetas de Busqueda show the tag search filter. Extract as a shared component.

```
┌──────────────────────────────────────────────────────────────────────────────────┐
│  Etiquetas de busqueda                                                           │
│  [Select — multi-tag picker                        ]  □ Búsqueda automática      │
│                                                       [🔍 Buscar]  (purple)      │
└──────────────────────────────────────────────────────────────────────────────────┘
```

```razor
@* Components/TagFilter/TagFilter.razor *@
<div class="tag-filter">
    <label class="tag-filter-label">Etiquetas de busqueda</label>
    <Select Mode="multiple"
            Placeholder="Filtrar por etiquetas..."
            DataSource="_allTags"
            LabelName="@nameof(SearchTag.Name)"
            ValueName="@nameof(SearchTag.Id)"
            @bind-Value="_selectedTagIds"
            OnSelectedItemsChanged="OnTagsChanged"
            Class="tag-filter-select" />
    <Checkbox @bind-Value="_autoSearch">Búsqueda automática</Checkbox>
    @if (!_autoSearch)
    {
        <ActionButton CssClass="btn-search" Icon="search" OnClick="Search">Buscar</ActionButton>
    }
</div>

@code {
    [Parameter, EditorRequired] public List<SearchTag> AllTags { get; set; } = [];
    [Parameter] public EventCallback<List<Guid>> OnSearch { get; set; }

    private List<Guid> _selectedTagIds = [];
    private bool _autoSearch = false;

    private async Task OnTagsChanged(IEnumerable<SearchTag> selected)
    {
        _selectedTagIds = selected.Select(t => t.Id).ToList();
        if (_autoSearch) await Search();
    }

    private async Task Search() => await OnSearch.InvokeAsync(_selectedTagIds);
}
```

**TagFilter.razor.css** — select width is layout, lives in scoped CSS:
```css
/* TagFilter.razor.css */
.tag-filter { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; }
.tag-filter-label { font-weight: 500; white-space: nowrap; }
```

```css
/* TagFilter.razor.css — dynamic width on the Select via ::deep */
::deep .tag-filter-select.ant-select { min-width: 280px; max-width: 420px; }
```

**Usage (Materiales, Productos, Formulas, Proveedores):**

```razor
<BaseTable ...>
    <FilterContent>
        <TagFilter AllTags="_allTags" OnSearch="LoadData" />
    </FilterContent>
</BaseTable>
```

**Etiquetas de Busqueda — no filter:**

```razor
<BaseTable ...
           OnExport="null" />   @* simply omit FilterContent — slot is optional *@
```

---

## FormatHelper — Additional Methods

Add to `Helpers/FormatHelper.cs`:

---

## Add / Edit Form — Modal Pattern

**All add/edit forms use `<Modal>`** — not `<Drawer>`. Any earlier doc that says "Drawer" should be read as "Modal".

### Basic pattern

> Buttons inside the modal (Agregar / Actualizar triggers on the list page) live inside `ListToolbar` — the page never renders them directly. The modal's OK button is the only button the page controls via `OkButtonProps`.

```razor
@* These buttons live in ListToolbar — NOT rendered directly by the page.
   The page passes OnNew / OnEdit callbacks to BaseTable, which passes them to ListToolbar. *@

@* The modal — controlled by _visible *@
<Modal Title="@(_editingItem is null ? "Agregar Material" : "Actualizar Material")"
       @bind-Visible="_visible"
       OnOk="Save"
       OnCancel="Cancel"
       OkText="@(_editingItem is null ? "Salvar" : "Actualizar")"
       CancelText="Cancelar"
       Width="600">
    <Form Model="_model" @ref="_form" Layout="@FormLayout.Vertical">
        <FormItem Label="Nombre" Required>
            <Input @bind-Value="_model.Name" />
        </FormItem>
        @* ... more fields *@
    </Form>
</Modal>

@code {
    private bool    _visible     = false;
    private Model?  _editingItem = null;
    private Model   _model       = new();
    private Form<Model>? _form;

    private void OpenModal(Model? item)
    {
        _editingItem = item;
        _model       = item is null ? new Model() : item.Clone();
        _visible     = true;
    }

    private async Task Save()
    {
        if (!_form!.Validate()) return;

        if (_editingItem is null)
        {
            await _service.AddAsync(_model);
            _items.Add(_model);

            // Add mode: reset and stay open (decision #5)
            _model = new Model();
            _form.Reset();
            // _visible stays true
        }
        else
        {
            await _service.UpdateAsync(_model);
            var idx = _items.IndexOf(_editingItem);
            if (idx >= 0) _items[idx] = _model;

            // Edit mode: close
            _visible = false;
        }
    }

    private void Cancel() => _visible = false;
}
```

### Title and OK button — Add vs Edit mode

| Mode | Modal Title | OK button |
|---|---|---|
| Add (`_editingItem is null`) | `"Agregar {Entity}"` | `"Salvar"` (blue) |
| Edit | `"Actualizar {Entity}"` | `"Actualizar"` (orange — AntBlazor OkButtonProps) |

```razor
OkButtonProps="@(new ButtonProps {
    ClassName = _editingItem is null ? "btn-action btn-add" : "btn-action btn-edit"
})"
```

### Modal widths — per form complexity

| Form | Width | Reason |
|---|---|---|
| SearchTag | `400` | Single field |
| VolumeDiscount | `480` | 3 fields + auto-step |
| Material | `560` | Several fields, no tabs |
| Supplier | `640` | Several fields + contacts sub-grid |
| Producto | `760` | 3 tabs (Descuento, Proveedores, Etiquetas) |
| Formula | `860` | 3 tabs + ingredient grid + price preview |

### Forms with tabs — `<Tabs>` inside Modal body

```razor
<Modal Title="Agregar Fórmula" @bind-Visible="_visible" Width="860" ...>
    @* Fields above tabs — always visible *@
    <Form Model="_model" @ref="_form" Layout="@FormLayout.Vertical">
        <FormItem Label="Nombre" Required>
            <Input @bind-Value="_model.Name" />
        </FormItem>
        @* Revenue, Tax, Amount ... *@

        @* Tabs for sub-components *@
        <Tabs>
            <TabPane Tab="Artículos">
                <IngredientTable @ref="_ingredientTable" Formula="_model" />
            </TabPane>
            <TabPane Tab="Descuento por volumen">
                <DiscountTable @ref="_discountTable" Product="_model"
                               OnChange="RecalculatePrices" />
            </TabPane>
            <TabPane Tab="Etiquetas de busqueda">
                <TagSelector AllTags="_allTags"
                             @bind-SelectedIds="_selectedTagIds"
                             @bind-NewNames="_newTagNames" />
            </TabPane>
        </Tabs>

        @* Price preview — always visible at bottom, not in a tab *@
        <PriceDisplay GrossPrice="_model.GrossPrice"
                      SalePrice="_model.SalePrice"
                      UnitPrice="_model.UnitPrice" />
    </Form>
</Modal>
```

### Error display inside modal

When save fails, show `<Alert>` at the top of the modal body — never a toast for form errors:

```razor
<Modal ...>
    @if (_saveError is not null)
    {
        <Alert Type="@AlertType.Error"
               Message="@_saveError"
               Closable
               OnClose="@(() => _saveError = null)"
               Style="margin-bottom: 16px;" />
    }
    <Form ...>
        @* fields *@
    </Form>
</Modal>
```

---

## Confirmed Design Decisions

### #3 — No inline row editing (all sub-grids)

Rows in **every grid** — list pages and embedded sub-grids (ingredients, discounts, supplier links) — are **display-only**. A row click selects it; it does not open an inline editor.

All editing goes through the dialog pattern:
- Click row to select
- Click **Actualizar** in the toolbar → opens the corresponding modal/drawer
- Save in modal → row updates in the grid

This applies universally: ingredient grid in Formula, discount grid in Formula/Producto, supplier list in Producto, contact list in Supplier.

> Never use `<Table>` with inline `<Input>` or editable cells. The dialog pattern is the only editing pattern.

---

### #4 — Tab structure for form modals

Both Formula and Producto use `<Tabs>` inside their `<Modal>`. Confirmed from Designer.cs source:

**Formula modal — 3 tabs:**

| Tab | Content | Component |
|---|---|---|
| Artículos | Ingredient grid + add buttons | `<IngredientTable>` |
| Descuento por volumen | Discount tier grid | `<DiscountTable>` |
| Etiquetas de busqueda | Tag chip selector | `<TagSelector>` |

**Producto modal — 3 tabs:**

| Tab | Content | Component |
|---|---|---|
| Descuento por volumen | Discount tier grid | `<DiscountTable>` |
| Proveedores | Linked supplier grid + picker | `<SupplierLinker>` |
| Etiquetas de busqueda | Tag chip selector | `<TagSelector>` |

Material and Supplier modals have no tabs — tag selector and contacts appear directly on the modal body.

AntBlazor tab markup:

```razor
<Tabs>
    <TabPane Tab="Artículos">
        <IngredientTable ... />
    </TabPane>
    <TabPane Tab="Descuento por volumen">
        <DiscountTable ... />
    </TabPane>
    <TabPane Tab="Etiquetas de busqueda">
        <TagSelector ... />
    </TabPane>
</Tabs>
```

---

### #5 — "Add Another" = reset and stay open

After a successful **Add** (not Edit), the modal stays open with all fields reset to defaults. No "¿Agregar otro?" Yes/No dialog.

**Pattern — modal (VolumeDiscount, Ingredient, SearchTag):**

```csharp
private async Task SaveDiscount()
{
    if (!_form.Validate()) return;

    _discounts.Add(BuildModel());
    await OnChange.InvokeAsync();

    // Stay open — reset fields for next entry
    _model = new DiscountItem();
    _form.Reset();
    // Do NOT set _showModal = false
}
```

**Pattern — modal (Material, Producto, Formula, Supplier):**

```csharp
private async Task Save()
{
    if (!_form.Validate()) return;

    if (_editingItem is null)
    {
        await _service.AddAsync(_model);
        _items.Add(_model);

        // Add mode: reset and stay open
        _model = new Material();
        _form.Reset();
        // _visible stays true — modal stays open
    }
    else
    {
        await _service.UpdateAsync(_model);
        // Edit mode: close modal
        _visible = false;
    }
}
```

**Edit mode always closes** — only Add mode stays open.

**Fields reset to their defaults** on Add Another:

| Form | Fields reset | Fields NOT reset |
|---|---|---|
| Material | Name, Price, Description, Tags | — (all reset) |
| Producto | Name, Price, Tags, Suppliers | — (all reset) |
| Formula | Name, Revenue=10%, Tax=1, Ingredients, Discounts, Tags | — (all reset) |
| Supplier | Name, Description, Contacts, Tags, Hours | DaysOfWeek (kept) |
| Ingredient | Material selector, Amount, Unit | — (all reset) |
| VolumeDiscount | See Incrementar logic in doc/13 | auto-step values |
| SearchTag | Name | — |

---

```csharp
// Amount + unit symbol combined — used by Materiales and Productos Cantidad column
public static string FormatAmount(IProduct item)
{
    var symbol = item.UnitSymbol;   // key like "kg" — resolved to display name separately if needed
    return $"{item.Amount.ToString("N3", CRC)} {symbol}";
}

// DaysOfWeek CSV → "3 dias" — used by Proveedores Dias column
public static string FormatDays(string? daysOfWeek)
{
    if (string.IsNullOrEmpty(daysOfWeek)) return "—";
    var count = daysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries).Length;
    return $"{count} dia{(count > 1 ? "s" : "")}";
}

// DaysOfWeek CSV → expanded names — used as tooltip on Proveedores Dias column
public static string ExpandDays(string? daysOfWeek)
{
    if (string.IsNullOrEmpty(daysOfWeek)) return "—";
    return string.Join(", ", daysOfWeek.Split(',')
        .Select(d => CultureInfo.CurrentCulture.DateTimeFormat
            .GetDayName(Enum.Parse<DayOfWeek>(d))));
}

// TimeSpan → "HH:mm" — used by Proveedores De/Hasta columns
public static string AsTime(TimeSpan ts)
    => ts == default ? "—" : ts.ToString(@"hh\:mm");

// Revenue as percentage string — used by Formulas Ganancia column (when IsProfitPercentage)
public static string AsPercentage(double value)
    => $"{value:F2}%";
```
