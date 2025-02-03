using Models;

namespace Services.Interface
{
    public interface IConverterService
    {
        decimal GetPriceOfIngredient(MaterialItem item, string toName, decimal amount);
    }
}
