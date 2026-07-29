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
}