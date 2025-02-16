using System.ComponentModel;
using Prices.Calculation.Models.BaseItems;

namespace Data.Interface.Handlers
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public interface IHandler<T> where T : BaseItem
    {
        List<T> GetList();
        T? Get(Guid id);
        bool Add(T item);
        bool Update(T item);
        bool Remove(Guid id);
    }
}