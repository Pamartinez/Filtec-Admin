using Models;

namespace Data.Interface
{
    public interface IHandler<T> where  T: BaseItem
    {
        T Get(Guid id);
        bool Add(T product);
        bool Update(T product);
        bool Remove(Guid id);
    }

    public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItemWitTags
    {
        List<T> GetList(List<Guid> tags = null);
        List<Guid> GetAllTag();
    }
}