# Productos

**Menu:** Precios → Productos  
**Purpose:** items the company **buys and resells as they are**. They have no recipe and do not use materials, formulas or containers.

## What a producto is

| Field | Meaning |
|---|---|
| Nombre, Descripción | Name and notes |
| Precio Bruto | What the company pays for it (the purchase price) |
| Cantidad, Tipo, Medida | How much comes in that pack, for example 20 litres |
| Ganancia | Margin: percentage or flat amount |
| Impuesto (%) | Tax, whole number |
| Redondeo | Decimal places; rounds up |
| Precio de venta | Read-only: gross price plus margin plus tax |
| Precio unitario | Read-only: sale price divided by the amount, per unit of measure |
| Descuento por volumen tab | Volume tiers, same table as in Presentaciones |
| Proveedores tab | At least one supplier is required |
| Etiquetas tab | Search tags |

## Price

```
sale price = (gross price + margin) × (1 + tax)      rounded up
unit price = sale price ÷ amount                      rounded up
tier price = unit price × (1 − discount)              rounded up
```

Unlike a Presentación, the tiers apply to the **unit price** (per litre, per kilo), because the product is sold by its unit of measure.

![The Producto window: purchase price, margin, tax and its own volume tiers](images/productos-modal.png)

## How it connects

- **Linked to** Proveedores.
- **Shown in** the Catálogo next to the presentations.
- **Not linked** to Materiales, Fórmulas or Empaques. If a supplier raises the price of a resold product, you update its *Precio Bruto* here by hand. Nothing recalculates it for you.

## What you can do

Agregar, Actualizar, Borrar, Exportar (`Productos.xlsx`), filter by tag. A producto can always be deleted.
