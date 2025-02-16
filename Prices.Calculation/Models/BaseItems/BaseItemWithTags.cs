namespace Prices.Calculation.Models.BaseItems;

public class BaseItemWithTags : BaseItem
{
    public List<Guid> SearchTagsIds { get; set; } = [];
}