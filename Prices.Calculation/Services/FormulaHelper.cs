using Library;
using Models;

namespace Services
{
    public static class FormulaHelper
    {
        public static void SetCalculatePrices(this Formula formula)
        {
            formula.PrecioBruto = formula.Productos.Sum(p => p.Price);
            SetCalculatePricesMethod(formula);
        }

        public static void SetCalculatePrices(this ProductoItem producto)
        {
            SetCalculatePricesMethod(producto);
        }
        
        private static void SetCalculatePricesMethod(this IProducto producto)
        {
            var price = producto.PrecioBruto;
            var isGananciaPorcentaje = producto.IsGananciaPorcentaje;
            var ganancia = producto.Ganancia;
            var impuesto = producto.Impuesto;
            var cantidad = producto.Cantidad;
            var round = producto.Round;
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


            producto.PrecioBruto = price.ToRoundUp(round);
            producto.PrecioVenta = finalPrice.ToRoundUp(round);
            producto.PrecioPorUnidad = precioUnidades.ToRoundUp(round);
        }
    }
}
