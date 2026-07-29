using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Filtec.Data.Interface.Handlers;
using Filtec.Data.Json.Dependency;
using Filtec.Models.BaseItems;
using Filtec.Library;

namespace Filtec.Data.Json.Handlers;

public abstract class Handler<T> : IHandler<T> where T : BaseItem
{
    internal List<T> Repo { get; }
    private string Path { get; }
    private JsonSerializerOptions Options { get; }

    protected Handler(FolderJson confFolderJson, string jsonFileName)
    {
        Path = System.IO.Path.Combine(confFolderJson.Path, jsonFileName);

        try
        {
            if (File.Exists(Path))
            {
                var json = File.ReadAllText(Path);
                Repo = json.ToFromJson<List<T>>();
            }
            else
            {
                Repo = new List<T>();
            }
        }
        catch (Exception ex)
        {
            Repo = new List<T>();
        }

        Options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
            WriteIndented = true,
            IgnoreReadOnlyFields = true,
            TypeInfoResolver = new CustomJsonTypeInfoResolver()
        };
    }

    // The store is a file-backed in-memory list, so the real work is synchronous. These stay
    // protected: the public surface is async-only (IHandler), and only subclasses need them.
    protected virtual List<T> GetList()
    {
        return Repo.OrderBy(p => p.Name).ToList();
    }

    protected virtual T? Get(Guid id)
    {
        var item = Repo.FirstOrDefault(p => p.Id == id);
        return item;
    }

    protected virtual bool Add(T item)
    {
        item.Id = Guid.NewGuid();
        item.CreateDateTime = item.UpdateDateTime = DateTime.UtcNow;
        Repo.Add(item);

        Save();
        return true;
    }

    protected virtual bool Update(T item)
    {
        var index = Repo.FindIndex(p => p.Id == item.Id);
        // An unknown id used to index Repo[-1] and throw ArgumentOutOfRangeException, tearing down the
        // circuit. SQL's UPDATE simply affects 0 rows and reports false; match that.
        if (index < 0) return false;

        item.UpdateDateTime = DateTime.UtcNow;
        Repo[index] = item;

        Save();
        return true;
    }

    protected virtual bool Remove(Guid id)
    {
        // Report what actually happened, as the SQL backend does — an unconditional true made a
        // delete of an already-gone record look successful.
        if (Repo.RemoveAll(p => p.Id == id) == 0) return false;

        Save();
        return true;
    }

    public virtual Task<List<T>> GetListAsync() => Task.FromResult(GetList());
    public virtual Task<T?> GetAsync(Guid id) => Task.FromResult(Get(id));
    public virtual Task<bool> AddAsync(T item) => Task.FromResult(Add(item));
    public virtual Task<bool> UpdateAsync(T item) => Task.FromResult(Update(item));
    public virtual Task<bool> RemoveAsync(Guid id) => Task.FromResult(Remove(id));

    internal void Save()
    {
        var json = Repo.ToJson(Options);
        File.WriteAllText(Path, json);
    }
}

public class CustomJsonTypeInfoResolver : DefaultJsonTypeInfoResolver
{
    public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
    {
        var jsonTypeInfo = base.GetTypeInfo(type, options);

        if (jsonTypeInfo?.Kind == JsonTypeInfoKind.Object)
        {
            foreach (var property in jsonTypeInfo.Properties)
            {
                if(property.Order == 0)
                    property.Order = int.MaxValue;
            }
        }

        return jsonTypeInfo;
    }
}