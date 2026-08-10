using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class PackingService(IPackingHandler handler, IAccessContext access)
    : SaveGuardServiceWithTags<Packing, IPackingHandler>(handler, access), IPackingServices
{
    public async Task<List<SupplierInfo>> GetSuppliersAsync() => await Handler.GetSuppliersAsync();

    protected override string CanDeleteMessage =>
        "El empaque no se puede eliminar porque está siendo utilizado en una presentación.";

    protected override string DuplicateMessage => "Ya existe un empaque con ese nombre.";
}
