using System.Text.Json.Serialization;
using Prices.Calculation.Models;
using Prices.Calculation.Models.BaseItems;

namespace Filtec.Models;

public class Product : BaseItemWithTags, IProduct
{
    public int Round { get; set; }
    public decimal Revenue { get; set; }
    public bool IsProfitPercentage { get; set; }
    public int Amount { get; set; }
    public decimal Tax { get; set; }
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public decimal GrossPrice { get; set; }

    [JsonIgnore]
    public decimal SalePrice { get; set; }

    [JsonIgnore]
    public decimal UnitPrice { get; set; }
    public List<DiscountItem> Discounts { get; set; } = [];
    public List<Guid> Suppliers { get; set; }
}