# Materiales

**Menu:** Producción → Materiales  
**Purpose:** the price list of raw materials. This is the only place a material price is typed.

## What a material is

A raw ingredient you buy: an acid, a thickener, a dye. Each one records **how much you buy** and **what that costs**, so the app can price any fraction of it.

| Field | Meaning |
|---|---|
| Nombre | Name, up to 255 characters |
| Tipo | Kind of measure: **Masa** (mass), **Volumen** (volume) or **Unidades** (units) |
| Medida | The unit within that kind. Mass: milligrams, grams, kilograms, pounds. Volume: millilitres, litres, gallons |
| Cantidad | How much you buy for that price |
| Precio | What that quantity costs |
| Proveedores tab | At least one supplier is required |
| Etiquetas tab | Optional search tags |

The app derives the **price per unit** as `Precio ÷ Cantidad`. A 20 L drum at ₡40,000 is ₡2,000 per litre. You never type the per-unit price.

![The Materiales list: each material with its quantity and price](images/materiales-list.png)

![The Actualizar Material window, with price, quantity and linked supplier](images/materiales-modal.png)

## What you can do

| Action | Notes |
|---|---|
| Agregar / Actualizar | Open the form above |
| Borrar | Blocked if any Fórmula uses the material |
| Fórmulas | Select a material, click this button, and see every formula that uses it. Do this before changing a price |
| Exportar | Downloads `Materiales.xlsx` |
| Filter by tag | The tag box above the list |

## How it connects

- **Feeds** Fórmulas: a formula's ingredient is a material plus an amount.
- **Linked to** Proveedores, for information only.
- **Not linked to** Productos. A Producto is a resold item and has no ingredients.

## When a price changes

Edit the material's *Precio* (and *Cantidad* if the pack size changed) and save. Every formula, presentation and catalogue price that depends on it recalculates the next time it is shown. See [step 7 of the walkthrough](How-the-Catalogue-Is-Built#step-7-a-material-price-changes).
