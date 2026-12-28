# Presentaciones

**Menu:** Precios → Presentaciones  
**Purpose:** what the company actually sells made in-house: one formula poured into one container, with a margin, tax and volume discounts. This is the module where the price chain comes together.

## What a presentación is

| Field | Meaning |
|---|---|
| Nombre, Descripción | For example "Desengrasante 1 L" |
| Fórmula | The recipe. Required |
| Empaque | The container. Required. Unlocked only after you choose a formula, and limited to containers of the same kind of measure |
| Ganancia | Your margin, either a **percentage** or a flat amount (*Porcentaje / Neto* switch) |
| Impuesto (%) | Tax, as a whole number, for example 13 |
| Redondeo | Decimal places of the final price. The app always rounds **up** |
| Descuento por volumen tab | The discount tiers |
| Etiquetas tab | Search tags |

Four read-only figures update as you type:

| Figure | Meaning |
|---|---|
| Costo Fórmula | The part of the formula that fits in the container |
| Costo Empaque | The container's price |
| Costo Total | The two added together |
| Precio Venta | Total plus margin plus tax, rounded up |

![The Presentación window: the four cost figures update as you type](images/presentaciones-modal.png)

## Volume discounts

Each tier has **Desde** and **Hasta** (a count of units, both ends included) and a **% Descuento**. Leave *Hasta* open for the top tier. The price of a tier is the sale price minus that percentage, rounded up.

| Desde | Hasta | Descuento | Price |
|---|---|---|---|
| 1 | 10 | 0 % | ₡1,469 |
| 11 | 50 | 5 % | ₡1,396 |
| 51 | no limit | 10 % | ₡1,323 |

Rules the app enforces: tiers may not overlap, and *Hasta* must be larger than *Desde*. The preview box on the tab takes a quantity and shows which tier applies and its unit price. A quantity below every tier shows "no discount" instead of a zero.

![The volume-discount tab: typing a quantity shows the tier and the unit price](images/presentaciones-modal-descuentos.png)

## What happens when something upstream changes

The presentation stores **which** formula and container it uses, not their prices. Change a material price, a formula's ingredients or a container's price, and the Costo Total, Precio Venta and every tier price change with it, the next time the presentation is shown. You do not edit the presentation.

If you change the formula or container *inside* the presentation, the figures update immediately while you type.

## What you can do

Agregar, Actualizar, Borrar, Exportar (`Presentaciones.xlsx`), filter by tag. A presentation can always be deleted, because nothing depends on it except the catalogue view.

## How it connects

- **Uses** one Fórmula and one Empaque.
- **Shown in** the Catálogo.
- The formula and container lists reload each time you open the form, so a formula created a moment ago is available straight away.

The step-by-step arithmetic is in the [Price Calculation Reference](Price-Calculation-Reference).
