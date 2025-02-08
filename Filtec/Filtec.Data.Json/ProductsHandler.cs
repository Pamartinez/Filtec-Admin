using Data.Json.Dependency;
using Data.Json.Handlers;
using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class ProductsHandler(FolderJson confFolderJson)
    : BaseHandlerWithTags<Product>(confFolderJson, "productos.json"), IProductsHandler
{
}