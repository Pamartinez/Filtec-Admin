using Data.Interface;
using Data.Json.Dependency;
using Models;

namespace Data.Json;

internal class ProductostHandler(FolderJson confFolderJson)
    : BaseHandlerWithTags<ProductoItem>(confFolderJson, "productos.json"), IProductosHandler
{
}