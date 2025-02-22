using System.Text.Json.Serialization;
using Prices.Calculation.Models.BaseItems;

namespace Filtec.Models;

public class Supplier : BaseItemWithTags
{
    public string Description { get; set; }
    public TimeSpan StartWorkingHours { get; set; }
    public TimeSpan EndWorkingHours { get; set; }
    [JsonIgnore]
    public int ContactsCount { get; set; }
    public List<SupplierContact> SupplierContact { get; set; } = new();
}

public class SupplierContact : BaseItem
{
    [JsonIgnore]
    public Guid SupplierId { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }

    [JsonIgnore]
    public bool IsUpdate { get; set; }

}