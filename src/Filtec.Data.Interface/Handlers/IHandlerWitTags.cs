using Filtec.Models.BaseItems;

namespace Filtec.Data.Interface.Handlers;

public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItemWithTags
{
    Task<List<Guid>> GetAllTagsAsync();
    Task<List<T>> GetListAsync(List<Guid> tags);
}