# Filtec Admin Wiki

Filtec Admin is a web app for a small manufacturer that makes and sells chemical products. It keeps the cost and selling price of everything the company sells in one place, so nobody recalculates prices by hand.

**The idea in one sentence:** the administrator keeps the prices of the raw materials up to date, and every formula, presentation and catalogue price follows automatically.

## Start here

| Page | Read it to learn |
|---|---|
| [Purpose and Big Picture](Purpose-and-Big-Picture) | Why the app exists, who uses it, and how the pieces fit together |
| [How the Catalogue Is Built](How-the-Catalogue-Is-Built) | A walkthrough as if you were using the app, with a worked price example |
| [Roles and Access](Roles-and-Access) | What an administrator, an editor, a viewer and a seller can do |

## Modules

| Module (menu) | Wiki page | One line |
|---|---|---|
| Materiales | [Materiales](Materiales) | Raw materials and their purchase price |
| Fórmulas | [Fórmulas](Formulas) | Recipes made of materials |
| Empaques | [Empaques](Empaques) | Containers: bottle, drum, bag |
| Presentaciones | [Presentaciones](Presentaciones) | What the company sells: a formula in a container, with price and volume discounts |
| Productos | [Productos](Productos) | Items bought and resold as they are |
| Catálogo | [Catálogo](Catalogo) | The read-only price list for sellers |
| Proveedores and Search Tags | [Proveedores and Search Tags](Proveedores-and-Search-Tags) | Who sells the materials, and labels to find things |
| Empleados, Ausencias, Planilla | [Administración](Administracion) | People, absences and payroll |

## Reference

- [Price Calculation Reference](Price-Calculation-Reference): the exact formulas behind every price.
- The technical docs live in the repository's `doc/` folder. `doc/39-app-behavior-map.md` is the most detailed one.

## The flow at a glance

```mermaid
flowchart LR
    P[Proveedores<br/>suppliers] -.-> M[Materiales<br/>raw materials + price]
    P -.-> E[Empaques<br/>containers + price]
    P -.-> PR[Productos<br/>resold items]
    M -->|ingredients| F[Fórmulas<br/>recipes]
    F --> PS[Presentaciones<br/>formula + container<br/>+ margin, tax, discounts]
    E --> PS
    PS --> C[Catálogo<br/>read-only price list]
    PR --> C
```

Solid arrows are the price chain. Dotted arrows are supplier links, which do not affect prices.

> Menu labels, buttons and messages in the app are in Spanish. This wiki is in English and keeps the Spanish names where you will see them on screen.
