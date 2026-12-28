# Roles and Access

Every person who logs in has an **access level**. The level decides which menu items they see and what they can do.

## The four levels

| Level | Menu they see | Create, edit, delete | Export |
|---|---|:-:|:-:|
| **Admin** | Everything, including Administración (Empleados, Ausencias) | Yes | Yes |
| **Editor** | Everything except Administración | Yes | Yes |
| **Viewer** | Everything except Administración | No | Yes |
| **Catálogo** | Only the Catálogo | No | No |

The **Catálogo** level is for sellers. They log in and land on the price list, and nothing else exists for them.

Someone who is **not logged in** is treated as the Catálogo level: they see the Catálogo, read-only, with no buttons.

![What a Catálogo-level user sees: only the Catálogo menu](images/catalogo-vendedor.png)

## How access is checked

The rules live in one place, `AccessPolicy`, and are applied three times: the menu hides what you cannot open, the buttons are hidden or disabled, and the service layer refuses the action even if someone calls it directly. The export endpoint checks too.

## How an account is created

Accounts belong to employees. In **Administración → Empleados**, edit an employee and tick **Habilitar acceso a Filtec Admin**. Then enter a user name and password and pick the level (Admin, Editor, Viewer or Catálogo). An employee has at most one account.

## Things to know

- **Sellers see the company's cost.** The Catálogo list has a *Precio Com.* column, and the detail view shows the cost breakdown, margin and tax. If a seller should see only selling prices, that needs a change in the app.
- **Passwords are stored in plain text** in the current version. The code has a note to replace them with salted hashes. Treat the database as sensitive until that is done.
