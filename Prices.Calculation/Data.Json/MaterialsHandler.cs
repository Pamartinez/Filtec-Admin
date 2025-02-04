using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Models;

namespace Data.Json
{
    internal class MaterialsHandler(FolderJson confFolderJson, ISearchTagsMaterialsHandler searchTagsMaterialsHandler)
        : BaseHandlerWithTags<MaterialItem>(searchTagsMaterialsHandler, confFolderJson, "materiales.json"), IMaterials
    {
    }
}