using Data.Interface.Handlers;
using Prices.Calculation.Models.BaseItems;
using Services.Interface.BaseServices;

namespace Services.BaseServices
{
    public class BaseServiceWitTags<T, H>(H handler) : BaseService<T, H>(handler), IBaseServiceWitTags<T>
        where T : BaseItemWithTags
        where H : IHandlerWitTags<T>
    {
        public List<T> GetList(List<Guid> tags)
        {
            var items = Handler.GetList(tags);
            return items;
        }

        public List<Guid> GetAllTags()
        {
            var items = Handler.GetAllTags();
            return items;
        }

    }
}