using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface ISearchTagsHandler : IHandler<SearchTag>
{
    Task<List<SearchTag>> GetListAsync(List<Guid> ids);
}