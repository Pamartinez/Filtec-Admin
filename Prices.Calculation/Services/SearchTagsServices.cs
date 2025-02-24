using Data.Interface;
using Prices.Calculation.Models;
using Services.BaseServices;
using Services.Interface;

namespace Services
{
    internal class SearchTagsServices(ISearchTagsHandler handler)
        : BaseService<SearchTag, ISearchTagsHandler>(handler), ISearchTagsServices
    {
        public List<SearchTag> GetList(List<Guid> ids)
        {
            var items = handler.GetList(ids);
            return items;
        }
    }
}
