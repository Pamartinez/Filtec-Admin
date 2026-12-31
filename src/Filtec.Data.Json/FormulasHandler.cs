using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class FormulasHandler(JsonStore store) : HandlerWithTags<Formula>(store), IFormulasHandler
{
    public Task<List<Formula>> GetByMaterialIdAsync(Guid materialId)
        => Task.FromResult(Arranged(
            Store.Load<Formula>().Where(f => f.Materials.Any(m => m.MaterialId == materialId))));

    protected override bool IsReferenced(JsonSession session, Guid id)
        => session.Table<Presentacion>().Any(p => p.FormulaId == id);

    protected override void ArrangeChildren(Formula item)
    {
        base.ArrangeChildren(item);
        item.Materials = item.Materials.OrderBy(m => m.MaterialId).ToList();
    }
}
