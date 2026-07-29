using AntDesign;
using Filtec.Models.BaseItems;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Components;

namespace Filtec.Admin.Components.BaseList;

/// <summary>
/// Shared plumbing for module list pages: loading, selection, delete and add/update
/// list-state sync. A concrete list only supplies its columns + markup and implements
/// <see cref="LoadItemsAsync"/> / <see cref="DeleteItemAsync"/>. Mirrors how
/// <c>ModalBase&lt;TEntity,TModel&gt;</c> backs every modal.
/// </summary>
public abstract class ListBase<T> : ComponentBase where T : BaseItem
{
    [Inject] protected MessageService Message { get; set; } = default!;

    protected List<T> _items = [];
    protected T? _selected;
    protected bool _loading = true;

    protected override async Task OnInitializedAsync() => await LoadDataAsync();

    /// <summary>Loads the rows for this list (typically a service call).</summary>
    protected abstract Task<List<T>> LoadItemsAsync();

    /// <summary>Deletes one row (typically a service call returning a <see cref="ServiceResult"/>).</summary>
    protected abstract Task<ServiceResult> DeleteItemAsync(T item);

    protected virtual string LoadErrorMessage => "Error al cargar los registros.";
    protected virtual string DeleteErrorMessage => "No se pudo eliminar el registro.";

    protected async Task LoadDataAsync()
    {
        _loading = true;
        StateHasChanged();
        try
        {
            _items = await LoadItemsAsync();
            _selected = _items.FirstOrDefault();
        }
        catch
        {
            await Message.Error(LoadErrorMessage);
        }
        finally
        {
            _loading = false;
            StateHasChanged();
        }
    }

    /// <summary>Wire to <c>BaseTable.OnDelete</c>; returns whether the row was removed.</summary>
    protected async Task<bool> HandleDelete(T item)
    {
        var result = await DeleteItemAsync(item);
        if (result.Success)
        {
            _items.RemoveAll(i => i.Id == item.Id);
            if (_selected?.Id == item.Id) _selected = null;
            StateHasChanged();
            return true;
        }

        await Message.Error(result.Error ?? DeleteErrorMessage);
        return false;
    }

    /// <summary>Wire to the modal's <c>OnAdded</c> callback.</summary>
    protected void OnItemAdded(T item)
    {
        _items.Add(item);
        _selected = item;
        StateHasChanged();
    }

    /// <summary>Wire to the modal's <c>OnUpdated</c> callback.</summary>
    protected void OnItemUpdated(T updated)
    {
        var idx = _items.FindIndex(i => i.Id == updated.Id);
        if (idx >= 0) _items[idx] = updated;
        if (_selected?.Id == updated.Id) _selected = updated;
        StateHasChanged();
    }
}
