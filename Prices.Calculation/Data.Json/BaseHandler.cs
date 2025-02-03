using System.Text.Json;
using System.Text.Json.Serialization;
using Data.Interface;
using Data.Json.Dependency;
using Library;
using Models;

namespace Data.Json
{
    internal abstract class BaseHandlerWithTags<T> : BaseHandler<T>, IHandlerWitTags<T> where T : BaseItemWitTags
    {
        protected BaseHandlerWithTags(FolderJson confFolderJson, string jsonFileName): base(confFolderJson, jsonFileName)
        {
        }

        public virtual List<T> GetList(List<Guid> tags = null)
        {
            if (tags?.Any() ?? false)
                return Repo.Where(item => item.Tags.Any(tags.Contains)).OrderBy(p => p.Name).ToList();

            return Repo.OrderBy(p => p.Name).ToList();
        }

        public virtual List<Guid> GetAllTag()
        {
            var items = GetList();
            var tags = items.SelectMany(item => item.Tags).Distinct().OrderBy(p=>p).ToList();
            return tags;
        }
    }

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


        public virtual T Get(Guid id)
        {
            var item = Repo.FirstOrDefault(p => p.Id == id);
            return item;
        }

        public virtual bool Add(T item)
        {
            Repo.Add(item);

            Salvar();
            return true;
        }

        public virtual bool Update(T item)
        {
            var index = Repo.FindIndex(p => p.Id == item.Id);
            Repo[index] = item;

            Salvar();
            return true;
        }

        public virtual bool Remove(Guid id)
        {
            var index = Repo.FindIndex(p => p.Id == id);
            Repo.RemoveAt(index);

            Salvar();
            return true;

        }

        private void Salvar()
        {
            var json = Repo.ToJson(Options);
            File.WriteAllText(Path, json);
        }
    }
}