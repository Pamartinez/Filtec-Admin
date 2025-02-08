using Models.BaseItems;
using System.Text.Json.Serialization;

namespace Models
{
    public class Formula : BaseItemWithTags, IProduct
    {
        public int Round { get; set; }
        public decimal Revenue { get; set; }
        public bool IsProfitPercentage { get; set; }
        public int Amount { get; set; }
        public decimal Tax { get; set; }
        public string UnitSymbol { get; set; }
        public string UnitOf { get; set; }
        public decimal GrossPrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal UnitPrice { get; set; }

        public List<ProductoItem> Productos { get; set; } = [];
        public List<DiscountItem> Discounts { get; set; } = [];
    }

    public class ProductoItem
    {
        public Guid ProductId { get; set; }
        public string UnitSymbol { get; set; }
        public decimal Amount { get; set; }
        public int Round { get; set; }

        [JsonIgnore]
        public decimal Price { get; set; }

        [JsonIgnore]
        public string Name { get; set; }

        [JsonIgnore]
        public string UnitOf { get; set; }
    }

    public class DiscountItem 
    {
        public decimal From { get; set; }
        public decimal? To { get; set; }
        public decimal Discount { get; set; }

        [JsonIgnore]
        public decimal Price { get; set; }
    }
}