using Prices.Calculation.Models;

namespace Services.Interface
{
    public interface IUnitOfTypesService
    {
        Dictionary<string, string> GetUnitTypes();
        Dictionary<string, Dictionary<string, string>> GetUnitTypesSymbols();
        string GetUnitOfSymbolDisplayName(string unitOf, string unitOfSymbol);
        string GetUnitOfSymbolDisplayName(IProduct product);
    }
}
