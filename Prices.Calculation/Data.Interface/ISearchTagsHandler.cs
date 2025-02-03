using Models;

namespace Data.Interface;

public interface ISearchTagsHandler : IHandler<SearchTags>
{
    List<SearchTags> GetList(List<Guid> ids);
}