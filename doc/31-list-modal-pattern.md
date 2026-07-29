# List Page & Modal Patterns

Patterns established in Phase 3 (Search Tags) that every subsequent module (Phases 4–7) must follow. Read this alongside the module-specific doc before coding.

---

## Directory layout

```
Components/
  {Module}/
    {Module}List.razor        ← list page + code
    {Module}List.razor.css    ← page layout only (padding, flex)
    {Module}Modal.razor       ← modal form (uses BaseModal)
    {Module}Modal.razor.css   ← empty or form-specific layout only
  BaseModal/
    BaseModal.razor           ← shared modal shell — never copy-paste this
    BaseModal.razor.css
  BaseTable/                  ← owns ListToolbar internally
  ListToolbar/
```

---

## 1. List page

### Razor structure

```razor
<div class="module-page">
    <BaseTable TItem="T"
               Columns="_columns"
               Data="_items"
               Loading="_loading"
               RowKey="@(t => t.Id.ToString())"
               OnNew="@(() => _modal!.OpenAdd())"
               OnEdit="@(t => _modal!.OpenEdit(t))"
               OnDelete="HandleDelete"
               OnRefresh="LoadData"
               DeleteLabel="@(t => t.Name)" />

    <{Module}Modal @ref="_modal" OnAdded="OnItemAdded" OnUpdated="OnItemUpdated" />
</div>
```

### @code structure

```csharp
[Inject] private I{Module}Services _service { get; set; } = default!;
[Inject] private MessageService    _message  { get; set; } = default!;

private List<T>        _items   = [];
private bool           _loading = true;
private {Module}Modal? _modal;

private readonly List<BaseTableColumn<T>> _columns = new()
{
    new() { Title = "Nombre", Property = t => t.Name, Type = ColumnType.Text },
    // ...
};

protected override async Task OnInitializedAsync() => await LoadData();

private async Task LoadData()
{
    _loading = true;
    StateHasChanged();              // show skeleton BEFORE the first await
    _items = await _service.GetListAsync();
    _loading = false;
    // EventCallback (OnRefresh) triggers StateHasChanged() automatically — no second call needed
}

private async Task<bool> HandleDelete(T item)
{
    var result = await _service.RemoveAsync(item.Id);
    if (result.Success)
    {
        _items.Remove(item);
        StateHasChanged();
        return true;
    }
    await _message.Error(result.Error ?? "No se pudo eliminar.");
    return false;
}

private void OnItemAdded(T item)
{
    _items.Add(item);
    StateHasChanged();
}

private void OnItemUpdated(T updated)
{
    var idx = _items.FindIndex(t => t.Id == updated.Id);
    if (idx >= 0) _items[idx] = updated;
    StateHasChanged();
}
```

### StateHasChanged() rules

| Situation | Call needed? | Why |
|---|---|---|
| Before first `await` in `LoadData()` | **Yes** | Shows skeleton immediately |
| After `LoadData()` completes via `OnRefresh` (EventCallback) | No | Blazor calls it automatically after EventCallback |
| After `OnItemAdded` / `OnItemUpdated` | **Yes** | Plain EventCallback from child; parent must re-render |
| After `_message.Error(...)` | No | Nothing changes in component state |
| After failed save/delete | No | Same reason |

---

## 2. BaseTable parameters

| Parameter | Type | Notes |
|---|---|---|
| `TItem` | generic | Model type |
| `Columns` | `List<BaseTableColumn<T>>` | Column definitions |
| `Data` | `IEnumerable<T>?` | Row data |
| `Loading` | `bool` | Shows skeleton; disables all toolbar buttons |
| `RowKey` | `Func<T, string>` | Unique row identity |
| `OnNew` | `EventCallback` | Agregar button |
| `OnEdit` | `EventCallback<T>` | Actualizar button (enabled when row selected) |
| `OnDelete` | `EventCallback<T>` returning `Task<bool>` | Borrar confirm; return `false` keeps row |
| `OnRefresh` | `EventCallback` | Shows Refresh button only when delegate is set |
| `DeleteLabel` | `Func<T, string>?` | Text shown in delete confirmation |
| `OnExport` | `EventCallback` | Shows Export button when set |
| `FilterContent` | `RenderFragment?` | Filter row rendered above toolbar |
| `ExtraButtons` | `RenderFragment?` | Extra toolbar buttons (e.g., Fórmulas) |

---

## 3. BaseModal component

`Components/BaseModal/BaseModal.razor` — shared modal shell. Use for every module modal; do not reproduce the chrome.

### Parameters

| Parameter | Type | Notes |
|---|---|---|
| `Title` | `string` | Modal header text |
| `Visible` | `bool` | Use `@bind-Visible` for two-way binding |
| `Saving` | `bool` | Spins + disables Save button |
| `IsAdding` | `bool` | `true` → "Salvar" + `btn-add`; `false` → "Actualizar" + `btn-edit` |
| `AskAnother` | `bool` | Controls Popconfirm; use `@bind-AskAnother` |
| `OnSave` | `EventCallback` | Called on Save button click |
| `OnCancel` | `EventCallback` | Optional; fires after modal closes via Cancel |
| `OnResetForm` | `EventCallback` | Called when user chooses "Sí" to "¿Desea agregar otro?" |
| `ChildContent` | `RenderFragment?` | Form content |
| `Width` | `int` | Modal width in px (default: 400) |

### Internal behavior (consumers do not need to handle these)

| User action | What BaseModal does |
|---|---|
| Cancel button | Sets `Visible = false`; fires `OnCancel` |
| "¿Desea agregar otro?" → Sí | Hides Popconfirm; fires `OnResetForm` |
| "¿Desea agregar otro?" → No | Hides Popconfirm; sets `Visible = false` |

### Usage in a module modal

```razor
<BaseModal Title="@(_editing is null ? "Agregar X" : "Actualizar X")"
           @bind-Visible="_visible"
           Saving="@_saving"
           IsAdding="@(_editing is null)"
           @bind-AskAnother="_askAnother"
           OnSave="Save"
           OnResetForm="ResetForm">

    <Form Model="_model" @ref="_form" Layout="@FormLayout.Vertical">
        <!-- form fields here -->
    </Form>

</BaseModal>
```

---

## 4. Module modal — @code minimum

```csharp
[Inject] private I{Module}Services      _service { get; set; } = default!;
[Inject] private MessageService         _message { get; set; } = default!;

[Parameter] public EventCallback<T> OnAdded   { get; set; }
[Parameter] public EventCallback<T> OnUpdated { get; set; }

private bool              _visible;
private bool              _saving;
private bool              _askAnother;
private T?                _editing;
private {Module}FormModel        _model = new();
private Form<{Module}FormModel>? _form;

public void OpenAdd()
{
    _editing = null;
    _model   = new();
    _visible = true;
    StateHasChanged();
}

public void OpenEdit(T item)
{
    _editing = item;
    _model   = new() { /* map from item */ };
    _visible = true;
    StateHasChanged();
}

private async Task Save()
{
    if (!_form!.Validate()) return;
    _saving = true;
    try
    {
        if (_editing is null)
        {
            var result = await _service.AddAsync(item);
            if (!result.Success) { await _message.Error(result.Error ?? "No se pudo guardar."); return; }
            await OnAdded.InvokeAsync(item);
            _askAnother = true;      // triggers Popconfirm
        }
        else
        {
            var result = await _service.UpdateAsync(item);
            if (!result.Success) { await _message.Error(result.Error ?? "No se pudo actualizar."); return; }
            await OnUpdated.InvokeAsync(item);
            _visible = false;
        }
    }
    finally { _saving = false; }
}

private void ResetForm()
{
    _model = new();
    _form!.Reset();
}
```

---

## 5. Button icon pattern

Inside every `<ActionButton>`, wrap the icon in `@if (!Loading)`:

```razor
<ActionButton Loading="@Loading" CssClass="btn-add" OnClick="OnNew">
    @if (!Loading) { <img src="img/icons8-add-94.png" class="btn-icon" /> }
    Agregar
</ActionButton>
```

This hides the image when the button shows its spinner, preventing icon+spinner overlap.

---

## 6. CSS variables — button colors

Defined in `wwwroot/app.css` `:root`. Reference them in `.razor.css` files via `::deep`:

| Variable | Hex | Used on |
|---|---|---|
| `--btn-add` | `#00AEEF` | Agregar |
| `--btn-edit` | `#F7941D` | Actualizar |
| `--btn-danger` | `#F15A24` | Borrar / Cancel (exit) |
| `--btn-refresh` | `#28A745` | Refresh |
| `--btn-cancel` | `#607D8B` | Secondary cancel in modals |

```css
/* in ListToolbar.razor.css or BaseModal.razor.css */
::deep .btn-add     { background-color: var(--btn-add)     !important; }
::deep .btn-edit    { background-color: var(--btn-edit)    !important; }
::deep .btn-delete  { background-color: var(--btn-danger)  !important; }
::deep .btn-refresh { background-color: var(--btn-refresh) !important; }
::deep .btn-exit    { background-color: var(--btn-danger)  !important; }
::deep .btn-cancel  { background-color: var(--btn-cancel)  !important; }
```

---

## 7. Available icons

All icons are in `wwwroot/img/`:

| File | Button |
|---|---|
| `icons8-add-94.png` | Agregar |
| `icons8-edit-94.png` | Actualizar |
| `icons8-delete-94.png` | Borrar |
| `icons8-refresh-94.png` | Refresh |
| `icons8-save-as-94.png` | Salvar / Actualizar (modal) |
| `icons8-excel-96.png` | Exportar |
| `exit_icon.png` | Cancelar (modal) |

Icon size in toolbar buttons: `width: 26px; height: 26px` (ListToolbar.razor.css).
Icon size in modal buttons: `width: 24px; height: 24px` (BaseModal.razor.css).

---

## 8. EventCallback vs Func\<Task\>

Always declare callbacks as `EventCallback` (not `Func<Task>?` or `Action`):

- `EventCallback` automatically calls `StateHasChanged()` on the **parent** after it completes.
- Plain `Func<Task>` does not — you'd need an explicit `StateHasChanged()` in the parent.

`OnRefresh`, `OnAdded`, and `OnUpdated` are all `EventCallback` for this reason.
