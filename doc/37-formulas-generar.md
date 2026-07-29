# Fórmulas — "Generar Producción" Feature

> **Status:** Planning — not started.
> **Module:** Fórmulas (Phase 6)
> **Type:** New toolbar button + modal — no DB changes required.

---

## Purpose

Given a formula that produces X units of output, calculate the exact quantity of each ingredient needed to produce a desired Y units.

**Example:**
- Formula: "Limpiador Ácido Industrial" → produces **1.5 Litros**
- Ingredients: Agua 0.8L · Ácido Cítrico 0.3L · Alcohol 0.4L
- User types: **5**
- Factor = 5 ÷ 1.5 = 3.333…
- Result: Agua **2.667 L** · Ácido Cítrico **1.000 L** · Alcohol **1.333 L**

---

## Toolbar Button

- **Label:** Generar
- **Icon:** TBD (suggest a production/factory icon from existing icons8 set)
- **Position:** Before "Exportar Detalle" in the Fórmulas list toolbar
- **State:** Disabled until a formula row is selected (same rule as Actualizar/Borrar)
- **CssClass:** `btn-union` (reuse the green union style, or a new class TBD)

---

## Modal

**Component:** `GenerarModal.razor` — uses `BaseModal` with `ShowSuccessFailsNotification="false"`  
**Title:** "Generar Producción"  
**Width:** 500

### Input

| Field | Control | Notes |
|---|---|---|
| Cantidad | `DoubleInput` | Required, > 0 |
| Unidad | read-only label | Auto-filled from formula's `UnitOf` display name (e.g. "Litros") |

### Result table (shown after Generar is clicked)

| Column | Source |
|---|---|
| Material | `MaterialItem.Name` |
| Cantidad | `ingredient.Amount × factor` (formatted to 3 decimal places) |
| Unidad | `ingredient.UnitSymbol` |

Result is computed in-memory — no service call, no DB write.

### Buttons (in BaseModal footer)

- **Generar** (primary, green) — triggers calculation and shows result table
- **Cancelar** — closes modal

> **Note:** BaseModal's "¿Desea agregar otro?" flow does NOT apply here.  
> This modal does not use `IsAdding`/`OnSave` — it only displays results.  
> Use `ShowSuccessFailsNotification="false"` and a custom footer or override OnSave to return immediately.

---

## Calculation Logic

```csharp
double factor = cantidad / formula.Amount;

var result = formula.Materials.Select(m => new GenerarItem
{
    Name       = m.Name,
    Cantidad   = Math.Round(m.Amount * factor, 3),
    UnitSymbol = m.UnitSymbol
}).ToList();
```

Pure sync math — no `Task.Run`, no service calls.

---

## Output File (future)

The "plain file" export is deferred. When implemented:
- Format: Excel (.xlsx) — one sheet "Producción" with the result table + formula name + requested quantity header
- Button: "Exportar" added to the modal footer (disabled until Generar has been clicked)

For now: results are display-only inside the modal.

---

## Data Model (in-memory only)

```csharp
public record GenerarItem(string Name, double Cantidad, string UnitSymbol);
```

No persistence, no new files in `Filtec.Models`.

---

## Component Location

`Filtec/Filtec.Admin/Components/Formulas/GenerarModal.razor`
