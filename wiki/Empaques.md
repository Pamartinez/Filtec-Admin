# Empaques

**Menu:** Producción → Empaques  
**Purpose:** the containers a formula is sold in: bottle, drum, bag.

## What a container is

| Field | Meaning |
|---|---|
| Nombre, Descripción | Name and notes |
| Tipo, Medida | The kind of measure and unit of what it holds |
| Capacidad | How much it holds, for example 1 litre |
| Precio | What one empty container costs |
| Proveedores tab | At least one supplier is required |
| Etiquetas tab | Search tags |

## Why the kind of measure matters

A Presentación fills a container with a formula. The app can only work out how much formula fits if both are the same kind of measure: litres with litres, kilograms with kilograms. (Mass and volume cannot be converted into each other, because that would need the density of the product.)

For this reason, when you build a Presentación, the Empaque list only offers containers of the **same kind as the formula**. If you cannot find a container, check its *Tipo*.

![The Empaques list](images/empaques-list.png)

![The Actualizar Empaque window](images/empaques-modal.png)

## What you can do

Agregar, Actualizar, Borrar (blocked while any Presentación uses the container), Exportar (`Empaques.xlsx`), and filter by tag.

## How it connects

- **Used by** Presentaciones.
- **Linked to** Proveedores, for information only.
- **Not linked** to Fórmulas directly.
