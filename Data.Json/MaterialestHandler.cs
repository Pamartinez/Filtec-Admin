using Data.Interface;
using Data.Json.Dependency;
using Models;

namespace Data.Json
{
    internal class MaterialestHandler(FolderJson confFolderJson)
        : BaseHandler<MaterialItem>(confFolderJson, "materiales.json"), IMateriales
    {
    }
}