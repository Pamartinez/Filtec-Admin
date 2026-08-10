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

    public double Price { get; set; }

    public string Name { get; set; }

    public string UnitOf { get; set; }

    /// <summary>
    /// A modal must edit a copy: it holds the live list's element objects, and its edits are applied in
    /// place, so without this Cancelar still changed the row behind the list.
    /// </summary>
    public MaterialItem Clone() => new()
    {
        MaterialId = MaterialId,
        UnitSymbol = UnitSymbol,
        Amount     = Amount,
        Round      = Round,
        Price      = Price,
        Name       = Name,
        UnitOf     = UnitOf,
    };
}

public class DiscountItem
{
    public int FromQuantity { get; set; }
    public int? ToQuantity { get; set; }
    public double Discount { get; set; }

    public double Price { get; set; }

    /// <summary>See <see cref="MaterialItem.Clone"/>.</summary>
    public DiscountItem Clone() => new()
    {
        FromQuantity = FromQuantity,
        ToQuantity   = ToQuantity,
        Discount     = Discount,
        Price        = Price,
    };
}