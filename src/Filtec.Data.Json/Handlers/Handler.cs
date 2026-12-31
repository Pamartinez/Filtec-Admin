using Filtec.Data.Interface.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Json.Handlers;

/// <summary>The JSON counterpart of the SQL <c>Handler&lt;T&gt;</c>; behaviour follows that class.</summary>
internal abstract class Handler<T>(JsonStore store) : IHandler<T> where T : BaseItem
{
    protected static readonly StringComparer NameComparer = StringComparer.CurrentCultureIgnoreCase;

    protected JsonStore Store { get; } = store;

    public virtual Task<List<T>> GetListAsync()
        => Task.FromResult(Arranged(Store.Load<T>()));

    public virtual Task<T?> GetAsync(Guid id)
        => Task.FromResult(Arranged(Store.Load<T>().Where(item => item.Id == id)).FirstOrDefault());

    public virtual Task<bool> AddAsync(T item)
        => Task.FromResult(Store.Write(session =>
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.UtcNow;
            Prepare(item);
            session.Modify<T>().Add(item);
        }));

    public virtual Task<bool> UpdateAsync(T item)
    {
        var found = false;
        var saved = Store.Write(session =>
        {
            var index = session.Table<T>().FindIndex(other => other.Id == item.Id);
            if (index < 0) return;

            var table = session.Modify<T>();
            item.CreateDateTime = table[index].CreateDateTime;
            item.UpdateDateTime = DateTime.UtcNow;
            Prepare(item);
            table[index] = item;
            found = true;
        });
        return Task.FromResult(saved && found);
    }

    // True even when nothing matched, as the SQL delete reports.
    public virtual Task<bool> RemoveAsync(Guid id)
        => Task.FromResult(Store.Write(session =>
        {
            session.Modify<T>().RemoveAll(item => item.Id == id);
            Cascade(session, id);
        }));

    public Task<bool> CanAddUpdateAsync(T item)
        => Task.FromResult(!Store.Load<T>().Any(other => other.Id != item.Id && Clashes(other, item)));

    public Task<bool> CanBeDeletedAsync(Guid id)
        => Task.FromResult(!Store.Read(session => IsReferenced(session, id)));

    /// <summary>Same unique key. Name unless the entity says otherwise; SQL's <c>=</c> ignores case and trailing blanks.</summary>
    protected virtual bool Clashes(T existing, T item)
        => NameComparer.Equals(existing.Name.TrimEnd(), item.Name.TrimEnd());

    protected virtual bool IsReferenced(JsonSession session, Guid id) => false;

    /// <summary>Removes what the SQL delete removes alongside the row.</summary>
    protected virtual void Cascade(JsonSession session, Guid id) { }

    /// <summary>Applied to an item about to be saved.</summary>
    protected virtual void Prepare(T item) { }

    /// <summary>Puts an item's child collections in the order the SQL handler selects them.</summary>
    protected virtual void ArrangeChildren(T item) { }

    protected virtual IEnumerable<T> Sort(IEnumerable<T> items) => items.OrderBy(item => item.Name, NameComparer);

    protected List<T> Arranged(IEnumerable<T> items)
    {
        var list = Sort(items).ToList();
        list.ForEach(ArrangeChildren);
        return list;
    }
}
