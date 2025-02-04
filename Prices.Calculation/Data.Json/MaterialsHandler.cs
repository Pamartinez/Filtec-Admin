using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Models;

namespace Data.Json
{
    internal class MaterialsHandler(FolderJson confFolderJson)
        : BaseHandlerWithTags<MaterialItem>(confFolderJson, "materiales.json"), IMaterials
    {
    }
}