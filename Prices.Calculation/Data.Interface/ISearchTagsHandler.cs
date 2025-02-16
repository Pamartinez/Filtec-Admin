using Data.Interface.Handlers;
using Prices.Calculation.Models;

namespace Data.Interface;

public interface ISearchTagsHandler : IHandler<SearchTag>
{
    List<SearchTag> GetList(List<Guid> ids);
}