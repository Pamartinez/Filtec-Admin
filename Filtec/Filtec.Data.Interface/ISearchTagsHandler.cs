using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface ISearchTagsHandler : IHandler<SearchTag>
{
    List<SearchTag> GetList(List<Guid> ids);
}