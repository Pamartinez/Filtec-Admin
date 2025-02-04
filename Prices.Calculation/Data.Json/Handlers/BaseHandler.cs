using System.Text.Json;
using System.Text.Json.Serialization;
using Data.Interface.Handlers;
using Data.Json.Dependency;
using Library;
using Models.BaseItems;

namespace Data.Json.Handlers
{
    internal abstract class BaseHandler<T> : IHandler<T> where T : BaseItem
    {
        internal List<T> Repo { get; }
        private string Path { get; }
        private JsonSerializerOptions Options { get; }

        protected BaseHandler(FolderJson confFolderJson, string jsonFileName)
        {
            Path = System.IO.Path.Combine(confFolderJson.Path, jsonFileName);

            if (File.Exists(Path))
            {
                var json = File.ReadAllText(Path);
                Repo = json.ToFromJson<List<T>>();
            }
            else
            {
                Repo = new List<T>();
            }
            Options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
                WriteIndented = true,
                IgnoreReadOnlyFields = true
            };
        }

        public virtual List<T> GetList()
        {
            return Repo.OrderBy(p => p.Name).ToList();
        }


        public virtual T? Get(Guid id)
        {
            var item = Repo.FirstOrDefault(p => p.Id == id);
            return item;
        }

        public virtual bool Add(T item)
        {
            item.Id = Guid.NewGuid();
            Repo.Add(item);

            Save();
            return true;
        }

        public virtual bool Update(T item)
        {
            var index = Repo.FindIndex(p => p.Id == item.Id);
            Repo[index] = item;

            Save();
            return true;
        }

        public virtual bool Remove(Guid id)
        {
            Repo.RemoveAll(p => p.Id == id);

            Save();
            return true;

        }

        internal void Save()
        {
            var json = Repo.ToJson(Options);
            File.WriteAllText(Path, json);
        }
    }
}