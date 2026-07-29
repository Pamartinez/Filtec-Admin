using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class AusenciasService(IAusenciasHandler handler, IEmployeesHandler employees, IAccessContext access)
    : BaseService<Ausencia, IAusenciasHandler>(handler, access), IAusenciasService
{
    // Administración is Admin-only, and Editor satisfies CanCreate/CanEdit/CanDelete.
    protected override string? ModuleKey => "ausencias";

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

    public override async Task<ServiceResult> AddAsync(Ausencia ausencia)
    {
        await SetEmployeeNameAsync(ausencia);
        return await base.AddAsync(ausencia);
    }

    public override async Task<ServiceResult> UpdateAsync(Ausencia ausencia)
    {
        await SetEmployeeNameAsync(ausencia);
        return await base.UpdateAsync(ausencia);
    }

    protected override string AddErrorMessage    => "Error al guardar la ausencia.";
    protected override string UpdateErrorMessage => "Error al actualizar la ausencia.";
    protected override string DeleteErrorMessage => "No se pudo eliminar la ausencia.";

    // Populate the transient display name so the saved row shows the employee immediately
    // (EmployeeName is [NotMapped]/[JsonIgnore] — never persisted).
    private async Task SetEmployeeNameAsync(Ausencia ausencia)
    {
        if (string.IsNullOrEmpty(ausencia.EmployeeName))
        {
            var employee = await employees.GetAsync(ausencia.EmployeeId);
            ausencia.EmployeeName = employee?.ComposeName();
        }
    }
}
