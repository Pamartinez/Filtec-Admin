using Filtec.Models.BaseItems;

namespace Filtec.Data.Interface.Handlers;

public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItemWithTags
{
    List<Guid> GetAllTags();
    List<T> GetList(List<Guid> tags);
}