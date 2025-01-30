using Models;

namespace Data.Interface
{
    public interface IHandler<T> where  T: BaseItem
    {
        T Get(Guid id);
        bool Add(T product);
        bool Update(T product);
        bool Remove(Guid id);
        List<T> GetList(HashSet<string> tags = null);
        List<string> GetAllTag();
    }
}