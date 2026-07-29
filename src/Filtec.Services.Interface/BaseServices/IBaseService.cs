using Filtec.Models.BaseItems;

namespace Filtec.Services.Interface.BaseServices;

public interface IBaseService<T> where T : BaseItem
{
    Task<List<T>> GetListAsync();
    Task<T?> GetAsync(Guid id);
    Task<ServiceResult> AddAsync(T item);
    Task<ServiceResult> UpdateAsync(T item);
    Task<ServiceResult> RemoveAsync(Guid id);
}