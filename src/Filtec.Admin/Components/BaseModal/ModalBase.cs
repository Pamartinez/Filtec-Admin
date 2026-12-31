using System.Text.Json;
using System.Text.Json.Serialization;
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

    private string _openedState = "";

    protected bool ShowErrors => _baseModal?.ShowErrors == true;

    public virtual void OpenAdd()
    {
        _editing = default;
        _model = new();
        OnOpenAdd();
        CaptureState();
        StateHasChanged();
        _baseModal!.Open();
    }

    public virtual void OpenEdit(TEntity entity)
    {
        _editing = entity;
        _model = new();
        OnOpenEdit(entity);
        CaptureState();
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
        CaptureState();
    }

    /// <summary>
    /// Everything Cancelar would throw away. Defaults to the form model; a modal that also edits child
    /// rows has to add them, or discarding those edits will not count as losing work.
    /// </summary>
    /// <remarks>
    /// Compared by serialised value rather than by <c>Equals</c>: these are mutable DTOs with reference
    /// equality, so the alternative is a hand-written per-field comparison in every modal, kept in step
    /// by hand. Some child rows are the same objects the list holds, hence <c>IgnoreCycles</c>.
    /// </remarks>
    protected virtual IEnumerable<object?> DirtyState() => [_model];

    /// <summary>Wired to <c>BaseModal.IsDirty</c>. True when the form differs from how it opened.</summary>
    protected bool IsDirty() => Fingerprint() != _openedState;

    /// <summary>Marks the current form contents as the baseline — call after seeding data yourself.</summary>
    protected void CaptureState() => _openedState = Fingerprint();

    private string Fingerprint()
    {
        try
        {
            return JsonSerializer.Serialize(DirtyState(), FingerprintOptions);
        }
        catch (Exception)
        {
            // A model that will not serialise must not break Cancelar. Reporting "unchanged" is the safe
            // direction: the worst case is the previous behaviour, closing without asking.
            return _openedState;
        }
    }

    private static readonly JsonSerializerOptions FingerprintOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
    };
}
