using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

/// <summary>
/// An employee absence: a number of <see cref="Days"/> missed on a given <see cref="Date"/>
/// (1 = full day, 0.5 = half day). The inherited <see cref="BaseItem.Name"/> is unused (not
/// persisted); the list orders by <see cref="Date"/> and identifies rows by <see cref="EmployeeName"/>.
/// </summary>
public class Ausencia : BaseItem
{
    public Guid EmployeeId { get; set; }

    /// <summary>Days missed: 1 = full day (día completo), 0.5 = half day (medio día).</summary>
    public decimal Days { get; set; }

    public DateTime Date { get; set; }

    /// <summary>
    /// The absent employee's full name. Populated on read for display + column filtering;
    /// never persisted with the absence row.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    public string? EmployeeName { get; set; }
}
