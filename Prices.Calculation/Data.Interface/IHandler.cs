using Models;
using System.ComponentModel;

namespace Data.Interface
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public interface IHandler<T> where T : BaseItem
    {
        List<T> GetList();
        T Get(Guid id);
        bool Add(T item);
        bool Update(T item);
        bool Remove(Guid id);
    }
}