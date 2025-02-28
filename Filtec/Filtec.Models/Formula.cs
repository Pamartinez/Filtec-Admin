using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Formula : BaseItemWithTags, IProduct
{
    public int Round { get; set; }
    public double Revenue { get; set; }
    public bool IsProfitPercentage { get; set; }
    public double Amount { get; set; }
    public double Tax { get; set; }
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public double GrossPrice { get; set; }
    public double SalePrice { get; set; }
    public double UnitPrice { get; set; }

    public List<MaterialItem> Materials { get; set; } = [];
    public List<DiscountItem> Discounts { get; set; } = [];
}

public class MaterialItem
{
    public Guid MaterialId { get; set; }
    public string UnitSymbol { get; set; }
    public double Amount { get; set; }
    public int Round { get; set; }

    [JsonIgnore]
    public double Price { get; set; }

    [JsonIgnore]
    public string Name { get; set; }

    [JsonIgnore]
    public string UnitOf { get; set; }
}

public class DiscountItem 
{
    public int From { get; set; }
    public int? To { get; set; }
    public decimal Discount { get; set; }

    [JsonIgnore]
    public double Price { get; set; }
}