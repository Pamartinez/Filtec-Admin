using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Models;

namespace Data.Json;

internal class ProductostHandler(FolderJson confFolderJson)
    : BaseHandlerWithTags<ProductoItem>(null , confFolderJson, "productos.json"), IProductosHandler
{
}