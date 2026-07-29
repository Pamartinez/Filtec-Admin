using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

/// <summary>
/// A person in the organization. <see cref="BaseItem.Name"/> holds the composed full
/// name (set on save) so the shared table/export/delete plumbing works unchanged.
/// An employee may optionally have a linked <see cref="UserAccount"/> (1:1).
/// </summary>
public class Employee : BaseItem
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? SecondLastName { get; set; }
    public decimal Salary { get; set; }

    /// <summary>Costa Rica ID, stored formatted: nacional "#-####-####" or DIMEX "###-#########".</summary>
    public string? Cedula { get; set; }

    /// <summary>Contact mobile number.</summary>
    public string? Celular { get; set; }

    /// <summary>Hire date (Fecha de ingreso).</summary>
    public DateTime? HireDate { get; set; }

    /// <summary>Exit date (Fecha de salida); only set for inactive employees.</summary>
    public DateTime? ExitDate { get; set; }

    /// <summary>Whether the employee is currently active. Set explicitly on save.</summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// When true, payroll applies the reduced CCSS deduction rate (6.5%) instead of the
    /// standard 10.83%. Used by the Planilla export.
    /// </summary>
    public bool ReducedCcss { get; set; }

    /// <summary>
    /// The linked Filtec Admin account, or <c>null</c> when the employee has no access.
    /// Populated on read; never persisted with the employee row.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    public UserAccount? Account { get; set; }

    /// <summary>Composes and stores <see cref="BaseItem.Name"/> from the name parts.</summary>
    public string ComposeName() =>
        Name = string.Join(' ',
            new[] { FirstName, LastName, SecondLastName }
                .Where(p => !string.IsNullOrWhiteSpace(p)))
            .Trim();
}
