using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class SearchTagsServices(ISearchTagsHandler handler)
    : BaseService<SearchTag, ISearchTagsHandler>(handler), ISearchTagsServices
{
    public List<SearchTag> GetList(List<Guid> ids)
    {
        var items = handler.GetList(ids);
        return items;
    }
}