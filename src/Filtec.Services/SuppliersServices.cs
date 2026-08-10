using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class SuppliersServices(ISuppliersHandler handler, IAccessContext access)
    : SaveGuardServiceWithTags<Supplier, ISuppliersHandler>(handler, access), ISuppliersServices
{
    public async Task<List<Supplier>> GetByIdsAsync(List<Guid> ids) => !ids.Any() ? [] : await Handler.GetByIdsAsync(ids);

    // The three referrer handlers are gone from the constructor. The guard is one read inside
    // SuppliersHandler now — three link tables in a single statement on SQL, three sibling files on JSON.

    protected override string CanDeleteMessage => "El proveedor está siendo utilizado y no puede eliminarse.";

    protected override string DuplicateMessage => "Ya existe un proveedor con ese nombre.";
}
