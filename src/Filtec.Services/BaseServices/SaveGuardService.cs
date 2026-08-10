using Filtec.Data.Interface.Handlers;
using Filtec.Models.BaseItems;
using Filtec.Services.Interface;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.BaseServices;

/// <summary>
/// A <see cref="BaseService{T,H}"/> whose handler offers save guards. Derive from this instead of
/// <c>BaseService</c> and the guards run; supply only the two messages.
/// <para>
/// The constraint is the opt-in: <c>H : ISaveGuardHandler&lt;T&gt;</c> cannot be satisfied unless the
/// entity's handler interface declares the guards, so the two halves cannot be wired independently. The
/// remaining gap — a handler that offers guards while its service stays on plain <c>BaseService</c>, so
/// nothing ever calls them — is what <c>SaveGuardDriftTests</c> covers.
/// </para>
/// <para>
/// No negation at the handler boundary: both handler guards return true = permitted. The service-side
/// <see cref="BaseService{T,H}.CanAddUpdateAsync"/> is the one exception — it returns <c>null</c> to
/// permit so it composes with the access guards, which is where the message comes from.
/// </para>
/// </summary>
public class SaveGuardService<T, H>(H handler, IAccessContext access)
    : BaseService<T, H>(handler, access)
    where T : BaseItem
    where H : ISaveGuardHandler<T>
{
    protected override async Task<ServiceResult?> CanAddUpdateAsync(T item)
    {
        // Assigned back, not just compared: the stored value is what the SQL predicate and the UNIQUE
        // indexes compare, and `=` ignores trailing blanks but not leading ones. Trimming the column
        // instead (LTRIM/RTRIM) would make the predicate non-SARGable. Harmless for an entity whose key
        // is not the name — Ausencias' Name is "" going in and "" coming out.
        item.Name = item.Name?.Trim() ?? "";

        // No "empty name means skip the guard" short-circuit any more: it existed so a blank field
        // reported [Required] rather than "already exists", but it also skipped the guard for every
        // entity whose Name is always empty — which is exactly Ausencias. The entity's own
        // SqlCanAddUpdate is the whole rule now, and all six name-keyed modals mark Nombre Required.
        return await Handler.CanAddUpdateAsync(item) ? null : ServiceResult.Fail(DuplicateMessage);
    }

    protected override Task<bool> CanBeDeletedAsync(Guid id) => Handler.CanBeDeletedAsync(id);
}

/// <summary>
/// The guarded service plus tag filtering — a third link in the chain rather than a twin of
/// <see cref="SaveGuardService{T,H}"/>, so the two forwards above are written once. C# allows a derived
/// generic to ADD constraints, which is what makes the chain possible.
/// <para>
/// Tags therefore imply guards. That costs nothing: all six tagged entities have a uniqueness rule, and
/// one that did not would declare <c>SqlCanAddUpdate =&gt; ""</c> and always permit.
/// </para>
/// </summary>
public class SaveGuardServiceWithTags<T, H>(H handler, IAccessContext access)
    : SaveGuardService<T, H>(handler, access), IBaseServiceWitTags<T>
    where T : BaseItemWithTags
    where H : IHandlerWitTags<T>, ISaveGuardHandler<T>
{
    // virtual, not plain: FormulasService and PresentacionesService both enrich the rows they return
    // (ingredient prices / formula+packing costs). They used to declare `new`, which only shadows —
    // reaching one of them through this base type would then call straight through to the handler and
    // hand back rows with Cost = 0. Overriding means there is one entry point regardless of the
    // reference type.
    public virtual async Task<List<T>> GetListAsync(List<Guid> tags)
        => await Handler.GetListAsync(tags);

    public async Task<List<Guid>> GetAllTagsAsync()
        => await Handler.GetAllTagsAsync();
}
