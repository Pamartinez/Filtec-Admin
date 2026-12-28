# How the Catalogue Is Built

This page walks through the whole job as if you were the administrator using the app, from an empty database to a seller reading a price. All names and numbers are **made up** to show the arithmetic. Prices are in colones (₡), as in the app.

The order matters, because each step uses what the previous step created:

```
1 Proveedores → 2 Materiales → 3 Fórmulas → 4 Empaques → 5 Presentaciones → 6 Catálogo
```

## Step 0: Log in

You open the app and sign in with your user name and password. Your access level decides which menu items you see (see [Roles and Access](Roles-and-Access)). As administrator you see them all.

![The login window](images/login.png)

## Step 1: Add your suppliers

Menu **Gestión → Proveedores**. Click **Agregar**.

You enter the supplier's name, working hours, the days they work, and at least one contact (name plus a phone or an email). Suppliers do not change any price. You add them first because the next step requires every material to have at least one supplier.

![Adding a supplier](images/proveedores-modal.png)

## Step 2: Enter the prices of the materials

Menu **Producción → Materiales**. Click **Agregar** for each raw material.

For each material you fill in:

| Field | Meaning | Example |
|---|---|---|
| Nombre | What it is called | Ácido sulfónico |
| Tipo | The kind of measure: mass, volume or units | Volumen |
| Medida | The unit | Litros |
| Cantidad | How much you buy for that price | 20 |
| Precio | What that quantity costs | ₡40,000 |

On the **Proveedores** tab you link at least one supplier. On **Etiquetas** you can add search tags.

The app works out the price **per unit** itself: ₡40,000 ÷ 20 L = **₡2,000 per litre**. A second material:

| Material | Cantidad | Precio | Per unit |
|---|---|---|---|
| Ácido sulfónico | 20 L | ₡40,000 | ₡2,000 / L |
| Espesante | 5 kg | ₡10,000 | ₡2,000 / kg |

This is the **only place you type a material price**. When a supplier changes the price, you come back here and update this one row (see step 7).

![Materiales after step 2: price and quantity per material](images/materiales-list.png)

## Step 3: Create the formulas (the chemical recipes)

Menu **Producción → Fórmulas**. Click **Agregar**.

You name the formula and say **how much it makes**: *Cantidad* 10, *Tipo* Volumen, *Medida* Litros. Then, on the **Materiales** tab, you add the ingredients one by one. Each ingredient asks for:

- **Material**: picked from the list you built in step 2. You can narrow the list with a tag filter.
- **Cantidad** and **Unidad**: how much of it goes in. You may use a different unit than the one you bought in. For example the espesante is bought in kilos but can go in as grams.
- **Redondeo**: how many decimals to round to.

As you add ingredients, the app shows each ingredient's price and the formula's **Costo** at the bottom.

"Desengrasante" (makes 10 L):

| Ingredient | Amount | How it is priced | Cost |
|---|---|---|---|
| Ácido sulfónico | 3 L | 3 × ₡2,000 | ₡6,000 |
| Espesante | 500 g | 0.5 kg × ₡2,000 | ₡1,000 |
| **Formula cost (10 L)** | | | **₡7,000** |

The formula needs at least one ingredient. If you add the same material in the same unit twice, the app merges the two rows.

The **Calcular Precio** button on the formula list lets you try a multiplier on the cost, for example to see "what if I add 20%". It is a calculator only. Nothing is saved.

![The Desengrasante formula: ingredients and cost ₡7.000](images/formulas-modal-ingredientes.png)

## Step 4: Add the containers

Menu **Producción → Empaques**. Click **Agregar**.

A container (*empaque*) is a bottle, drum or bag. You enter its name, its **Capacidad** (what it holds, with a unit) and its **Precio**, and link a supplier.

| Empaque | Capacidad | Precio |
|---|---|---|
| Envase 1 L | 1 L | ₡300 |
| Garrafa 20 L | 20 L | ₡1,800 |

![Empaques](images/empaques-list.png)

## Step 5: Define what you sell (the presentations)

Menu **Precios → Presentaciones**. Click **Agregar**. This is where the formula meets the container and where you set your margin and your volume discounts.

1. **Fórmula**: choose "Desengrasante". The list shows each formula with its amount and current cost.
2. **Empaque**: the list is unlocked only after you pick a formula, and it only shows containers of the **same kind of measure** (a volume formula offers volume containers). Choose "Envase 1 L".
3. **Ganancia**: your margin, either a percentage or a flat amount (the *Porcentaje / Neto* switch). Say **30 %**.
4. **Impuesto (%)**: say **13**.
5. **Redondeo**: how many decimals the price keeps. The app always rounds **up**, so rounding never loses you money. Say 0.

While you type, four figures update on screen:

| Figure | Calculation | Value |
|---|---|---|
| Costo Fórmula | share of the formula that fits the container: ₡7,000 × (1 L ÷ 10 L) | ₡700 |
| Costo Empaque | the container's price | ₡300 |
| Costo Total | 700 + 300 | ₡1,000 |
| Precio Venta | 1,000 + 30% = 1,300, then + 13% tax = 1,469 | **₡1,469** |

Then open the tab **Descuento por volumen** and add the discount tiers. A tier says "from this many units to that many units, give this percentage off":

| Desde | Hasta | % Descuento | Price per unit |
|---|---|---|---|
| 1 | 10 | 0 % | ₡1,469 |
| 11 | 50 | 5 % | ₡1,396 |
| 51 | (no limit) | 10 % | ₡1,323 |

Tips for the tier table:

- *Tiene límite superior* unchecked means the top tier has no end.
- The *aumento automático* fields pre-fill the next tier, so you can build a ladder quickly.
- Tiers must not overlap, and *Hasta* must be larger than *Desde*.
- Type a quantity in the preview box on that tab and the app tells you which tier it falls in and what the unit price is.

Click **Salvar**. The Presentación now exists.

![The Presentación window: Costo Fórmula ₡700, Costo Empaque ₡300, Costo Total ₡1.000, Precio Venta ₡1.469](images/presentaciones-modal.png)

![The three discount tiers and the unit price for a quantity of 20](images/presentaciones-modal-descuentos.png)

## Step 6: A seller consults the catalogue

The seller logs in with an account whose access is **Catálogo**. The only menu item they see is **Catálogo**.

The list shows every Presentación and every Producto:

| Tipo | Nombre | Precio Com. | Precio Venta | Descuentos |
|---|---|---|---|---|
| Presentación | Desengrasante 1 L | ₡1,000 | ₡1,469 | 3 |

They can filter by tag, and click **Ver** on a row to open the detail: the price breakdown and the full discount table (the three tiers above). The seller cannot add, edit or delete anything.

**Productos** show up in the same list. A Producto is something you buy and resell, with no recipe: you type its purchase price (*Precio Bruto*), the amount it comes in, margin, tax, rounding and its own volume tiers. It is covered in [Productos](Productos).

![What the seller sees](images/catalogo-vendedor.png)

![The detail window with the three tiers](images/catalogo-detalle.png)

## Step 7: A material price changes

The supplier raises the *Ácido sulfónico* from ₡40,000 to ₡44,000 per 20 L. As administrator you do one thing: open **Materiales**, select the material, click **Actualizar**, change *Precio* to 44,000, and **Salvar**.

You do not touch the formula, the presentation or the catalogue. The next time anyone opens them, the app recalculates:

| Step | Before | After |
|---|---|---|
| Ácido per litre | ₡2,000 | ₡2,200 |
| 3 L of ácido in the formula | ₡6,000 | ₡6,600 |
| Formula cost (10 L) | ₡7,000 | ₡7,600 |
| Share in a 1 L container | ₡700 | ₡760 |
| Costo Total | ₡1,000 | ₡1,060 |
| Precio Venta (+30%, +13% tax, rounded up) | ₡1,469 | **₡1,558** |
| Tier 11–50 (5 %) | ₡1,396 | ₡1,481 |
| Tier 51+ (10 %) | ₡1,323 | ₡1,403 |

The seller refreshes the catalogue and sees the new prices.

To see **which formulas** a material feeds before you change it, select the material and click the **Fórmulas** button on the Materiales list.

![The administrator changes the Precio of Ácido sulfónico to 44.000](images/materiales-modal-nuevo-precio.png)

![The same detail window afterwards: ₡1.558, ₡1.481 and ₡1.403, with nothing else edited](images/catalogo-detalle-despues.png)

## Quick checklist for a new product

1. Suppliers exist.
2. Every raw material is entered with its price.
3. The formula lists its ingredients and the amount it produces.
4. A container exists for the size you want to sell.
5. A Presentación joins the formula and the container, with margin, tax, rounding and volume tiers.
6. It appears in the Catálogo.

The exact formulas behind every figure are in the [Price Calculation Reference](Price-Calculation-Reference).
