using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface ISearchTagsServices : IBaseService<SearchTag>
{
    List<SearchTag> GetList(List<Guid> ids);
}