# Catálogo

**Menu:** Catálogo (first item, top level)  
**Purpose:** the read-only price list for sellers. It answers "what do we sell, and for how much?" in one place.

## What it shows

One row per Presentación and one per Producto, sorted by type and name:

| Column | Meaning |
|---|---|
| Tipo | *Producto* or *Presentación* |
| Nombre | The item's name |
| Precio Com. | The company's cost: a Producto's purchase price, or a Presentación's Costo Total |
| Precio Venta | The selling price, after margin and tax |
| Descuentos | How many volume tiers the item has |

![The Catálogo list as an administrator sees it](images/catalogo-list.png)

## What a seller can do

- **Filter by tag** to narrow the list.
- **Ver** to open the detail of a row:
  - the price breakdown (cost, margin, tax, sale price);
  - for a Producto, the pack size and number of suppliers;
  - for a Presentación, the formula, the container and their costs;
  - the full **discount table**: from, to, percentage and the price at each tier.
- **Refrescar** to reload the prices.

There is no Agregar, Actualizar, Borrar or Exportar here. A seller cannot change anything.

![The detail window: price breakdown and every discount tier](images/catalogo-detalle.png)

## How it stays correct

The Catálogo has **no data of its own**. It is built each time from Productos and Presentaciones, and the Presentación prices are recalculated from the current materials at that moment. When the administrator updates a material price, the next Refrescar shows the new prices.

## Behind the screen

The catalogue merges the two modules in `CatalogoService`. Selecting a row loads the full detail of that Producto or Presentación on demand.
