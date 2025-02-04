using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;

namespace Data.Json
{
    internal class FormulasHandler(FolderJson confFolderJson, ISearchTagsFormulasHandler searchTagsFormulasHandler)
        : BaseHandlerWithTags<Models.Formula>(searchTagsFormulasHandler, confFolderJson, "formulas.json"), IFormulasHandler
    {
    }
}