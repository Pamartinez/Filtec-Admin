using Filtec.Models.BaseItems;

namespace Filtec.Data.Json.Store;

/// <summary>One operation's view of the files. Each table is read once; only modified tables are written.</summary>
internal sealed class JsonSession(JsonStore store)
{
    private readonly Dictionary<Type, object> _tables = [];
    private readonly Dictionary<string, Func<string>> _modified = [];

    public List<T> Table<T>() where T : BaseItem
    {
        if (!_tables.TryGetValue(typeof(T), out var table))
            _tables[typeof(T)] = table = store.ReadFile<T>();

        return (List<T>)table;
    }

    /// <summary>The table, marked to be saved.</summary>
    public List<T> Modify<T>() where T : BaseItem
    {
        var table = Table<T>();
        _modified[store.PathOf(typeof(T))] = () => JsonStore.Serialize(table);
        return table;
    }

    // Every temp file is written before any original is replaced, so a failed serialization or a full
    // disk leaves a cascade untouched rather than half applied.
    public void Commit()
    {
        foreach (var (path, content) in _modified)
            File.WriteAllText(path + ".tmp", content());

        foreach (var path in _modified.Keys)
            File.Move(path + ".tmp", path, overwrite: true);
    }
}
