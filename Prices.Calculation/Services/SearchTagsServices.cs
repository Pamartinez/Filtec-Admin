using Data.Interface;
using Models;
using Services.BaseServices;
using Services.Interface;

namespace Services
{
    internal class SearchTagsServices(ISearchTagsHandler handler)
        : BaseService<SearchTag, ISearchTagsHandler>(handler), ISearchTagsServices
    {
    }
}
