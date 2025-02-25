//using Data.Json.Dependency;
//using Filtec.Data.Interface;
//using Filtec.Data.Json.Handlers;
//using Prices.Calculation.Models;

//namespace Data.Json;


//internal class BaseSearchTagsFormulasHandler(FolderJson confFolderJson, string jsonFileName)
//    : Handler<SearchTageRelationShip>(confFolderJson, jsonFileName), IBaseSearchTagsFormulasHandler
//{
    
//    public bool Add(Guid id, List<Guid> searchTagIds)
//    {
//        Repo.RemoveAll(p => p.Id == id);
//        Repo.AddRange(searchTagIds.Select(p => new SearchTageRelationShip { Id = id, SearchTagId = p }));
//        Save();
//        return true;
//    }

//    public List<Guid> GetAllById(Guid id)
//    {
//        var results = Repo.Where(p => p.Id == id).Select(p=>p.SearchTagId).ToList();
//        return results;
//    }

//    public List<SearchTageRelationShip> GetAll(List<Guid> searchTagIds)
//    {
//        var results = Repo.Where(p => searchTagIds.Contains(p.SearchTagId)).ToList();
//        return results;
//    }
//}