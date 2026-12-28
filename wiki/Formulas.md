# Fórmulas

**Menu:** Producción → Fórmulas  
**Purpose:** the chemical recipes. A formula says which materials go in, how much of each, and how much finished product the batch makes.

## What a formula is

| Field | Meaning |
|---|---|
| Nombre, Descripción | Name and optional notes |
| Cantidad, Tipo, Medida | How much the batch **produces**, for example 10 litres |
| Costo | Read-only. The sum of the ingredient prices |
| Materiales tab | The ingredient list |
| Etiquetas tab | Search tags |

At least one ingredient is required.

### Ingredients

Each row in the Materiales tab is one ingredient:

| Field | Meaning |
|---|---|
| Material | Chosen from Materiales. In add mode a tag filter narrows the list. Fixed once added |
| Cantidad | How much goes in (up to 3 decimals) |
| Unidad | Any unit of the **same kind** as the material. A material bought in kilograms can go in as grams |
| Redondeo | Decimal places |
| Precio | Read-only. The cost of this amount at the current material price |

Adding the same material in the same unit twice merges the rows.

![The formula window: the ingredients, each with its current price, and the formula cost at the top right](images/formulas-modal-ingredientes.png)

## How the cost is worked out

For each ingredient:

```
ingredient price = amount converted to the material's unit × material price per unit
formula cost     = sum of all ingredient prices
```

500 g of a material priced ₡2,000/kg is 0.5 kg × ₡2,000 = ₡1,000.

The cost is **recalculated every time the formula is read**, from the current material prices. The cost saved in the database is only a cache and is always overwritten, so a stale cost is never shown.

![The Fórmulas list](images/formulas-list.png)

## What you can do

| Action | Notes |
|---|---|
| Agregar / Actualizar | Open the form |
| Borrar | Blocked if any Presentación uses the formula |
| Calcular Precio | Pick a formula, enter a factor (for example 1.2), and see the cost multiplied. **Preview only, nothing is saved** |
| Exportar | `Formulas.xlsx` |
| Exportar Detalle | `Formulas_Detalle.zip`, one spreadsheet per formula with its ingredient breakdown |
| Filter by tag | Above the list |

## How it connects

- **Uses** Materiales (many to many; each link stores the amount, unit and rounding).
- **Used by** Presentaciones. A Presentación points at exactly one formula.
- **Not linked** to Empaques. The two meet only inside a Presentación.
- Formulas carry **no discounts**. Discounts belong to Presentaciones and Productos.
