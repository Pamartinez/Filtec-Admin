using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class PresentacionesHandler(JsonStore store) : HandlerWithTags<Presentacion>(store), IPresentacionesHandler
{
    protected override void ArrangeChildren(Presentacion item)
    {
        base.ArrangeChildren(item);
        item.Discounts = item.Discounts.OrderBy(d => d.FromQuantity).ToList();
    }
}
