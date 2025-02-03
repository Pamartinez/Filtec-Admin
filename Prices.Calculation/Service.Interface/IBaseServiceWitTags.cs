using Models;

namespace Services.Interface
{
    public interface IBaseServiceWitTags<T> where T : BaseItemWitTags
    {
        T Get(Guid id);
        bool Add(T item);
        bool Update(T item);
        bool Remove(Guid id);
        List<T> GetList(List<Guid> tags = null);
        List<Guid> GetAllTag();
    }
}