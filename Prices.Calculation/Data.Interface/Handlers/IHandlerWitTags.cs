using Models;

namespace Data.Interface.Handlers;

public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItem
{
    List<T> GetList(List<Guid> tags);
}