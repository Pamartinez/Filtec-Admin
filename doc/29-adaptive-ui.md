# Adaptive UI — Requirements & QA

## Scope

Filtec.Admin is designed for the desktop and must also be fully usable on phones and tablets, held either way. No layout may **break** between 360px and 1920px+.

---

## Target Viewport Range

| Target | Size | Notes |
|---|---|---|
| Phone | width ≤ 767px, or height ≤ 500px | Compact rules below. Smallest tested: 360×740. |
| Tablet | 768px – 1199px | Desktop layout; ☰ menu below 1024px. |
| Desktop | 1280px+ | 1440px is the design target. |

---

## Phones and tablets

Phone rules use `@media (max-width: 767px), (max-height: 500px)`, so a phone held sideways counts. Global rules live in `wwwroot/app.css`, the rest in each component's `.razor.css`.

| Area | Rule |
|---|---|
| Menu | Below 1024px, ☰ opens a side panel. Only the current page's group starts open. Entries are written once in `MainLayout.NavEntries`. |
| Header | Phone: Exportar shows its icon only; the user name is hidden. |
| Buttons | Phone: 40px high, smaller text and icon, wrapping. |
| Short screens | The page scrolls, and tables take a full screen's height. |
| Tables | Swipe sideways. Catálogo (Blazor, React, Vue) pins only Nombre on phones. |
| Popups | Phone: nearly full screen, fields in one or two columns, no sideways scroll, tabs wrap. |
| Touch | Text fields are 16px, so iPhone does not zoom on focus. |
| Pickers | Short screens: the calendar is pinned to the top; the sideways clock sits beside the time, its face kept at 256px for hit-testing. |

The React and Vue header width overrides apply only with a mouse on a wide screen: they compensate for a scrollbar gutter that touch screens do not have.

The React and Vue stylesheets load on every page and share class names with the Blazor tables, so select their table rules with `rc-` / `vc-` classes. Unpin a column with `position: relative`, never `static`: a static header cell lets the sort click area cover the rows.

iPhone and iPad send no click for a tap on an element without its own handler, and Blazor listens only at the document. `wwwroot/js/touch.js` gives the touched top-level element one, which covers rows, sort headers, menus and popups.

---

## App Shell — Full-Height Layout

The app must fill the full browser viewport with no page-level scroll. Content scroll happens **inside** each list's table area.

```css
/* MainLayout.razor.css */
html, body {
    height: 100%;
    margin: 0;
    overflow: hidden;  /* no body scroll */
}

.layout-root {
    display:        flex;
    flex-direction: column;
    height:         100vh;
}

.tab-content-area {
    flex: 1;
    overflow: hidden;   /* table scroll happens inside, not here */
    min-height: 0;      /* required for flex children to scroll */
}
```

Each list page uses the standard `.page-wrapper` pattern from `doc/23-ui-conventions.md`.

---

## Table Scroll Strategy

### Vertical scroll

Each BaseTable receives `ScrollY="calc(100vh - {N}px)"` where `N` accounts for the header strip, tab bar, toolbar, and filter row.

| Component | Estimated offset `N` |
|---|---|
| EtiquetasList (no filter) | 180px |
| ProveedoresList (with filter) | 220px |
| MaterialesList (with filter + extra button) | 230px |
| FormulasList (with filter + 2 export buttons) | 240px |
| ProductosList (with filter) | 220px |

Adjust per real browser after Phase 1 is running.

### Horizontal scroll

Tables with many columns use `ScrollX` and `Fixed` columns to keep identity columns visible while the user scrolls right.

| List | `ScrollX` | Fixed columns |
|---|---|---|
| EtiquetasList | none needed | — |
| ProveedoresList | `"900px"` | Nombre (left) |
| MaterialesList | `"1000px"` | Nombre (left) |
| FormulasList | `"1200px"` | Nombre (left, 180px), Precio Venta (right) |
| ProductosList | `"1200px"` | Nombre (left), Precio Venta (right) |

**QA rule:** at 1280px viewport with the browser's scrollbar visible (~15px), a `ScrollX="1200px"` table **must** show a horizontal scrollbar and the fixed columns must stay in place while scrolling.

---

## Toolbar Button Wrapping

The toolbar has two rows:
- **Row 1** — Agregar / Actualizar / Borrar (always 3 buttons)
- **Row 2** — Export buttons + module-specific extras

Both rows use `flex-wrap: wrap` so buttons wrap rather than overflow. At 1280px the three CRUD buttons must fit on one line. Export buttons may wrap to a second line if needed.

```css
/* ListToolbar.razor.css */
.toolbar-row {
    display:    flex;
    gap:        8px;
    flex-wrap:  wrap;
    align-items: center;
}
```

**QA rule:** resize browser from 1920px down to 1280px — buttons must never overflow the toolbar container or get clipped. They may wrap to the next line.

---

## Modal Sizing

Modals are sized in px per component. Each modal also needs a `max-width` guard so it doesn't overflow on smaller viewports.

```css
/* In wwwroot/css/app.css — applies to all modals */
::deep .ant-modal {
    max-width: 95vw;
}
```

| Modal | `Width` | Notes |
|---|---|---|
| SearchTagModal | 400 | Narrow — single field |
| ContactModal | 440 | — |
| SupplierModal | 640 | Two tabs (Contactos + Etiquetas) |
| MaterialModal | 560 | Two tabs (Proveedores + Etiquetas) |
| FormulaModal | 860 | Three tabs — widest modal |
| IngredientModal | 560 | — |
| ProductoModal | 760 | Three tabs |
| DiscountModal | 480 | — |
| UnionListModal | 520 | Formula button list |

**QA rule:** open each modal at 1280px viewport — must not overflow or clip off-screen. The `max-width: 95vw` guard handles it.

---

## Form Layout Inside Modals

Use AntBlazor's `<Row>` / `<Col>` grid for side-by-side fields in wider modals. Never use `<table>` or inline `style="width:..."` for form layout.

### Pattern — two columns

```razor
<Row Gutter="16">
    <Col Span="12">
        <FormItem Label="Nombre" Required>
            <Input @bind-Value="_model.Name" />
        </FormItem>
    </Col>
    <Col Span="12">
        <FormItem Label="Descripción">
            <Input @bind-Value="_model.Description" />
        </FormItem>
    </Col>
</Row>
```

### Pattern — single full-width field

```razor
<Row>
    <Col Span="24">
        <FormItem Label="Descripción">
            <TextArea @bind-Value="_model.Description" Rows="3" />
        </FormItem>
    </Col>
</Row>
```

### When to use 2 columns

| Modal width | Suggested column layout |
|---|---|
| ≤ 480px wide modal | Single column (Span="24") throughout |
| 560px+ | 2 columns where fields are short (Nombre + Tipo, Cantidad + Precio) |
| 760px+ | 2 or 3 columns for compact groups; always single column for TextArea |

---

## CSS Isolation Rules

These rules are already in `doc/23-ui-conventions.md` but are repeated here as a QA gate.

1. **No inline `style="..."` in markup** — absolute rule, no exceptions.
2. **Each component has its own `.razor.css`** — layout and component-internal spacing only.
3. **Each page has its own `.razor.css`** — layout only (flex structure, padding, scroll area).
4. **`::deep` for AntBlazor internals** — all AntBlazor component overrides (`.ant-table-*`, `.ant-modal-*`, `.ant-select-*`) use `::deep` in the component's `.razor.css`, never in `app.css`.
5. **Global `app.css` only for** — AntBlazor CSS variable overrides, `.btn-action` + variants, `::deep .ant-modal { max-width }` guard.

### Detecting violations

Before each ⏸ User QA checkpoint, run a search for inline styles:

```
Grep pattern: style="
Include:      *.razor
Exclude:      (should return 0 results)
```

If any results: fix before proceeding to User QA.

---

## HTML Quality Rules

1. **Semantic elements** — use `<nav>`, `<header>`, `<section>`, `<main>` where appropriate in the app shell. Inside components, `<div>` is fine.
2. **No deprecated attributes** — no `align=`, `border=`, `cellpadding=`, `valign=` etc.
3. **Alt text** — not applicable for icon-only buttons (icons are decorative). For any non-decorative `<img>`, always add `alt`.
4. **ARIA** — AntBlazor handles ARIA for its own components. Do not add `role=` to wrapper `<div>` elements unless the element has a semantic role.
5. **No `<table>` for layout** — layout is always flex/grid via CSS. `<Table>` is only used for data (AntBlazor `<Table TItem>`, ingredient grids, contact grids).

---

## Per-Component QA Checklist

Use this checklist for every ⏸ User QA checkpoint. Check each item at **1280px** and **1440px** viewport widths.

### Every list page

- [ ] Toolbar Row 1 (Agregar/Actualizar/Borrar) fits on one line at 1280px
- [ ] Toolbar Row 2 (Export buttons) wraps gracefully if needed — no overflow
- [ ] Filter row (TagFilter) does not overflow or overlap toolbar
- [ ] Table fills remaining height — no blank gap below table, no body scroll
- [ ] Table horizontal scroll works — scrollbar visible; fixed columns stay pinned
- [ ] Header columns are readable — `white-space: nowrap` ensures no broken headers
- [ ] No inline `style="..."` in rendered HTML (inspect with browser DevTools)
- [ ] No console errors or Blazor circuit errors

### Every modal

- [ ] Modal does not overflow viewport at 1280px (max-width: 95vw working)
- [ ] OK / Cancel buttons are visible without scrolling (if body is short)
- [ ] Modal body scrolls vertically if content is taller than viewport
- [ ] Form fields do not overflow modal width
- [ ] Tab bar (if present) is fully visible — no clipped tab labels
- [ ] No inline `style="..."` in rendered HTML

### TagFilter

- [ ] Select dropdown opens downward (not cut off by viewport bottom)
- [ ] Multiple-select chips wrap — do not cause the filter row to grow beyond one line at 1440px (max 3-4 chips before scrolling)
- [ ] Buscar button aligns with the Select on the same row

### DiscountTable (embedded grid)

- [ ] Fits inside modal body without horizontal scroll
- [ ] Toolbar (Add/Edit/Delete) fits on one line inside the modal

---

## Visual Audit — Taking Adaptive Screenshots with agent-browser

Use `agent-browser` to capture screenshots at multiple viewport sizes for adaptive QA. Save them to `qa-screenshots/adaptive/{resolution}/`.

### Viewport Setup

Use `agent-browser set viewport <width> <height>` — this is equivalent to Chrome DevTools **"Dimensions: Responsive"** mode. It sets the CSS viewport to the given size without enabling full device emulation (no touch, no deviceScaleFactor change). This matches exactly what you see when you manually type 375×812 in Chrome's Responsive toolbar.

> For phones and tablets also turn on touch and the device pixel ratio: touch changes input sizes and table headers.

### Target Resolutions

| Folder | Viewport | Chrome equivalent |
|---|---|---|
| `1280x800/` | `set viewport 1280 800` | Laptop — minimum supported |
| `1440x900/` | `set viewport 1440 900` | Standard widescreen laptop |
| `1920x1080/` | `set viewport 1920 1080` | Full HD monitor |
| `3840x2160/` | `set viewport 3840 2160` | 4K monitor |

### Screenshot Script Pattern

```
agent-browser session start
agent-browser set viewport 1280 800
agent-browser navigate http://localhost:7000
# click each tab → agent-browser screenshot qa-screenshots/adaptive/1280x800/materiales.png
# open modal → screenshot
agent-browser set viewport 1920 1080
# repeat for each tab + modal
agent-browser session stop
```

### What to Capture Per Resolution

For each viewport, capture **every list page and every modal** in the app:

#### List pages (5 files)
| File | How to reach |
|---|---|
| `materiales.png` | Materiales tab |
| `productos.png` | Productos tab |
| `formulas.png` | Fórmulas tab |
| `proveedores.png` | Proveedores tab |
| `searchtags.png` | Search Tags tab |

#### Modals (6 files)
| File | How to reach |
|---|---|
| `modal_agregar_material.png` | Materiales → Agregar |
| `modal_agregar_producto.png` | Productos → Agregar |
| `modal_agregar_formula.png` | Fórmulas → Agregar |
| `modal_ingrediente.png` | Fórmulas → Agregar → Agregar Ingrediente |
| `modal_agregar_proveedor.png` | Proveedores → Agregar |
| `modal_agregar_searchtag.png` | Search Tags → Agregar |

**Total: 11 files per resolution × 4 resolutions = 44 files**

Close each modal before opening the next. For phones and tablets use a browser profile with touch (see the next section).

Naming: `{resolution}/{name}.png`  
Example: `1920x1080/materiales.png`, `1920x1080/modal_agregar_material.png`

### QA Rule

Screenshots taken with `set viewport` must match what Chrome DevTools "Responsive" mode shows at the same dimensions. If they don't match, check that the viewport was set **before** navigating to the page.

---

## Adaptive UI — Phase-by-Phase QA Gates

These are **in addition** to the functional QA items in each phase of `doc/archive/00-progress.md`.

### Phase 1 (App Shell)
- [ ] Full-height layout — no body scrollbar at 1280px
- [ ] Tab strip visible, labels not truncated at 1280px
- [ ] Tabs are keyboard-navigable (Tab key + Enter)

### Phase 2 (Shared Components)
- [ ] BaseTable mock: horizontal scroll visible when `ScrollX` exceeds viewport
- [ ] Fixed columns stay pinned while scrolling horizontally
- [ ] Footer row aligns with table columns at every viewport width
- [ ] ActionButton icons render without gaps or overflow

### Phases 3–7 (Per Module)
- Each list page: 3 items from "Every list page" checklist above (toolbar + table scroll + no inline styles)
- Each modal: 3 items from "Every modal" checklist above (no overflow + body scroll + no inline styles)

### Phase 9 (Final QA)
- All items in "Every list page" and "Every modal" checklists for all 5 modules
- Resize test: drag browser from 1920px → 1280px with each page open — nothing breaks
- Toolbar wrapping test: confirm no button ever clips or overflows at 1280px
- Modal overflow test: open every modal at 1280px — none exceed viewport
