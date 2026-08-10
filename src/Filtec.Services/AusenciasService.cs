using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class AusenciasService(IAusenciasHandler handler, IEmployeesHandler employees, IAccessContext access)
    : SaveGuardService<Ausencia, IAusenciasHandler>(handler, access), IAusenciasService
{
    // Administración is Admin-only, and Editor satisfies CanCreate/CanEdit/CanDelete.
    protected override string? ModuleKey => "ausencias";

    // On SaveGuardService like every other module, even though an absence has no Name: the guard is
    // keyed on whatever AusenciasHandler.SqlCanAddUpdate says, which here is (EmployeeId, Date). The
    // delete half is open — SqlCanBeDeleted is "" because nothing references an absence.
    //
    // Nothing overrides AddAsync/UpdateAsync. The uniqueness rule is DuplicateMessage + the handler's
    // statement, and the pre-write enrichment is BeforeSaveAsync; both are hooks BaseService calls.

    protected override string DuplicateMessage =>
        "Ya existe una ausencia registrada para ese empleado en esa fecha.";

    // The saved row has to show the employee immediately — the list is not reloaded after a save, and
    // EmployeeName is [NotMapped], so nothing else would fill it.
    protected override Task BeforeSaveAsync(Ausencia ausencia) => SetEmployeeNameAsync(ausencia);

    public override async Task<List<Ausencia>> GetListAsync()
    {
        var list = await Handler.GetListAsync();
        var byId = (await employees.GetListAsync()).ToDictionary(e => e.Id);

        foreach (var ausencia in list)
            ausencia.EmployeeName = byId.GetValueOrDefault(ausencia.EmployeeId)?.ComposeName();

        return list.OrderByDescending(a => a.Date).ToList();
    }

    public override async Task<Ausencia?> GetAsync(Guid id)
    {
        var ausencia = await Handler.GetAsync(id);
        if (ausencia is not null)
            await SetEmployeeNameAsync(ausencia);
        return ausencia;
    }

    protected override string AddErrorMessage    => "Error al guardar la ausencia.";
    protected override string UpdateErrorMessage => "Error al actualizar la ausencia.";
    protected override string DeleteErrorMessage => "No se pudo eliminar la ausencia.";

    // Shared by the read path (GetAsync) and the write path (BeforeSaveAsync). GetListAsync resolves
    // names in bulk instead, to avoid one query per row.
    private async Task SetEmployeeNameAsync(Ausencia ausencia)
    {
        if (string.IsNullOrEmpty(ausencia.EmployeeName))
        {
            var employee = await employees.GetAsync(ausencia.EmployeeId);
            ausencia.EmployeeName = employee?.ComposeName();
        }
    }
}
