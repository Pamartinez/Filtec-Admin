using Filtec.Models;
using Filtec.Library;

namespace Filtec.Services;

public static class FormulaHelper
{
    public static void SetCalculatePrices(this IProduct product)
    {
        SetCalculatePricesMethod(product);
        product.Discounts.CalculatePriceDiscount(product);
    }
        
    private static void SetCalculatePricesMethod(this IProduct product)
    {
        var price    = (decimal)product.GrossPrice;
        var ganancia = (decimal)product.Revenue;
        var impuesto = (decimal)product.Tax;
        var cantidad = (decimal)product.Amount;
        var round    = product.Round;

        decimal finalPrice = product.IsProfitPercentage
            ? price * (1 + ganancia)
            : price + ganancia;

        finalPrice *= (1 + impuesto);

        product.GrossPrice = (double)price.ToRoundUp(round);
        product.SalePrice  = (double)finalPrice.ToRoundUp(round);
        product.UnitPrice  = cantidad > 0
            ? (double)(finalPrice.ToRoundUp(round) / cantidad).ToRoundUp(round)
            : 0;
    }

    /// <summary>
    /// Scales a formula's cost by a plain multiplier factor. Used by the "Calcular Precio"
    /// popup in the Fórmulas list to preview a new price (display-only, nothing persisted).
    /// </summary>
    public static double ApplyFactor(double cost, double factor) => cost * factor;

    public static void CalculatePriceDiscount(this List<DiscountItem> discounts, IProduct product)
    {
        discounts.ForEach(p => p.CalculatePriceDiscount(product));
    }

    public static void CalculatePriceDiscount(this DiscountItem discount, IProduct product)
    {
        discount.CalculatePriceDiscount(product.Round, product.UnitPrice);
    }

    public static void CalculatePriceDiscount(this DiscountItem discount, int round, double unitPrice)
    {
        if (discount.Discount == 0)
            discount.Price = unitPrice.ToRoundUp(round);
        else
        {
            var value = unitPrice * (1 - discount.Discount);
            discount.Price = value.ToRoundUp(round);
        }
    }

    /// <summary>
    /// The tier that applies to an order of <paramref name="quantity"/> items, or <c>null</c> when the
    /// quantity falls below every tier — in which case the caller charges the undiscounted unit price.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>FromQuantity</c> is an <c>int</c> bound to <c>IntegerInput</c>, so a tier boundary is a
    /// <b>count of items</b>, not an amount in the product's unit. Both bounds are inclusive, and a
    /// <c>null</c> <c>ToQuantity</c> is the open-ended top tier.
    /// </para>
    /// <para>
    /// <c>DiscountTable</c> already refuses overlapping ranges, so at most one tier should match. If a
    /// row saved before that rule existed does overlap, the highest <c>FromQuantity</c> wins — the more
    /// specific tier, and the one the buyer of a larger order would expect.
    /// </para>
    /// <para>Reads <c>Price</c>, so run <see cref="SetCalculatePrices"/> first or it will be 0.</para>
    /// </remarks>
    public static DiscountItem? ResolveForQuantity(this List<DiscountItem>? discounts, int quantity)
    {
        if (discounts is null || discounts.Count == 0 || quantity <= 0) return null;

        return discounts
            .Where(d => quantity >= d.FromQuantity && quantity <= (d.ToQuantity ?? int.MaxValue))
            .OrderByDescending(d => d.FromQuantity)
            .FirstOrDefault();
    }

    /// <summary>
    /// Unit price for an order of <paramref name="quantity"/> items: the matching tier's price, or
    /// <paramref name="undiscountedUnitPrice"/> when no tier covers that quantity.
    /// </summary>
    public static double UnitPriceForQuantity(
        this List<DiscountItem>? discounts, int quantity, double undiscountedUnitPrice)
        => discounts.ResolveForQuantity(quantity)?.Price ?? undiscountedUnitPrice;
}