using Data.Interface;
using Models;
using Services.Interface;

namespace Services
{
    internal class BaseServiceWitTags<T, H>(H handler) : IBaseServiceWitTags<T>
        where T : BaseItemWitTags
        where H : IHandlerWitTags<T>
    {
        internal readonly H Handler = handler;

        public List<T> GetList(List<Guid> tags = null)
        {
            var items = Handler.GetList(tags);
            return items;
        }

        public virtual T Get(Guid id)
        {
            var item = Handler.Get(id);
            return item;
        }

        public virtual bool Add(T item)
        {
            item.Id = Guid.NewGuid();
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

        public List<Guid> GetAllTag()
        {
            return Handler.GetAllTag();
        }
    }
}