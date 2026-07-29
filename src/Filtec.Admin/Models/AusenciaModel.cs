namespace Filtec.Admin.Models;

public class AusenciaModel
{
    /// <summary>Selected employee; <see cref="System.Guid.Empty"/> means none (validated in the modal).</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Days missed: 1 = día completo, 0.5 = medio día. Chosen via a radio (no free text).</summary>
    public decimal Days { get; set; } = 1m;

    public DateTime? Date { get; set; }
}
