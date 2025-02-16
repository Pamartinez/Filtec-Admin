using Data.Interface.Handlers;
using Prices.Calculation.Models;

namespace Data.Interface;

public interface ISearchTagsMaterialsHandler : IBaseSearchTagsFormulasHandler
{
}

public interface ISearchTagsFormulasHandler : IBaseSearchTagsFormulasHandler
{
}

public interface IBaseSearchTagsFormulasHandler : IHandler<SearchTageRelationShip>
{
    List<Guid> GetAllById(Guid id);
    bool Add(Guid id, List<Guid> searchTagIds);
    List<SearchTageRelationShip> GetAll(List<Guid> searchTagIds);
}