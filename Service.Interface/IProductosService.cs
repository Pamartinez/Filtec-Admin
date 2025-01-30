using Models;

namespace Services.Interface;

public interface IProductosService : IBaseService<ProductoItem>
{
    List<ProductoItem> GetListWithPrices(HashSet<string> tags);
}