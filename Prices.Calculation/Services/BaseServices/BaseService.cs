using Data.Interface.Handlers;
using Prices.Calculation.Models.BaseItems;
using Services.Interface.BaseServices;

namespace Services.BaseServices;

public class BaseService<T, H>(H handler) : IBaseService<T>
    where T : BaseItem
    where H : IHandler<T>
{
    public readonly H Handler = handler;

    public List<T> GetList()
    {
        var items = Handler.GetList();
        return items;
    }

    public virtual T Get(Guid id)
    {
        var item = Handler.Get(id);
        return item;
    }

    public virtual bool Add(T item)
    {
        var result = Handler.Add(item);
        return result;
    }
    public virtual bool Update(T item)
    {
        var result = Handler.Update(item);
        return result;
    }

    public virtual bool Remove(Guid id)
    {
        var result = Handler.Remove(id);
        return result;
    }
}