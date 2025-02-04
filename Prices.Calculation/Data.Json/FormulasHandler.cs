using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;

namespace Data.Json
{
    internal class FormulasHandler(FolderJson confFolderJson)
        : BaseHandlerWithTags<Models.Formula>( confFolderJson, "formulas.json"), IFormulasHandler
    {
    }
}