# Price Calculation Reference

The exact arithmetic behind every price. Read [How the Catalogue Is Built](How-the-Catalogue-Is-Built) first for the story; this page is for checking a number.

## Rounding rule

Every price is rounded **up** (`ceiling`) to the number of decimals in *Redondeo*. This is deliberate: rounding never lowers a price, so the company never loses money on a cent. With *Redondeo* 0, 1,557.14 becomes 1,558.

## 1. Material → price per unit

```
price per unit = Precio ÷ Cantidad
```

₡40,000 for 20 L → ₡2,000 per litre.

## 2. Ingredient → price

```
ingredient price = ingredient amount, converted to the material's unit × material price per unit
```

The unit converter works inside one family: mass (mg, g, kg, lb), volume (mL, L, gal) or plain units. Mass and volume are never converted into each other.

## 3. Formula → cost

```
formula cost = sum of all ingredient prices
```

Recalculated on every read, so it always uses today's material prices.

## 4. Presentación → price

The formula is treated like a material priced at its cost for the amount it produces, so the same converter works.

```
Costo Fórmula = formula cost ÷ formula amount × container capacity   (units converted)
Costo Empaque = container price
Costo Total   = Costo Fórmula + Costo Empaque

price = Ganancia is a percentage ? Costo Total × (1 + Ganancia)
                                  : Costo Total + Ganancia
price = price × (1 + Impuesto)                    tax comes after margin
Precio Venta = round up(price)
```

Tier price:

```
tier price = round up( Precio Venta × (1 − tier discount) )
```

If the formula or container is missing, the costs show as zero.

## 5. Producto → price

```
price = Ganancia is a percentage ? Precio Bruto × (1 + Ganancia)
                                  : Precio Bruto + Ganancia
price = price × (1 + Impuesto)
Precio de venta  = round up(price)
Precio unitario  = round up( round up(price) ÷ Cantidad )
tier price       = round up( Precio unitario × (1 − tier discount) )
```

The unit price is rounded up twice, so it is never below the exact value.

## 6. Which tier applies

Tiers are counts of units, with both ends included. For a quantity **N**:

- take the tier where *Desde* ≤ N ≤ *Hasta* (an empty *Hasta* means no limit);
- if N is below every tier, no discount applies and the base price is charged.

## Stored versus calculated

| Value | Stored in the database? |
|---|---|
| Material price and quantity | Yes (typed) |
| Producto purchase price | Yes (typed) |
| Formula ingredients (material, amount, unit) | Yes |
| Presentación's formula, container, margin, tax, rounding | Yes |
| Discount tiers (from, to, percentage) | Yes |
| Ingredient price, formula cost, all costs, sale prices, tier prices | **No**, calculated on every read |

That last row is why a price change flows through with no extra work.

## Worked check

Using the example in the walkthrough, with the material at ₡2,200 per litre:

```
3 L ácido             = 3 × 2,200  = 6,600
500 g espesante       = 0.5 × 2,000 = 1,000
formula cost (10 L)   = 7,600
Costo Fórmula (1 L)   = 7,600 ÷ 10 × 1 = 760
Costo Total           = 760 + 300 = 1,060
+30 % margin          = 1,378
+13 % tax             = 1,557.14  → Precio Venta 1,558
tier 5 %              = 1,558 × 0.95 = 1,480.10 → 1,481
tier 10 %             = 1,558 × 0.90 = 1,402.20 → 1,403
```
