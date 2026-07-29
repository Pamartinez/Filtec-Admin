# Phase 7 — Productos Module QA Plan

> **Status:** In progress — awaiting browser QA sign-off  
> **Branch:** `feature/web-migration`  
> **App URL:** Run `dotnet run --project Filtec/Filtec.Admin` → navigate to `https://localhost:<port>` → click the **Productos** tab

---

## Failure Report

> Fill this section during testing. One row per failure. Tell me "fix failures" and I will work through this list top to bottom.  
> **Severity:** `HIGH` = blocks the flow · `MED` = wrong data/display · `LOW` = cosmetic

| # | TC | Step | What Failed | Expected | Actual | Severity | Status |
|---|----|----|-------------|----------|--------|----------|--------|
| 1 | — | — | — | — | — | — | — |

> **How to report a failure:** Replace a `—` row with the real data, e.g.:  
> `| 1 | TC-06 | Step 3 | Ganancia shows 1800% in edit mode | 18% | 1800% | HIGH | Open |`

---

## How to Use This Document

| Goal | What to do |
|------|-----------|
| Run full QA | Reset all `[x]` → `[ ]` in the Sign-Off Checklist, then work through TC-01 to TC-17 |
| Run one area | Reference the TC number (e.g. "run TC-09 — Discount Table only") |
| Report a failure | Add a row to the Failure Report table above with TC, step, expected, actual |
| Ask me to fix | Say "fix failures" — I will read the table and fix each item |
| Re-test after fix | Reset only the affected TC checkboxes and re-run that section |

---

## Quick Reference

### Seed Data (productos.json — 8 records)

| # | Name | UnitOf | Amount | GrossPrice | Revenue | Type | Tax |
|---|------|--------|--------|-----------|---------|------|-----|
| P1 | Limpiador Multiusos Concentrado | Volume / L | 20 | ₡15,000 | 18% | % | 13% |
| P2 | Desengrasante Industrial | Volume / L | 5 | ₡8,500 | 20% | % | 13% |
| P3 | Aceite de Silicón | Volume / ML | 500 | ₡6,200 | ₡3,500 | Net | 13% |
| P4 | Filtro de Papel 25 cm | Units / UNIT | 100 | ₡12,000 | 15% | % | 13% |
| P5 | Soda Cáustica (Solución 33%) | Mass / KG | 25 | ₡22,000 | 25% | % | 13% |
| P6 | Desmoldante Spray | Volume / ML | 400 | ₡4,800 | ₡2,000 | Net | 13% |
| P7 | Empaque Plástico 500 mL | Units / UNIT | 50 | ₡9,500 | 12% | % | 13% |
| P8 | Ácido Clorhídrico Técnico | Volume / L | 10 | ₡18,500 | 22% | % | 13% |

> **⚠️ Known Bug — Revenue format mismatch:**  
> The seed JSON stores `Revenue` as whole numbers (`18.0` = 18%) but `PercentageInput` expects decimals (`0.18` = 18%).  
> `PercentageInput` displays `Value × 100` and emits `typed ÷ 100`.  
> Loading an existing product in edit mode will show `1800%` instead of `18%` until the seed JSON is corrected to use `0.18` format.  
> **Fix before QA:** update `productos.json` so percentage Revenue values use decimal notation (e.g. `0.18` not `18`).  
> Net-margin products (P3, P6) are unaffected — they use `CurrencyInput`, not `PercentageInput`.

### Price Formula (FormulaHelper.SetCalculatePrices)

```
finalPrice =
  IsProfitPercentage  →  GrossPrice × (1 + Revenue)         // Revenue must be 0.18 not 18
  !IsProfitPercentage →  GrossPrice + Revenue                // Revenue is a fixed ₡ amount

finalPrice *= (1 + Tax)
SalePrice  = ToRoundUp(finalPrice, Round)
UnitPrice  = ToRoundUp(finalPrice / Amount, Round)           // 0 when Amount = 0
```

### Expected List Prices (after seed JSON fix, Round=0, Tax=13%)

| # | Calculation | SalePrice | UnitPrice |
|---|------------|-----------|-----------|
| P1 | 15000 × 1.18 × 1.13 | ₡20,001 | ₡1,001 |
| P2 | 8500 × 1.20 × 1.13 | ₡11,526 | ₡2,306 |
| P3 | (6200+3500) × 1.13 | ₡10,961 | ₡22 |
| P4 | 12000 × 1.15 × 1.13 | ₡15,594 | ₡156 |
| P5 | 22000 × 1.25 × 1.13 | ₡31,075 | ₡1,243 |
| P6 | (4800+2000) × 1.13 | ₡7,684 | ₡20 |
| P7 | 9500 × 1.12 × 1.13 | ₡12,013 | ₡241 |
| P8 | 18500 × 1.22 × 1.13 | ₡25,491 | ₡2,550 |

---

## Pre-Flight Checklist

Before starting any test:

- [ ] `dotnet run --project Filtec/Filtec.Admin` starts with 0 errors
- [ ] `appsettings.json` → `"DataSource": "Json"` (JSON mode for QA)
- [ ] Browser: open DevTools console — 0 JS errors on load
- [ ] Click **Productos** tab — list appears (8 rows expected)
- [ ] Verify `productos.json` Revenue values are in decimal format (0.18, not 18) — **fix first if not**

---

## TC-01 — ProductosList: Initial Load & Columns

**What:** Verify the list renders all columns with correct data for the 8 seed products.

**Steps:**
1. Click the **Productos** tab.
2. Wait for the skeleton/loading animation to finish.

**Expected:**

| Column | Expected Behavior |
|--------|------------------|
| Nombre | "Limpiador Multiusos Concentrado", etc. — left-fixed |
| Unidades | Displays unit type label (e.g. "Volumen", "Masa", "Unidades") — not raw key |
| Cantidad | Displays `20 L`, `5 L`, `500 ML`, `100 UNIT`, `25 KG`, `400 ML`, `50 UNIT`, `10 L` |
| Precio Com. | Displays raw GrossPrice as ₡ currency (e.g. `₡15.000,00`) |
| Precio Venta | Displays computed SalePrice (e.g. `₡20.001,00`) — matches table above |
| Proveedoras | Supplier count as integer: `1`, `2`, `1`, `1`, `2`, `1`, `1`, `2` |
| Creado | DateTime formatted (e.g. `01/03/2024 08:00`) |
| Actualización | DateTime formatted |

**Footer check:** Sum of all visible `Precio Com.` and `Precio Venta` columns appears in footer row.

**Verify JSON unchanged after load:** `productos.json` was NOT modified (read-only operation).

---

## TC-02 — ProductosList: Tag Filter

**What:** Verify the TagFilter searches by tag and updates the list + footer totals.

**Seed tag associations (from JSON):**
- Tags 7 (`Industrial`) and 6 (`Químico`): P2, P5, P8 share both
- Tag 9 (`Lubricante`): P3 only
- Tag 10 (`Embalaje`): P4, P7
- Tag 11 (`Silicona`): P3, P8
- Tag 12 (`Corrosivo`): P5

**Steps:**
1. In the TagFilter dropdown (above the table), select one tag (e.g. `Lubricante`).
2. Click **Buscar** OR wait for auto-search if enabled.
3. Observe the table.
4. Select a second tag.
5. Clear all tags → verify all 8 products return.

**Expected:**
- Selecting one tag shows only products with that tag
- Footer totals update to match filtered rows only
- Clearing filter restores all 8 rows
- No console errors during filter operations

---

## TC-03 — Add Producto (Happy Path)

**What:** Add a new product with all fields filled, one supplier, one tag, and one discount tier.

**Steps:**
1. Click **Agregar** button.
2. Verify modal opens with title "Agregar Producto" and empty fields.
3. Fill in:
   - **Nombre:** `Producto QA Test`
   - **Descripción:** `Descripción de prueba`
   - **Precio Bruto:** `5000`
   - **Cantidad:** `10`
   - **Tipo:** select `Volumen` (or first available)
   - **Medida:** verify it auto-populates a symbol, select `L`
   - **Ganancia:** `20` (should display 20%, emits 0.20)
   - **Tipo (radio):** Porcentaje (default)
   - **Impuesto (%):** `13`
   - **Redondeo:** `0`
4. Verify **Precio de venta** computes immediately: `5000 × 1.20 × 1.13 = ₡6,780`
5. Verify **Precio unitario** computes: `₡6,780 / 10 = ₡678`
6. Go to **Tab 1 — Descuento por volumen** → click Agregar → add tier: Desde=1, Hasta=10, Descuento=5%
7. Save tier → verify row appears, Precio column shows `₡678 × 0.95 = ₡644`
8. Go to **Tab 2 — Proveedores** → click Agregar → select one supplier → OK
9. Verify supplier appears in the embedded grid.
10. Go to **Tab 3 — Etiquetas de busqueda** → select an existing tag.
11. Click **Salvar**.

**Expected:**
- Modal closes
- New product appears in the list as `P9 — Producto QA Test`
- Precio Com. = `₡5.000,00`, Precio Venta = `₡6.780,00`
- Proveedoras = `1`
- **Check JSON:** open `productos.json` — a new record appears with:
  ```json
  { "Name": "Producto QA Test", "Revenue": 0.2, "GrossPrice": 5000, ... }
  ```
- Revenue is stored as `0.2` (not `20`) — confirms decimal format is persisted correctly

---

## TC-04 — Add Producto: Validation Errors

**What:** Verify all required field validations fire correctly in Spanish.

**Steps:**
1. Click **Agregar**.
2. Click **Salvar** immediately without filling anything.
3. Observe error messages.
4. Fill Nombre only → click Salvar → observe GrossPrice error.
5. Fill GrossPrice = `0.5` → click Salvar → observe min-value error.

**Expected:**
| Field | Expected Error Message |
|-------|----------------------|
| Nombre (empty) | `El nombre es requerido.` |
| GrossPrice (0 or < 1) | `El precio debe ser al menos ₡1.` |

- No save occurs while validation errors are visible
- Errors appear below their respective fields (not only at the top)

---

## TC-05 — Add Producto: Net Margin Mode

**What:** Verify switching from Porcentaje to Neto changes the Ganancia input type and recalculates.

**Steps:**
1. Click **Agregar**.
2. Fill: Nombre=`Net Test`, GrossPrice=`6000`, Amount=`5`, Tipo=Volume/L.
3. Set Ganancia radio → **Neto**.
4. Enter Ganancia = `1500` (₡ currency input now appears).
5. Set Impuesto = `13`.

**Expected:**
- Ganancia field switches to `CurrencyInput` (₡ symbol) when Neto is selected
- Precio de venta = `(6000 + 1500) × 1.13 = ₡8,475`
- Precio unitario = `₡8,475 / 5 = ₡1,695`
- Switching back to Porcentaje clears Ganancia value (reset to null)
- Check JSON after save: `"IsProfitPercentage": false`, `"Revenue": 1500`

---

## TC-06 — Edit Producto (Happy Path)

**What:** Verify all fields load correctly in edit mode and can be updated.

**Steps:**
1. Click on row **P1 — Limpiador Multiusos Concentrado** to select it.
2. Click **Actualizar**.
3. Verify modal opens with title "Actualizar Producto" and all pre-filled fields:
   - Nombre = `Limpiador Multiusos Concentrado`
   - GrossPrice = `₡15,000`
   - Ganancia = `18` (displays 18%, stored as 0.18) ← **this is the critical Revenue format test**
   - Tipo = Porcentaje radio selected
   - Impuesto = `13`
   - Redondeo = `0`
   - Tipo = Volume, Medida = L, Cantidad = `20`
   - Precio de venta = `₡20,001`
   - Precio unitario = `₡1,001`
4. Go to Tab 1 — Descuento por volumen → verify 4 tiers pre-loaded
5. Go to Tab 2 — Proveedores → verify 1 supplier linked
6. Go to Tab 3 — Etiquetas → verify 2 tags pre-selected
7. Change Nombre to `Limpiador Multiusos Concentrado EDITADO`
8. Change Ganancia to `20` → verify Precio de venta updates to `₡20,850`
9. Click **Actualizar**.

**Expected:**
- Modal closes
- List row shows updated name and new `Precio Venta`
- **LogicalIdNumber preserved:** product still shows `P1` (not reassigned)
- **Check JSON:** `productos.json` record P1 updated with `"Name": "Limpiador Multiusos Concentrado EDITADO"` and `"Revenue": 0.2` (not `20`)
- `"UpdateDateTime"` timestamp changed to current date/time

---

## TC-07 — Edit Producto: Add Another Behavior

**What:** Verify "Add Another" resets form correctly, preserving only Tipo and Medida.

**Steps:**
1. Click **Agregar**.
2. Fill: Nombre=`Prueba Otro`, GrossPrice=`1000`, Tipo=Mass/KG, Ganancia=`10`, Amount=`5`.
3. Click **Salvar**.
4. Popconfirm "¿Desea agregar otro?" appears → click **Sí**.

**Expected:**
- Modal stays open
- Fields reset: Nombre empty, GrossPrice 0, Ganancia 0, Amount 0, Descripción empty
- Tabs reset: Descuentos empty, Proveedores empty, Etiquetas empty
- **Tipo and Medida preserved:** still shows Mass / KG (not reset to first option)
- Precio de venta and Precio unitario reset to `₡0`
- Click **No** instead → modal closes

---

## TC-08 — Delete Producto

**What:** Verify delete confirms, removes from list, and updates JSON.

**Steps — successful delete:**
1. Select the product added in TC-03 (`P9 — Producto QA Test`).
2. Click **Borrar**.
3. Verify confirmation dialog: "¿Desea eliminar Producto QA Test?"
4. Click **OK** to confirm.

**Expected:**
- Row disappears from list immediately
- No error notification
- `productos.json` no longer contains the record with `"Name": "Producto QA Test"`

**Steps — cancel delete:**
1. Select any product → click **Borrar** → click **Cancelar** on confirm dialog.

**Expected:**
- Row stays in list
- No change to JSON

---

## TC-09 — Discount Table (Tab 1)

**What:** Full test of discount tier management inside ProductoModal.

**Setup:** Open edit for P2 (Desengrasante Industrial) — has 3 existing discount tiers.

### TC-09a: Verify Existing Tiers Load
- Discount table shows 3 rows: (1–5, 0%), (6–15, 5%), (16–30, 8%)
- Precio column for each row computes from UnitPrice (₡2,306):
  - Tier 1 (0%): ₡2,306
  - Tier 2 (5%): ₡2,306 × 0.95 = ₡2,191
  - Tier 3 (8%): ₡2,306 × 0.92 = ₡2,122

### TC-09b: Add Tier (with upper limit → Add Another)
1. Click **Agregar** in the discount table toolbar.
2. Fill: Desde=31, check "Tiene límite superior", Hasta=50, Descuento=12.
3. Click **Salvar** (with Add Another mode active).
4. Verify: Desde auto-fills to 51, Descuento increments to ~17.
5. Click **Cancelar** to dismiss.

**Expected:**
- New tier (31–50, 12%) appears, sorted by FromQuantity automatically
- Precio column for new tier: ₡2,306 × 0.88 = ₡2,029

### TC-09c: Add Tier (no upper limit)
1. Click **Agregar** → Desde=51, uncheck "Tiene límite superior", Descuento=15.
2. Click **Salvar**.

**Expected:**
- Modal closes immediately (no "Add Another" when no Hasta)
- Row shows Hasta = `∞` (or blank/dash)

### TC-09d: Precio Updates on UnitPrice Change
1. While modal is open, change GrossPrice to `10000`.
2. Observe Precio column in discount table.

**Expected:**
- All Precio values in discount table update in sync with new UnitPrice

### TC-09e: Auto-sort After Edit
1. Select a tier → click Actualizar → change Desde to a lower number → save.

**Expected:**
- Tiers re-sort by FromQuantity immediately

### TC-09f: Delete Tier
1. Select a tier → click Borrar.

**Expected:**
- Tier removed immediately with no confirm dialog
- No changes to other tiers

---

## TC-10 — Supplier Linker (Tab 2)

**What:** Full test of supplier linking inside ProductoModal.

**Setup:** Open edit for P5 (Soda Cáustica) — has 2 suppliers linked.

### TC-10a: Verify Pre-loaded Suppliers
- Tab 2 shows embedded grid with 2 supplier rows
- Supplier names match the IDs in JSON (look up from suppliers.json)

### TC-10b: Add Supplier via Picker
1. Click **Agregar** in the supplier toolbar.
2. Picker modal opens — verify 2 suppliers are pre-checked (already linked).
3. Select an additional supplier → click **OK**.

**Expected:**
- 3 suppliers now shown in embedded grid
- Save product → JSON record updated with 3 supplier IDs

### TC-10c: Remove Supplier Link
1. Select a supplier row → click **Borrar**.

**Expected:**
- Supplier removed immediately (no confirm dialog)
- Grid updates

### TC-10d: Detalles — Edit Supplier
1. Select a supplier → click **Detalles**.

**Expected:**
- SupplierModal opens in edit mode with correct supplier data pre-filled
- Save changes → supplier name updates in the linker grid

---

## TC-11 — Tag Selector (Tab 3)

**What:** Full test of tag management inside ProductoModal.

**Setup:** Open edit for P1 (Limpiador) — has 2 tags pre-selected.

### TC-11a: Pre-selected Tags on Edit
- Tag selector shows 2 tags selected (matching SearchTagsIds in JSON)

### TC-11b: Add Existing Tag
1. Click the tag input → type part of an existing tag name.
2. Select it from dropdown.

**Expected:**
- Tag added to selection — no duplicate created

### TC-11c: Add New Tag (Type New Name)
1. Type a brand-new tag name (e.g., `TagQATesting`).
2. Press Enter to create.

**Expected:**
- Chip appears in selection
- Save product → new tag created in `searchtags.json` with a new GUID
- Product record in `productos.json` now includes the new tag's GUID in `SearchTagsIds`

### TC-11d: Case-Insensitive Dedup
1. Open edit for any product.
2. In tag selector, type `taqqatesting` (lowercase version of the tag from TC-11c).

**Expected:**
- Resolves to the existing `TagQATesting` tag instead of creating a duplicate
- Only one tag record in `searchtags.json`

---

## TC-12 — Price Calculation Chain

**What:** Verify the price formula works exactly as expected with known inputs.

### Manual Calculation Test

In **Agregar** mode, enter:
- GrossPrice = `2000`
- Ganancia = `15` (Porcentaje mode → emits 0.15)
- Impuesto = `1`
- Redondeo = `0`
- Amount = `10`

**Expected display (formula: 2000 × 1.15 × 1.01):**
- Precio de venta = `₡2,323`  *(= 2000 × 1.15 × 1.01 = 2323.3 → ceil = 2324)*
  > **Note:** Exact value depends on `ToRoundUp` implementation. Verify against displayed value.
- Precio unitario = `₡233` *(= 2323 / 10 → ceil)*

### Edge Case: Amount = 0
- Fill GrossPrice=`5000`, Ganancia=`10`, Amount=`0`.
- **Expected:** Precio unitario shows `₡0` — no NaN, no infinity, no exception.

### Edge Case: GrossPrice = 0
- Fill GrossPrice=`0`, Amount=`5`.
- **Expected:** Precio de venta = `₡0`, Precio unitario = `₡0` — no display of garbage values.

### Edge Case: Revenue = 0 (no markup)
- GrossPrice=`1000`, Ganancia=`0`, Impuesto=`13`, Amount=`1`.
- **Expected:** Precio de venta = `₡1,130` (only tax applied).

### Discount Calculation
After adding a tier with 10% discount and UnitPrice=`₡233`:
- Discount Precio = `₡233 × 0.90 = ₡210` (verify against table cell)

---

## TC-13 — Export

**What:** Verify the Excel export downloads and contains correct data.

**Steps:**
1. Ensure at least 2 products are in the list.
2. Click the **Exportar** button in the toolbar.

**Expected:**
- Browser downloads `Productos.xlsx`
- File opens in Excel without errors
- Sheet 1 named `Productos`:
  - Columns: Nombre, Presentación, Precio Unitario, Precio Bruto, Precio de venta, Proveedores
  - One row per product
  - Prices formatted as ₡ currency
  - Header row is frozen
- Sheet 2 named `Productos Proveedores`:
  - Shows supplier relationships per product

**LoadingExport state:**
- While downloading: Exportar button shows spinner / loading state
- After download completes: button returns to normal

---

## TC-14 — Adaptive UI at 1280px

**What:** Verify layout at reduced viewport (1280px wide).

**Steps:**
1. Set browser to 1280px wide.
2. Open Productos tab — verify list.
3. Open Add modal — verify modal.

**Checks:**

| Area | Expected |
|------|---------|
| Toolbar Row 1 | 3 CRUD buttons + Refresh on one line, no overflow |
| Toolbar Row 2 | Exportar button visible (not clipped) |
| TagFilter | Wraps below toolbar without overlapping |
| Table height | Fills viewport minus header — no blank gap, no body scrollbar |
| Horizontal scrollbar | Visible (table ScrollX="1100px" wider than 1280px) |
| Modal width | 780px modal fits (≤ 95vw ≈ 1216px) — ✓ fits |
| Modal body | No horizontal scroll inside modal at any tab |
| ganancia-row | All 4 inputs (Ganancia, Tipo radio, Impuesto, Redondeo) on one horizontal line |
| Tab panels | Tab headers visible, no truncation |
| DiscountTable inside modal | Fits within tab body, no overflow |
| SupplierLinker inside modal | Fits within tab body |

**Inline style check (run in terminal):**
```bash
grep -r 'style="' Filtec/Filtec.Admin/Components/Productos/ --include="*.razor"
```
**Expected:** 0 results.

---

## TC-15 — Error Handling

**What:** Verify errors surface gracefully without crashing the UI.

### Save Error
Simulate a service failure (temporarily break the JSON file or use a service mock):
- Expected: Alert/notification shown inside modal — modal stays open (does not close)
- Save button returns from loading state

### Delete Error
Simulate delete failure:
- Expected: Error toast/notification shown — row stays in list

### Export Error
Simulate export failure:
- Expected: Error toast shown — export button returns to normal state

---

## TC-16 — Full CRUD Round-Trip (JSON Persistence)

**What:** End-to-end test verifying each mutation persists correctly to `productos.json`.

| Step | Action | Verify in JSON |
|------|--------|----------------|
| 1 | Add new product `P9` with Revenue=20% | New record with `"Revenue": 0.2` |
| 2 | Edit P9: change Revenue to 25% | `"Revenue": 0.25` (not 0.2 or 25) |
| 3 | Edit P9: add 2 tags | `"SearchTagsIds"` array has 2 GUIDs |
| 4 | Edit P9: link 1 supplier | `"Suppliers"` array has 1 GUID |
| 5 | Edit P9: add 2 discount tiers | `"Discounts"` array has 2 objects |
| 6 | Delete P9 | Record no longer in JSON |

**After step 2:** Reload the app and edit P9 again → verify Ganancia shows `25` in the input (not 2500 or 0.25).

---

## TC-17 — Cross-Browser Smoke Test

**What:** Run a condensed Add + Edit + Delete in each browser.

| Browser | Add | Edit | Delete | Export | Console Errors |
|---------|-----|------|--------|--------|---------------|
| Chrome | [ ] | [ ] | [ ] | [ ] | [ ] |
| Edge | [ ] | [ ] | [ ] | [ ] | [ ] |

---

## Known Issues & Bugs to Resolve Before QA Sign-Off

| # | Issue | Severity | Fix |
|---|-------|----------|-----|
| 1 | **Revenue format in seed JSON**: stored as `18.0` (whole number) instead of `0.18` (decimal) — edit mode shows `1800%` in PercentageInput | HIGH | Update `productos.json` all percentage Revenue values to decimal (e.g. `0.18`) |
| 2 | **ganancia-row alignment**: radio buttons may still misalign (CSS fix applied in last session) | MEDIUM | Verify visually after browser load |
| 3 | **Export `HandleExport`**: uses `JSRuntime.InvokeVoidAsync` (not `Nav.NavigateTo`) — verify download works without CORS issues | MEDIUM | Test export in TC-13 |

---

## Sign-Off Checklist

All items must be checked before opening Phase 8 (Export full QA).

```
List Page
[ ] TC-01 — All 8 rows load, all columns correct
[ ] TC-02 — Tag filter narrows rows and updates footer

Add Flow
[ ] TC-03 — Full add with all 3 tabs, JSON verified
[ ] TC-04 — Validation errors in Spanish, correct fields
[ ] TC-05 — Net margin mode (₡ input, correct calc)
[ ] TC-07 — Add Another: Tipo/Medida preserved, rest reset

Edit Flow
[ ] TC-06 — All fields pre-filled, Revenue shows 18% (not 1800%), LogicalIdNumber preserved
[ ] TC-16 — Full round-trip JSON persistence verified

Delete Flow
[ ] TC-08 — Confirm → removed, JSON updated; Cancel → stays

Sub-Components
[ ] TC-09 — Discount Table: add, edit, delete, auto-sort, Precio updates
[ ] TC-10 — Supplier Linker: add via picker, remove, Detalles edit
[ ] TC-11 — Tag Selector: pre-select, add existing, add new, case dedup

Price Logic
[ ] TC-12 — Manual calc matches display; edge cases (Amount=0, GrossPrice=0) safe

Export
[ ] TC-13 — File downloads, 2 sheets, ₡ formatting correct

UI/Layout
[ ] TC-14 — 1280px: toolbar fits, modal fits, ganancia-row aligned, 0 inline styles
[ ] TC-15 — Error handling: modal stays open on save failure
[ ] TC-17 — Chrome + Edge: all CRUD works

⏸ User sign-off: _________________  Date: _________
```
