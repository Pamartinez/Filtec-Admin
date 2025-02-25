using Filtec.Models;

namespace Filtec.Services.Interface;

public interface IConverterService
{
    decimal GetPriceOfIngredient(Material item, string toName, decimal amount);
}