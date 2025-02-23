using System.Text.Json.Serialization;
using Prices.Calculation.Models.BaseItems;

namespace Filtec.Models;

public class Supplier : BaseItemWithTags
{
    public string Description { get; set; }
    public TimeSpan StartWorkingHours { get; set; }
    public TimeSpan EndWorkingHours { get; set; }
    [JsonIgnore] public int ContactsCount => SupplierContact.Count;
    public List<SupplierContact> SupplierContact { get; set; } = new();
}

public class SupplierContact
{
    [JsonIgnore]
    public Guid SupplierId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime UpdateDateTime { get; set; }
    [JsonIgnore]
    public bool IsUpdate { get; set; }

}