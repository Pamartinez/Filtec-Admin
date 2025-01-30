using Data.Interface;
using Data.Json.Dependency;

namespace Data.Json
{
    internal class FormulasHandler(FolderJson confFolderJson)
        : BaseHandler<Models.Formula>(confFolderJson, "formulas.json"), IFormulasHandler
    {
    }
}