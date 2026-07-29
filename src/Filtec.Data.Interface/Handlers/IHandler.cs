using System.ComponentModel;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Interface.Handlers;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IHandler<T> where T : BaseItem
{
    Task<List<T>> GetListAsync();
    Task<T?> GetAsync(Guid id);
    Task<bool> AddAsync(T item);
    Task<bool> UpdateAsync(T item);
    Task<bool> RemoveAsync(Guid id);
}