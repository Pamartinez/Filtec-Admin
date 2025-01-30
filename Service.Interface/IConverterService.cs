using Models;

namespace Services.Interface
{
    public interface IConverterService
    {
        decimal GetPriceOfIngredient(MaterialItem item, string fromName, decimal amount);
    }
}
