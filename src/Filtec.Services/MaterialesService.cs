using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class MaterialesService(IMaterialsHandler handler, IAccessContext access)
    : BaseServiceWitTags<Material, IMaterialsHandler>(handler, access), IMaterialesService
{
    public async Task<List<SupplierInfo>> GetSuppliersAsync() => await Handler.GetSuppliersAsync();

    // Blocked while any fórmula lists the material as an ingredient (Formulas_Materials).
    public override Task<bool> CanByDeletedAsync(Guid id) => Handler.CanByDeletedAsync(id);

    public override string CanDeleteMessage => "El material no se puede eliminar porque ha sido utilizado.";

    protected override string DuplicateNameMessage => "Ya existe un material con ese nombre.";
}