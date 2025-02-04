using Data.Interface.Handlers;
using Models;
using Services.Interface;

namespace Services
{
    internal class BaseServiceWitTags<T, H>(H handler) : BaseService<T,H>(handler) , IBaseServiceWitTags<T>
        where T : BaseItem
        where H : IHandlerWitTags<T>
    {
        public List<T> GetList(List<Guid> tags)
        {
            var items = Handler.GetList(tags);
            return items;
        }
    }
}