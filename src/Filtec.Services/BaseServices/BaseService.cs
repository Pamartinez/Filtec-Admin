using Filtec.Data.Interface.Handlers;
using Filtec.Models.BaseItems;
using Filtec.Services.Interface;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.BaseServices;

public class BaseService<T, H>(H handler, IAccessContext access) : IBaseService<T>
    where T : BaseItem
    where H : IHandler<T>
{
    public readonly H Handler = handler;
    protected readonly IAccessContext Access = access;

    public virtual async Task<List<T>> GetListAsync()
        => await Handler.GetListAsync();

    public virtual async Task<T?> GetAsync(Guid id)
        => await Handler.GetAsync(id);

    // Both write paths are written once, here. A service customises them through the hooks below —
    // CanAddUpdateAsync for a rule, BeforeSaveAsync for a pre-write step — and should NOT override
    // AddAsync/UpdateAsync unless it genuinely needs a different shape. Overriding them was how the
    // Ausencias uniqueness rule ended up re-implementing the access check and the write mapping.
    public virtual async Task<ServiceResult> AddAsync(T item)
    {
        var denied = await Access.DenyCreateAsync(ModuleKey) ?? await CanAddUpdateAsync(item);
        if (denied is not null) return denied;

        await BeforeSaveAsync(item);

        return await Handler.AddAsync(item) ? ServiceResult.Ok() : ServiceResult.Fail(AddErrorMessage);
    }

    public virtual async Task<ServiceResult> UpdateAsync(T item)
    {
        var denied = await Access.DenyEditAsync(ModuleKey) ?? await CanAddUpdateAsync(item);
        if (denied is not null) return denied;

        await BeforeSaveAsync(item);

        return await Handler.UpdateAsync(item) ? ServiceResult.Ok() : ServiceResult.Fail(UpdateErrorMessage);
    }

    public virtual async Task<ServiceResult> RemoveAsync(Guid id)
    {
        var denied = await Access.DenyDeleteAsync(ModuleKey);
        if (denied is not null) return denied;

        // CanBeDeletedAsync runs a read, and reads throw now (Handler.ExecuteAsync). Deletes are
        // triggered straight from the table with no try/catch of their own, so it is converted to a
        // failed ServiceResult here — which the caller already knows how to show.
        try
        {
            if (!await CanBeDeletedAsync(id))
                return ServiceResult.Fail(CanDeleteMessage);
        }
        catch (Exception)
        {
            // Refusing on an unreadable precondition is the safe direction: never delete a record we
            // could not prove is unreferenced.
            return ServiceResult.Fail(DeleteErrorMessage);
        }

        var ok = await Handler.RemoveAsync(id);
        return ok ? ServiceResult.Ok() : ServiceResult.Fail(DeleteErrorMessage);
    }

    /// <summary>
    /// Whether the record is free of references from other modules. <c>true</c> = PERMITTED, as everywhere
    /// else — never negate it.
    /// <para>
    /// Both guards default permissive here and are overridden once, in
    /// <c>SaveGuardService</c>, which forwards to the handler. Staying on this class is therefore the
    /// opt-out, and the only opt-in is deriving that one. See <c>doc/27-service-layer.md</c>.
    /// </para>
    /// </summary>
    protected virtual Task<bool> CanBeDeletedAsync(Guid id) => Task.FromResult(true);

    /// <summary>
    /// The save-time rule for this entity: <c>null</c> = PERMITTED, a failed <see cref="ServiceResult"/>
    /// = refused, carrying the message the user sees.
    /// <para>
    /// <b>Note the two conventions.</b> This one returns <c>null</c> to permit, matching
    /// <c>Access.DenyCreateAsync</c>/<c>DenyEditAsync</c> so all three compose with <c>??</c> in the
    /// write paths above. Its sibling <see cref="CanBeDeletedAsync"/> still returns <c>true</c> to
    /// permit, because a delete guard has nothing entity-specific to say. Deliberate, not drift.
    /// </para>
    /// <para>
    /// Returning a result rather than a <c>bool</c> is what lets an entity own both its key and its
    /// message: <c>SaveGuardService</c> overrides this once for the six name-keyed entities, and
    /// Ausencias reaches the same override with a completely different key. Before this, a service with
    /// a non-name rule had to override <see cref="AddAsync"/> and <see cref="UpdateAsync"/> instead.
    /// </para>
    /// </summary>
    protected virtual Task<ServiceResult?> CanAddUpdateAsync(T item) => Task.FromResult<ServiceResult?>(null);

    /// <summary>
    /// Last chance to touch the item before it is written — runs after the guards, so nothing is
    /// enriched that is about to be refused. Default does nothing.
    /// <para>
    /// Exists so a service with a pre-write step does not have to override <see cref="AddAsync"/> and
    /// <see cref="UpdateAsync"/> for it. <c>AusenciasService</c> is the one user: it fills the
    /// <c>[NotMapped]</c> <c>EmployeeName</c> so the saved row shows a name without a reload.
    /// </para>
    /// </summary>
    protected virtual Task BeforeSaveAsync(T item) => Task.CompletedTask;

    /// <summary>
    /// Menu key of the module these records belong to, when the module itself is restricted
    /// (Empleados/Ausencias). Editor and Viewer satisfy CanCreate/CanEdit but must not reach those,
    /// so the verb check alone is not enough. <c>null</c> for modules everyone may open.
    /// </summary>
    protected virtual string? ModuleKey => null;

    /// <summary>
    /// Error shown when another record already holds this entity's unique key. Message text only — it is
    /// NOT the switch; overriding <see cref="CanAddUpdateAsync"/> is, exactly as overriding
    /// <see cref="CanBeDeletedAsync"/> is the switch for the delete guard.
    /// <para>
    /// Not <c>DuplicateNameMessage</c> any more: the key is the name for most entities but not for all,
    /// and Ausencias' message talks about a date.
    /// </para>
    /// </summary>
    protected virtual string DuplicateMessage => "Ya existe un registro con ese nombre.";

    protected virtual string CanDeleteMessage   => "El registro no se puede eliminar porque ha sido utilizado.";
    protected virtual string AddErrorMessage    => "Error al guardar el registro.";
    protected virtual string UpdateErrorMessage => "Error al actualizar el registro.";
    protected virtual string DeleteErrorMessage => "Error al eliminar el registro.";
}
