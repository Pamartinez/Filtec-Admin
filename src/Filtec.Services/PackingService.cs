using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class PackingService(IPackingHandler handler, IAccessContext access)
    : BaseServiceWitTags<Packing, IPackingHandler>(handler, access), IPackingServices
{
    public async Task<List<SupplierInfo>> GetSuppliersAsync() => await Handler.GetSuppliersAsync();

    // Blocked while any presentación points at the empaque (Presentaciones.PackingId) — both data
    // sources answer that from the handler.
    public override Task<bool> CanByDeletedAsync(Guid id) => Handler.CanBeDeletedAsync(id);

    public override string CanDeleteMessage =>
        "El empaque no se puede eliminar porque está siendo utilizado en una presentación.";

    protected override string DuplicateNameMessage => "Ya existe un empaque con ese nombre.";
}
