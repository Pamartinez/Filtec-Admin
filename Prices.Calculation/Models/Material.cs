using Prices.Calculation.Models.BaseItems;

namespace Prices.Calculation.Models
{
    public class Material : BaseItemWithTags, IMaterial
    {
        public string UnitSymbol { get; set; }
        public string UnitOf { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public decimal PriceByUnit => Price / Amount;
    }

    public interface IMaterial
    {
        string UnitSymbol { get; set; }
        string UnitOf { get; set; }
        decimal Amount { get; set; }
        decimal Price { get; set; }
    }
}