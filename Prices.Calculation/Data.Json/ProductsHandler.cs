using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Models;

namespace Data.Json;

internal class ProductsHandler(FolderJson confFolderJson)
    : BaseHandlerWithTags<Product>(confFolderJson, "productos.json"), IProductsHandler
{
}