using Prices.Calculation.Models.BaseItems;

namespace Filtec.Models;

public class Supplier : BaseItemWithTags
{
    public string Description { get; set; }
    public TimeSpan StartWorkingHours { get; set; }
    public TimeSpan EndWorkingHours { get; set; }
    public List<SupplierContact> SupplierContact { get; set; } = new();
}

public class SupplierContact : BaseItem
{
    public string Email { get; set; }
    public string Phone { get; set; }

}