using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class MaterialesService(IMaterialsHandler handler, IAccessContext access)
    : SaveGuardServiceWithTags<Material, IMaterialsHandler>(handler, access), IMaterialesService
{
    public async Task<List<SupplierInfo>> GetSuppliersAsync() => await Handler.GetSuppliersAsync();

    protected override string CanDeleteMessage => "El material no se puede eliminar porque ha sido utilizado.";

    protected override string DuplicateMessage => "Ya existe un material con ese nombre.";
}
