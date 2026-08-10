using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface ISearchTagsHandler : ISaveGuardHandler<SearchTag>
{
    Task<List<SearchTag>> GetListAsync(List<Guid> ids);
}
