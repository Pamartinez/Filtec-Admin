using Models;

namespace Data.Interface;

public interface ISearchTagsMaterialsHandler : IBaseSearchTagsFormulasHandler
{
}

public interface ISearchTagsFormulasHandler : IBaseSearchTagsFormulasHandler
{
}

public interface IBaseSearchTagsFormulasHandler : IHandler<SearchTageRelationShip>
{
    bool Add(Guid id, List<Guid> searchTagIds);
    List<SearchTageRelationShip> GetAll(List<Guid> searchTagIds);
}