using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Models;

namespace Data.Json
{
    internal class FormulasHandler(FolderJson confFolderJson)
        : BaseHandlerWithTags<Formula>( confFolderJson, "formulas.json"), IFormulasHandler
    {
    }
}