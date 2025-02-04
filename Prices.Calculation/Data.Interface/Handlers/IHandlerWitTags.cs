using Models.BaseItems;

namespace Data.Interface.Handlers;

public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItemWithTags
{
    List<T> GetList(List<Guid> tags);
    List<Guid> GetAllTags();
}