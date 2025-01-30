using Models;

namespace Services.Interface
{
    public interface IBaseService<T> where T : BaseItem
    {
        T Get(Guid id);
        bool Add(T item);
        bool Update(T item);
        bool Remove(Guid id);
        List<T> GetList(HashSet<string> tags = null);
        List<string> GetAllTag();
    }
}