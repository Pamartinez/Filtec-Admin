using Prices.Calculation.Models;

namespace Services.Interface
{
    public interface IConverterService
    {
        decimal GetPriceOfIngredient(Material item, string toName, decimal amount);
    }
}
