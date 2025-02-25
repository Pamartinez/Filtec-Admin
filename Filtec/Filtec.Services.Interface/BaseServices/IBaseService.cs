using Filtec.Models.BaseItems;

namespace Filtec.Services.Interface.BaseServices;

public interface IBaseService<T> where T : BaseItem
{
    List<T> GetList();
    T Get(Guid id);
    bool Add(T item);
    bool Update(T item);
    bool Remove(Guid id);
}