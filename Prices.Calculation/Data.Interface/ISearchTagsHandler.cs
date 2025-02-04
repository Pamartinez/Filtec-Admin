using Data.Interface.Handlers;
using Models;

namespace Data.Interface;

public interface ISearchTagsHandler : IHandler<SearchTag>
{
    List<SearchTag> GetList(List<Guid> ids);
}