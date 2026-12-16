# How the modules connect

![Product chain: how the modules connect](doc/44-module-connections.svg)

Open [44-module-connections.html](doc/44-module-connections.html) in a browser for the version with the intended fonts. The full relationship table, with every foreign key, is in [39-app-behavior-map.md](doc/39-app-behavior-map.md) section 4.

## Reading the diagram

| From | To | Link | What it means |
|---|---|---|---|
| Materiales | Fórmulas | M:N | A fórmula is a list of materials, each with an amount, unit and rounding. Stored in `Formulas_Materials`. |
| Fórmulas | Presentaciones | 1:N | A presentación points at one fórmula (`FormulaId`). |
| Empaques | Presentaciones | 1:N | A presentación points at one empaque (`PackingId`). |
| Proveedores | Materiales, Empaques, Productos | M:N | Suppliers are linked through three join tables. |
| Productos, Presentaciones | Catálogo | read-only | Catálogo is a union of the two, not a table of its own. |

## Two links that do not exist

- **Fórmulas and Empaques are not linked.** They only meet inside a Presentación, which is the one place that holds both foreign keys.
- **Materiales and Productos are not linked.** A Producto is a resold item with a hand-typed price and no ingredients. They share only Proveedores.

## What the links block

- A Material used by any Fórmula cannot be deleted.
- A Fórmula used by any Presentación cannot be deleted.
- An Empaque used by any Presentación cannot be deleted.
- A Proveedor used by any Material, Empaque or Producto cannot be deleted.

## Left out on purpose

Search Tags (they attach to six modules and would bury the chain), Empleados, Ausencias and login accounts.
