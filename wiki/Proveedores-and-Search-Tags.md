# Proveedores and Search Tags

Two support modules. Neither changes a price, but the app asks for suppliers when you create materials, containers and products, and tags make long lists easy to filter.

## Proveedores (suppliers)

**Menu:** Gestión → Proveedores

| Field | Meaning |
|---|---|
| Nombre, Descripción | Who they are |
| De / Hasta | Working hours (default 8:00 to 17:00). *De* must be earlier than *Hasta* |
| Días de semana | The days they work (default Monday to Friday). At least one |
| Contactos tab | At least one contact: name plus a phone or an email |

Each contact needs a name and at least one of phone or email. An email must have a valid format.

![The Proveedor window: hours, working days and contacts](images/proveedores-modal.png)

### How suppliers connect

A supplier can be linked to **Materiales, Empaques and Productos**. Each of those forms has a **Proveedores** tab with Agregar (pick from existing suppliers), Borrar and Detalles (opens the supplier). At least one supplier is required on each.

A supplier **cannot be deleted** while any material, container or product uses it.

Suppliers are for information: who to call when you need to reorder, and when they are open. They do not enter any price calculation.

## Search Tags

**Menu:** Gestión → Search Tags

A tag is just a name, for example "limpieza" or "industrial". Most modules let you attach tags on their **Etiquetas** tab. In the list screens, the tag box above the table filters the list to items carrying the tags you pick.

How tags are created: type a new word in the Etiquetas tab and press Enter. Existing tags show in blue and new ones in purple, and new ones are saved when you save the record. The Search Tags module is where you rename or delete tags.

Tags are used in Catálogo, Materiales, Empaques, Fórmulas, Productos, Presentaciones and Proveedores. A seller can use them in the Catálogo to find products quickly.
