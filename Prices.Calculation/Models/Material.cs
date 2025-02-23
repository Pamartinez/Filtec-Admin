using Prices.Calculation.Models.BaseItems;
using System.Text.Json.Serialization;

namespace Prices.Calculation.Models
{
    public class Material : BaseItemWithTags
    {
        public string UnitSymbol { get; set; }
        public string UnitOf { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public decimal PriceByUnit => Price / Amount;

        [JsonIgnore] public int SupplierCount => Suppliers.Count;

        public string LogicalId => $"FT{LogicalIdNumber}";
        public int LogicalIdNumber { get; set; }
        public List<Guid> Suppliers { get; set; }
    }

    public class MaterialSupplier
    {
        public string Name { get; set; }
        public string LogicalId => $"FT{LogicalIdNumber}";
        public int LogicalIdNumber { get; set; }
    }
}