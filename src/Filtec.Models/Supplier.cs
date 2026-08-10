using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Supplier : BaseItemWithTags
{
    public string Description { get; set; }
    public TimeSpan StartWorkingHours { get; set; }
    public TimeSpan EndWorkingHours { get; set; }
    public int ContactsCount => SupplierContact.Count;
    public List<SupplierContact> SupplierContact { get; set; } = new();
    public string DaysOfWeek { get; set; }
}

public class SupplierContact
{
    public Guid SupplierId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime UpdateDateTime { get; set; }
    public bool IsUpdate { get; set; }

    /// <summary>See <see cref="MaterialItem.Clone"/>.</summary>
    public SupplierContact Clone() => new()
    {
        SupplierId     = SupplierId,
        Name           = Name,
        Email          = Email,
        Phone          = Phone,
        CreateDateTime = CreateDateTime,
        UpdateDateTime = UpdateDateTime,
        IsUpdate       = IsUpdate,
    };
}

public class SupplierInfo
{
    public Guid   Id              { get; set; }
    public string Name            { get; set; } = "";
    public string SupplierName    { get; set; } = "";
    public int    LogicalIdNumber { get; set; }
}