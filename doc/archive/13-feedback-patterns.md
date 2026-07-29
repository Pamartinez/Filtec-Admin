# Feedback Patterns — Filtec.Admin (Blazor + AntBlazor)

Unified reference for how the app communicates success, failure, and in-progress state to the user.

> **Stack change:** Original doc used React antd `notification`/`message`. This doc uses AntBlazor's `INotificationService` and `IMessageService` injected via DI.

---

## Decision Matrix

| Scenario | Component | Behavior |
|---|---|---|
| Create / Update / Delete success | `INotificationService` | Top-right toast, auto-closes (4.5 s) |
| List-level fetch failure | `<Alert Type="error">` | Inline, persistent, "Reintentar" button |
| 409 Conflict on delete | `<Alert Type="warning">` | Inline above toolbar, persistent |
| Drawer/Modal form submit error | `<Alert Type="error">` closable | Inside drawer above fields, dismissable |
| 500 Internal Server Error | `IMessageService.Error` | Brief global toast at top-center, auto-closes |
| Network offline / unhandled exception | `IMessageService.Error` | Brief global toast, auto-closes |
| Field validation (required, range) | `<ValidationMessage>` inline | Under each field, never toast |

---

## DI Registration (automatic via AntBlazor)

`services.AddAntDesign()` registers `INotificationService` and `IMessageService` automatically.

Inject in any Blazor component:

```razor
@inject INotificationService _notification
@inject IMessageService _message
```

`<AntContainer />` must be present in `App.razor` for overlays to render.

---

## Success — `INotificationService`

Shown after every successful create, update, or delete across all 5 modules.
Position: top-right. Duration: 4.5 s. No manual dismiss needed.

```csharp
// After successful create
await _notification.Open(new NotificationConfig
{
    Message     = "Creado exitosamente",
    Description = $"\"{record.Name}\" fue agregado.",
    NotificationType = NotificationType.Success,
});

// After successful update
await _notification.Open(new NotificationConfig
{
    Message     = "Guardado exitosamente",
    Description = $"\"{record.Name}\" fue actualizado.",
    NotificationType = NotificationType.Success,
});

// After successful delete
await _notification.Open(new NotificationConfig
{
    Message     = "Eliminado exitosamente",
    Description = $"\"{record.Name}\" fue eliminado.",
    NotificationType = NotificationType.Success,
});
```

### Per-Module Spanish Messages

| Operation | `Message` | `Description` |
|---|---|---|
| Create any record | `"Creado exitosamente"` | `"<name> fue agregado."` |
| Update any record | `"Guardado exitosamente"` | `"<name> fue actualizado."` |
| Delete any record | `"Eliminado exitosamente"` | `"<name> fue eliminado."` |

---

## List-Level Fetch Failure — `<Alert Type="error">`

When `ErrorMessage is not null` (state service caught an exception), render an Alert with a retry button in place of the table. Do **not** use `<Result>`.

```razor
@if (MaterialsState.ErrorMessage is not null)
{
    <Alert Type="@AlertType.Error"
           Message="Error al cargar los datos"
           Description="@MaterialsState.ErrorMessage"
           ShowIcon="true">
        <ActionTemplate>
            <Button OnClick="Retry">Reintentar</Button>
        </ActionTemplate>
    </Alert>
}

@code {
    private async Task Retry()
    {
        MaterialsState.Invalidate();
        await MaterialsState.LoadAsync(MaterialsService);
    }
}
```

---

## 409 Conflict on Delete — `<Alert Type="warning">`

Persistent inline alert. Never auto-closes. User must read it and dismiss or take action.

```razor
@if (_deleteConflictMessage is not null)
{
    <Alert Type="@AlertType.Warning"
           Message="@_deleteConflictMessage"
           ShowIcon="true"
           Closable="true"
           OnClose="@(() => _deleteConflictMessage = null)" />
}

@code {
    private string? _deleteConflictMessage;

    private async Task HandleDelete(Material row)
    {
        try
        {
            var canDelete = await MaterialsService.CanByDeletedAsync(row.Id);
            if (!canDelete)
            {
                _deleteConflictMessage = "Este material está siendo usado en una o más fórmulas y no puede eliminarse.";
                return;
            }
            await MaterialsService.RemoveAsync(row.Id);
            MaterialsState.Invalidate();
            await MaterialsState.LoadAsync(MaterialsService);
            await _notification.Open(new NotificationConfig
            {
                Message = "Eliminado exitosamente",
                Description = $"\"{row.Name}\" fue eliminado.",
                NotificationType = NotificationType.Success,
            });
        }
        catch (Exception ex) when (ex.Message.Contains("409"))
        {
            _deleteConflictMessage = "Este registro está siendo utilizado y no puede eliminarse.";
        }
    }
}
```

### Module-Specific Conflict Messages

| Module | Message |
|---|---|
| Materials | `"Este material está siendo usado en una o más fórmulas y no puede eliminarse."` |
| Suppliers | `"Este proveedor está siendo usado en uno o más materiales o productos."` |
| Search Tags | `"Esta etiqueta está siendo usada en uno o más registros."` |

---

## Drawer/Modal Form Submit Failure — `<Alert Type="error">` inside form

When saving fails (server error, validation rejected by service):

```razor
<Drawer @bind-Visible="_drawerVisible" Title="Editar Proveedor">
    @if (_saveError is not null)
    {
        <Alert Type="@AlertType.Error"
               Message="@_saveError"
               ShowIcon="true"
               Closable="true"
               OnClose="@(() => _saveError = null)"
               Style="margin-bottom: 16px" />
    }

    <EditForm Model="_model" OnValidSubmit="HandleSubmit">
        @* ... form fields ... *@
        <Button Type="@ButtonType.Primary" HtmlType="submit" Loading="_saving">Guardar</Button>
    </EditForm>
</Drawer>

@code {
    private string? _saveError;
    private bool _saving;

    private async Task HandleSubmit()
    {
        _saving = true;
        _saveError = null;
        try
        {
            await _suppliersService.AddAsync(MapToModel());
            _drawerVisible = false;
            // show success notification...
        }
        catch (Exception ex)
        {
            _saveError = $"Error al guardar: {ex.Message}";
        }
        finally
        {
            _saving = false;
        }
    }
}
```

---

## Global Errors — `IMessageService.Error`

Brief toast at top-center. Auto-closes. Used for unexpected/global failures.

```csharp
// In a try/catch for unhandled exceptions
await _message.Error("Error inesperado. Intente de nuevo.");

// On network/connectivity failure
await _message.Error("Sin conexión. Verifique su red.");
```

For Blazor Server, true "network offline" means the SignalR connection dropped. Handle the Blazor `OnDisconnected` / reconnect UI separately — this is displayed automatically by the Blazor framework.

---

## Field Validation — `<ValidationMessage>`

Inline, under each field. Never a toast. Wired automatically via `EditForm` + `DataAnnotationsValidator`.

```razor
<EditForm Model="_model" OnValidSubmit="HandleSubmit">
    <DataAnnotationsValidator />

    <FormItem Label="Nombre">
        <Input @bind-Value="_model.Name" />
        <ValidationMessage For="@(() => _model.Name)" />
    </FormItem>

    <FormItem Label="Cantidad">
        <InputNumber<decimal> @bind-Value="_model.Amount" Min="0.001m" Precision="3" />
        <ValidationMessage For="@(() => _model.Amount)" />
    </FormItem>
</EditForm>
```

Model annotations drive the messages:

```csharp
public class MaterialFormModel
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
    public string Name { get; set; } = "";

    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public decimal Amount { get; set; }
}
```

---

## Export Button Loading State

```razor
<Button Icon="export" Loading="_exportLoading" OnClick="HandleExport">Exportar</Button>

@code {
    private bool _exportLoading;

    private async Task HandleExport()
    {
        _exportLoading = true;
        try
        {
            await ExportService.ExportMaterialsAsync(MaterialsState.Items);
        }
        finally
        {
            _exportLoading = false;
        }
    }
}
```
