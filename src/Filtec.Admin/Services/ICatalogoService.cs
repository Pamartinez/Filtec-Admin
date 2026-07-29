using Filtec.Admin.Models;

namespace Filtec.Admin.Services;

public interface ICatalogoService
{
    Task<List<CatalogItem>> GetListAsync(List<Guid> tagIds);

    /// <summary>Loads the full, fully-priced read-only detail for a catalog row.</summary>
    Task<CatalogDetail?> GetDetailAsync(CatalogItem item);
}
