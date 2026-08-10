using System.ComponentModel;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Interface.Handlers;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IHandler<T> where T : BaseItem
{
    Task<List<T>> GetListAsync();
    Task<T?> GetAsync(Guid id);
    Task<bool> AddAsync(T item);
    Task<bool> UpdateAsync(T item);
    Task<bool> RemoveAsync(Guid id);
}

/// <summary>
/// Opt-in save guards, declared by the per-entity interface of any entity that has one. Both return
/// <c>true</c> = PERMITTED.
/// <para>
/// Each guard is a single read the handler owns — one SQL statement — so no handler needs another
/// handler injected. That is the whole point: composing a delete guard out of other handlers made the
/// JSON container circular (Suppliers needs Materials, Packing and Products, all three of which
/// already inject ISuppliersHandler). See <c>doc/27-service-layer.md</c>.
/// </para>
/// </summary>
public interface ISaveGuardHandler<T> : IHandler<T> where T : BaseItem
{
    /// <summary>
    /// True when the item's unique key is free. The whole item is passed rather than a name, because
    /// the key is not always the name: Materiales and the other five tagged entities key on
    /// <c>Name</c>, Ausencias on <c>(EmployeeId, Date)</c>, Empleados on the cédula's digits. Each
    /// handler's uniqueness statement names the columns it needs and the parameters bind by property.
    /// <para>
    /// Expects any trimming to have happened already — <c>SaveGuardService</c> does it for the
    /// name-keyed entities.
    /// </para>
    /// </summary>
    Task<bool> CanAddUpdateAsync(T item);

    /// <summary>True when nothing references the row.</summary>
    Task<bool> CanBeDeletedAsync(Guid id);
}
