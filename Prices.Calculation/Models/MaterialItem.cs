using Models.BaseItems;

namespace Models
{
    public class MaterialItem : BaseItemWithTags
    {
        public string UnitSymbol { get; set; }
        public string UnitOf { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public decimal PriceByUnit => Price / Amount;
    }
}