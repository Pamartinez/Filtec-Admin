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

    public virtual async Task<ServiceResult> AddAsync(T item)
        => await Access.DenyCreateAsync(ModuleKey)
        ?? await DuplicateNameAsync(item)
        ?? (await Handler.AddAsync(item) ? ServiceResult.Ok() : ServiceResult.Fail(AddErrorMessage));

    public virtual async Task<ServiceResult> UpdateAsync(T item)
        => await Access.DenyEditAsync(ModuleKey)
        ?? await DuplicateNameAsync(item)
        ?? (await Handler.UpdateAsync(item) ? ServiceResult.Ok() : ServiceResult.Fail(UpdateErrorMessage));

    public virtual async Task<ServiceResult> RemoveAsync(Guid id)
    {
        var denied = await Access.DenyDeleteAsync(ModuleKey);
        if (denied is not null) return denied;

        if (!await CanByDeletedAsync(id))
            return ServiceResult.Fail(CanDeleteMessage);

        var ok = await Handler.RemoveAsync(id);
        return ok ? ServiceResult.Ok() : ServiceResult.Fail(DeleteErrorMessage);
    }

    /// <summary>
    /// Whether the record is free of references from other modules. Override where another table
    /// points at this one — see the dependency map in <c>doc/27-service-layer.md</c>.
    /// </summary>
    public virtual Task<bool> CanByDeletedAsync(Guid id) => Task.FromResult(true);

    /// <summary>
    /// Menu key of the module these records belong to, when the module itself is restricted
    /// (Empleados/Ausencias). Editor and Viewer satisfy CanCreate/CanEdit but must not reach those,
    /// so the verb check alone is not enough. <c>null</c> for modules everyone may open.
    /// </summary>
    protected virtual string? ModuleKey => null;

    /// <summary>
    /// Error to return when another record already carries this name. <c>null</c> means the module
    /// permits duplicates.
    /// </summary>
    protected virtual string? DuplicateNameMessage => null;

    /// <summary>
    /// Case-insensitive name uniqueness. Compares against the full list rather than a dedicated
    /// handler query so the rule holds identically on SQL and JSON; writes are rare and every list
    /// view already loads the same rows.
    /// </summary>
    private async Task<ServiceResult?> DuplicateNameAsync(T item)
    {
        if (DuplicateNameMessage is null) return null;

        var name = item.Name?.Trim() ?? "";
        // An empty name is the form's rule to enforce, not this one — otherwise the user gets
        // "already exists" for a field they simply left blank.
        if (name.Length == 0) return null;

        var all = await Handler.GetListAsync() ?? [];
        var clash = all.Any(other => other.Id != item.Id
            && string.Equals(other.Name?.Trim(), name, StringComparison.OrdinalIgnoreCase));

        return clash ? ServiceResult.Fail(DuplicateNameMessage) : null;
    }

    public virtual string CanDeleteMessage      => "El registro no se puede eliminar porque ha sido utilizado.";
    protected virtual string AddErrorMessage    => "Error al guardar el registro.";
    protected virtual string UpdateErrorMessage => "Error al actualizar el registro.";
    protected virtual string DeleteErrorMessage => "Error al eliminar el registro.";
}
