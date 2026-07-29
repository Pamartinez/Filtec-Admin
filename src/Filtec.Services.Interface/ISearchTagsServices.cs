using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface ISearchTagsServices : IBaseService<SearchTag>
{
    Task<List<SearchTag>> GetListAsync(List<Guid> ids);
    Task<List<Guid>> ResolveTagsAsync(List<Guid> existingIds, List<string> newNames);
}