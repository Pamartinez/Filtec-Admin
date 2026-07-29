# UI Conventions — Components, Buttons, and CSS

## Rules (non-negotiable)

1. **No inline `style="..."` in any page or component markup** — all styles live in CSS files
2. **Each component has its own `.razor.css`** — scoped to that component via Blazor CSS isolation
3. **Each page has its own `.razor.css`** — layout only (padding, flex direction, scroll height)
4. **All button visual styles live in `wwwroot/css/app.css`** — one place to change a color globally
5. **All grid visual styles live in `BaseTable.razor.css`** — one place to change header/row/hover styles

---

## `ActionButton` Component

Every toolbar button in every list page uses `<ActionButton>`. Never use a raw AntBlazor `<Button>` in a toolbar.

### `Components/ActionButton.razor`

```razor
<button class="btn-action @CssClass"
        disabled="@Disabled"
        @onclick="OnClick"
        type="button">
    @if (!string.IsNullOrEmpty(Icon))
    {
        <Icon Type="@Icon" Theme="outline" />
    }
    @ChildContent
</button>

@code {
    [Parameter] public string           CssClass      { get; set; } = "";
    [Parameter] public string?          Icon          { get; set; }
    [Parameter] public bool             Disabled      { get; set; }
    [Parameter] public bool             Loading       { get; set; }
    [Parameter] public EventCallback    OnClick       { get; set; }
    [Parameter] public RenderFragment?  ChildContent  { get; set; }
}
```

### `Components/ActionButton.razor.css`

```css
/* Loading state */
.btn-action.loading {
    opacity: 0.7;
    pointer-events: none;
}
```

---

## Button CSS — `wwwroot/css/app.css`

```css
/* ── Base ── */
.btn-action {
    display:        inline-flex;
    align-items:    center;
    gap:            6px;
    font-size:      14px;
    font-weight:    500;
    border:         none;
    border-radius:  4px;
    padding:        5px 14px;
    height:         32px;
    cursor:         pointer;
    transition:     opacity 0.2s, filter 0.2s;
    white-space:    nowrap;
}

.btn-action:hover:not(:disabled) {
    filter: brightness(1.1);
}

.btn-action:disabled {
    opacity:        0.45;
    cursor:         not-allowed;
}

/* ── Variants ── */
.btn-add    { background-color: #00AEEF; color: #fff; }
.btn-edit   { background-color: #F7941D; color: #fff; }
.btn-delete { background-color: #F15A24; color: #fff; }
.btn-export { background-color: #00A651; color: #fff; }
.btn-export-detail { background-color: #217346; color: #fff; }  /* Formulas detail export */
.btn-union  { background-color: #006837; color: #fff; }         /* Materiales → Fórmulas */
.btn-search { background-color: #6A5ACD; color: #fff; }
```

### Variant reference

| Class | Color | Label | Icon | Used in |
|---|---|---|---|---|
| `btn-add` | `#00AEEF` cyan | Agregar | `plus` | All 5 modules |
| `btn-edit` | `#F7941D` orange | Actualizar | `edit` | All 5 modules |
| `btn-delete` | `#F15A24` red | Borrar | `delete` | All 5 modules |
| `btn-export` | `#00A651` green | Exportar | `file-excel` | Materiales, Formulas, Productos |
| `btn-export-detail` | `#217346` dark green | Exportar Detalle | `file-excel` | Formulas only |
| `btn-union` | `#006837` dark green | Fórmulas | `link` | Materiales only |
| `btn-search` | `#6A5ACD` purple | Buscar | `search` | All modules with tag filter |

### Usage in any page

```razor
<ActionButton CssClass="btn-add"    Icon="plus"       OnClick="OpenAdd">Agregar</ActionButton>
<ActionButton CssClass="btn-edit"   Icon="edit"       OnClick="OpenEdit"       Disabled="_selected is null">Actualizar</ActionButton>
<ActionButton CssClass="btn-delete" Icon="delete"     OnClick="DeleteSelected" Disabled="_selected is null">Borrar</ActionButton>
<ActionButton CssClass="btn-export" Icon="file-excel" OnClick="Exportar">Exportar</ActionButton>
```

---

## Grid CSS — `BaseTable.razor.css`

All visual styles for the grid (header color, row hover, selected row, borders) live here.

```css
/* Wrapper */
.base-table-wrapper {
    width:      100%;
    overflow-x: auto;
}

/* Header */
::deep .ant-table-thead > tr > th {
    background-color: #e8e8e8;
    color:            #262626;
    font-weight:      600;
    white-space:      nowrap;
}

/* Body rows */
::deep .ant-table-tbody > tr > td {
    vertical-align: middle;
    white-space:    nowrap;
}

/* Hover */
::deep .ant-table-tbody > tr:hover > td {
    background-color: #f0edff;
    cursor:           pointer;
}

/* Selected */
::deep .ant-table-tbody > tr.row-selected > td {
    background-color: #d9d0ff;
}

/* Footer row */
.base-table-footer {
    display:          flex;
    border-top:       2px solid #d9d9d9;
    background-color: #fafafa;
    font-weight:      600;
    padding:          8px 0;
}

.base-table-footer-cell {
    padding: 0 16px;
}
```

---

## Page CSS — layout only

Each page's `.razor.css` handles **layout only** — how the toolbar, filter row, table area, and summary row are positioned. No colors, no font styles, no button appearances.

### Pattern (all list pages share this structure)

```css
/* PageName.razor.css */

.page-wrapper {
    display:        flex;
    flex-direction: column;
    height:         100%;
    padding:        16px;
    gap:            8px;
}

.filter-row {
    display:     flex;
    align-items: center;
    gap:         12px;
    flex-wrap:   wrap;
}

.toolbar-row {
    display:  flex;
    gap:      8px;
    flex-wrap: wrap;
}

.table-area {
    flex:     1;
    overflow: hidden;
    min-height: 0;     /* required for flex children to scroll */
}
```

### Per-page variations

**EtiquetasList** — no filter row:
```css
/* EtiquetasList.razor.css */
/* same as base pattern — filter-row not rendered so no extra rules needed */
```

**FormulasList** — two export buttons, needs a bit more toolbar room:
```css
/* FormulasList.razor.css */
.toolbar-row { flex-wrap: wrap; }   /* allows export buttons to wrap on narrow screens */
```

**ProductosList / FormulasList** — summary row below table:
```css
/* shared via BaseTable.razor.css .base-table-footer — no extra page CSS needed */
```

---

## File Structure

```
Filtec/Filtec.Admin/
├── wwwroot/
│   └── css/
│       └── app.css                      ← btn-action base + all variants
│
├── Components/
│   ├── ActionButton.razor               ← shared toolbar button (used by ListToolbar)
│   ├── ActionButton.razor.css           ← loading state only
│   │
│   ├── BaseTable/
│   │   ├── BaseTable.razor              ← owns ListToolbar internally
│   │   ├── BaseTable.razor.css          ← ALL grid visual styles
│   │   ├── BaseTableColumn.cs
│   │   ├── ColumnType.cs
│   │   └── CurrencyCode.cs
│   │
│   ├── ListToolbar/
│   │   ├── ListToolbar.razor            ← uses <ActionButton> — no inline styles
│   │   └── ListToolbar.razor.css        ← flex layout for 2-row toolbar only
│   │
│   ├── TagFilter/
│   │   ├── TagFilter.razor
│   │   └── TagFilter.razor.css          ← filter layout only
│   │
│   ├── SearchTagModal/
│   │   ├── SearchTagModal.razor
│   │   └── SearchTagModal.razor.css
│   │
│   ├── SupplierModal/
│   │   ├── SupplierModal.razor
│   │   └── SupplierModal.razor.css
│   │
│   ├── MaterialModal/
│   │   ├── MaterialModal.razor
│   │   └── MaterialModal.razor.css
│   │
│   ├── FormulaModal/
│   │   ├── FormulaModal.razor
│   │   └── FormulaModal.razor.css
│   │
│   └── ProductoModal/
│       ├── ProductoModal.razor
│       └── ProductoModal.razor.css
│
└── Pages/
    ├── EtiquetasList.razor
    ├── EtiquetasList.razor.css          ← layout only
    ├── ProveedoresList.razor
    ├── ProveedoresList.razor.css        ← layout only
    ├── MaterialesList.razor
    ├── MaterialesList.razor.css         ← layout only
    ├── FormulasList.razor
    ├── FormulasList.razor.css           ← layout only
    ├── ProductosList.razor
    └── ProductosList.razor.css          ← layout only
```

---

## Button ownership — where buttons live

**Pages never render toolbar buttons directly.** The hierarchy is:

```
Page (e.g. MaterialesList.razor)
  └── <BaseTable OnNew="..." OnEdit="..." OnDelete="..." OnExport="...">
        └── <ListToolbar>  ← owns ALL toolbar buttons
              ├── <ActionButton CssClass="btn-add">Agregar</ActionButton>
              ├── <ActionButton CssClass="btn-edit" Disabled="...">Actualizar</ActionButton>
              ├── <ActionButton CssClass="btn-delete" Disabled="...">Borrar</ActionButton>
              └── <ActionButton CssClass="btn-export">Exportar</ActionButton>
```

The page passes **callbacks** (`OnNew`, `OnEdit`, `OnDelete`, `OnExport`) and optional **RenderFragment slots** (`ExtraButtons`, `ExtraExportButtons`, `FilterContent`) to `BaseTable`. `BaseTable` forwards them to `ListToolbar`. `ListToolbar` renders `<ActionButton>` elements.

**Rule:** If you find yourself writing `<ActionButton>` or `<Button>` directly in a page's markup outside a RenderFragment slot, that's wrong — the button belongs in `ListToolbar` via a callback or a slot.

**Exception — ExtraButtons slot:** Per-module buttons (e.g. the "Fórmulas" button on Materiales) are passed as a `RenderFragment` into `BaseTable` and rendered inside `ListToolbar`'s Row 2:

```razor
<BaseTable ...>
    <ExtraButtons>
        <ActionButton CssClass="btn-union" Icon="link"
                      Disabled="@(_selected is null)"
                      OnClick="OpenUnionModal">Fórmulas</ActionButton>
    </ExtraButtons>
</BaseTable>
```

---

## What goes where — quick reference

| Style type | File |
|---|---|
| Button colors and base shape | `wwwroot/css/app.css` |
| Grid header, rows, hover, selection | `BaseTable.razor.css` |
| Page layout (flex, padding, gaps) | `PageName.razor.css` |
| Component-internal layout | `ComponentName.razor.css` |
| **Inline `style="..."` in markup** | **Never** |
