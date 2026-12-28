# Purpose and Big Picture

## What problem does this solve?

The company buys raw materials, mixes them into chemical products, pours them into containers, and sells them at different prices depending on how much the customer buys. When a supplier raises the price of one material, many selling prices change. Doing that in spreadsheets means chasing every formula and every price list.

Filtec Admin removes that work. Prices are **calculated, not typed**. You enter a price once, where it belongs, and everything that depends on it updates the next time anyone looks.

## Who uses it

| Person | What they do in the app |
|---|---|
| **Administrator** | Keeps material and container prices current, builds formulas and presentations, sets margins and volume discounts, manages users |
| **Editor** | The same pricing work, without the Administración area (employees, absences) |
| **Viewer** | Looks at everything and can export, but cannot change anything |
| **Seller** | Opens the Catálogo, finds a product, and reads the price and discount tiers. Nothing else |

Details are in [Roles and Access](Roles-and-Access).

## The three jobs of the app

1. **Maintain the building blocks.** Materials, containers and suppliers, each with a price.
2. **Compose them into things you can sell.** Formulas (recipes), then presentations (a formula in a container), with margin, tax and volume discounts.
3. **Publish the result.** The Catálogo shows sellers every price and every discount tier, always current.

The app also covers employees, absences and fortnight payroll. That is a separate area, described in [Administración](Administracion).

## How the pieces connect

![How the pieces connect: suppliers feed materials, containers and products; materials become formulas; formulas and containers become presentations; presentations and products fill the catalogue the seller reads](images/connections.png)

Three things worth knowing:

- **A Presentación is the meeting point.** It is the only place where a formula and a container are joined.
- **Productos have no recipe.** A Producto is something the company buys and resells, with a price typed by hand. It never touches Materiales or Fórmulas.
- **The Catálogo has no data of its own.** It is a read-only list that merges Productos and Presentaciones.

## The rule that makes it safe: you cannot delete what is in use

| You cannot delete a… | While it is used by… |
|---|---|
| Material | any Fórmula |
| Fórmula | any Presentación |
| Empaque | any Presentación |
| Proveedor | any Material, Empaque or Producto |

So a price can never silently disappear from under a formula.

## Why prices are always fresh

A formula stores its ingredients (which material, how much, which unit), **not** their prices. Whenever a formula, a presentation or the catalogue is shown, the app looks up the current material prices and recalculates everything from scratch. There is no "recalculate" button and no stale price list to republish. The [worked example](How-the-Catalogue-Is-Built#step-7-a-material-price-changes) shows this.

## Technology, briefly

ASP.NET Core on .NET 10 with Blazor Server, Ant Design for Blazor, SQL Server 2022 in Docker, cookie login, xUnit and Playwright tests. The README has the setup steps.
