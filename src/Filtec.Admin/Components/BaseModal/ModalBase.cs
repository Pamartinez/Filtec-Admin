using AntDesign;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Components;

namespace Filtec.Admin.Components.BaseModal;

public abstract class ModalBase<TEntity, TModel> : ComponentBase
    where TModel : new()
{
    protected TEntity? _editing;
    protected TModel _model = new();
    protected Form<TModel>? _form;
    protected BaseModal? _baseModal;

    public virtual void OpenAdd()
    {
        _editing = default;
        _model = new();
        OnOpenAdd();
        StateHasChanged();
        _baseModal!.Open();
    }

    public virtual void OpenEdit(TEntity entity)
    {
        _editing = entity;
        _model = new();
        OnOpenEdit(entity);
        StateHasChanged();
        _baseModal!.Open();
    }

    protected virtual void OnOpenAdd() { }
    protected virtual void OnOpenEdit(TEntity e) { }

    protected virtual List<string> Validate()
    {
        _form?.Validate();
        return [];
    }

    protected abstract Task<ServiceResult?> SaveAsync();

    protected virtual void ResetForm()
    {
        _model = new();
        _form?.Reset();
    }
}
