using System.ComponentModel;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Interface.Handlers;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IHandler<T> where T : BaseItem
{
    List<T> GetList();
    T? Get(Guid id);
    bool Add(T item);
    bool Update(T item);
    bool Remove(Guid id);
}