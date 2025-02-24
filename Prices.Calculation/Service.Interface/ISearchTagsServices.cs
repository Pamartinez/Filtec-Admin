using Prices.Calculation.Models;
using Services.Interface.BaseServices;

namespace Services.Interface;

public interface ISearchTagsServices : IBaseService<SearchTag>
{
    List<SearchTag> GetList(List<Guid> ids);
}