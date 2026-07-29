using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Formula : BaseItemWithTags
{
    public string? Description { get; set; }
    public double  Amount      { get; set; }
    public string  UnitSymbol  { get; set; }
    public string  UnitOf      { get; set; }
    public double  Cost        { get; set; }

    public List<MaterialItem> Materials { get; set; } = [];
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
    public int FromQuantity { get; set; }
    public int? ToQuantity { get; set; }
    public double Discount { get; set; }

    [JsonIgnore]
    public double Price { get; set; }
}