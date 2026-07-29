using Filtec.Models;

namespace Filtec.Services.Interface;

/// <summary>
/// Coordinates employee absences. On read, each <see cref="Ausencia.EmployeeName"/> is joined
/// from the employees store; on write, <see cref="Filtec.Models.BaseItems.BaseItem.Name"/> is
/// set to the employee's full name so the shared list ordering/labels work without a live join.
/// </summary>
public interface IAusenciasService
{
    /// <summary>All absences, each with <see cref="Ausencia.EmployeeName"/> populated.</summary>
    Task<List<Ausencia>> GetListAsync();

    /// <summary>A single absence with its employee name populated, or <c>null</c>.</summary>
    Task<Ausencia?> GetAsync(Guid id);

    Task<ServiceResult> AddAsync(Ausencia ausencia);
    Task<ServiceResult> UpdateAsync(Ausencia ausencia);
    Task<ServiceResult> RemoveAsync(Guid id);
}
