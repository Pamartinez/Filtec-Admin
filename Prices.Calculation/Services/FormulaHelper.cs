using Library;
using Prices.Calculation.Models;

namespace Services
{
    public static class FormulaHelper
    {
        public static void SetCalculatePrices(this Formula formula)
        {
            formula.GrossPrice = formula.Materials.Sum(p => p.Price);
            SetCalculatePricesMethod(formula);
            formula.Discounts.CalculatePriceDiscount(formula);
        }

        public static void SetCalculatePrices(this IProduct product)
        {
            SetCalculatePricesMethod(product);
            product.Discounts.CalculatePriceDiscount(product);
        }
        
        private static void SetCalculatePricesMethod(this IProduct product)
        {
            var price = product.GrossPrice;
            var isGananciaPorcentaje = product.IsProfitPercentage;
            var ganancia = product.Revenue;
            var impuesto = product.Tax;
            var cantidad = product.Amount;
            var round = product.Round;
            decimal finalPrice = 0;

            var priceValue = price;
            ;

            if (isGananciaPorcentaje)
            {
                if (ganancia != 0)
                    finalPrice = priceValue * (1 + ganancia / 100);
                else
                    finalPrice = priceValue;
            }
            else
            {
                finalPrice = priceValue + ganancia;
            }

            finalPrice *= (1 + impuesto / 100);

            var precioUnidades = finalPrice / cantidad;


            product.GrossPrice = price.ToRoundUp(round);
            product.SalePrice = (finalPrice).ToRoundUp(round);
            product.UnitPrice = precioUnidades.ToRoundUp(round);
        }

        public static void CalculatePriceDiscount(this List<DiscountItem> discounts, IProduct product)
        {
            discounts.ForEach(p => p.CalculatePriceDiscount(product));
        }

        public static void CalculatePriceDiscount(this DiscountItem discount, IProduct product)
        {
            discount.CalculatePriceDiscount(product.Round, product.UnitPrice);
        }

        public static void CalculatePriceDiscount(this DiscountItem discount, int round, decimal unitPrice)
        {
            if (discount.Discount == 0)
                discount.Price = unitPrice.ToRoundUp(round);
            else
            {
                var value = unitPrice * (1 - discount.Discount / 100);
                discount.Price = value.ToRoundUp(round);
            }
        }
    }
}
