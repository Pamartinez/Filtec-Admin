using Filtec.Models.BaseItems;

namespace Filtec.Services.Interface.BaseServices;

public interface IBaseServiceWitTags<T> : IBaseService<T> where T : BaseItemWithTags
{
    Task<List<T>> GetListAsync(List<Guid> tags);
    Task<List<Guid>> GetAllTagsAsync();
}