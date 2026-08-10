# Component Mapping — WinForms → AntBlazor

Maps every WinForms control and pattern to its AntBlazor (https://antblazor.com/) Blazor equivalent.

> **Stack change note:** The original plan used Ant Design React. The project has been redesigned to use Blazor Server + AntBlazor. This document reflects the final AntBlazor targets.

---

## App Shell & Navigation

| WinForms | AntBlazor | Tag | Notes |
|---|---|---|---|
| `Form` (MDI Container) | Layout | `<AntDesign.Layout>` | Top-level page shell |
| `TabControl` (Navigation tabs) | Tabs | `<Tabs>` + `<TabPane>` | Top-level tab navigation replacing WinForms tabControl |
| `ImageButtonMiddleCenter` (nav buttons) | Tab icon | `Icon` attribute on `<TabPane>` | AntBlazor icon names (outlined set) |
| MDI child windows | Router `<Outlet>` equivalent | `@Body` in layout | Each tab's content is a Blazor page |
| `ShowForm<T>()` generic loader | Blazor navigation | `NavigationManager.NavigateTo()` | Route per module |

---

## Data Display

| WinForms | AntBlazor | Tag | Notes |
|---|---|---|---|
| `CustomDataGridView` | Table | `<Table TItem="T">` | See `doc/03-shared-datatable-component.md` |
| `DataGridViewTextBoxColumn` | TableColumn | `<TableColumn>` | `DataIndex`, `Title`, `Sortable` |
| Column sort (click header) | TableColumn | `Sortable` attribute | Built-in AntBlazor sort |
| `BindingList<T>` | Scoped state service | — | `MaterialsState` holds list; calls `StateHasChanged` on change |
| Logical ID column (`M001`) | TableColumn | `<TableColumn DataIndex="LogicalIdNumber">` | Plain text render |
| Read-only price display | Descriptions | `<Descriptions>` + `<DescriptionsItem>` | Key-value display for Gross/Sale/Unit price |
| Tag chips | Tag | `<Tag>` | Per-tag chip in list cells |

### Table — Key Differences from React antd

| Feature | Supported | Notes |
|---|---|---|
| Summary / footer row | **NO** (not built-in) | Render a custom `<div>` footer below the table |
| Column sorters | **YES** | `Sortable="true"` on `<TableColumn>` |
| Scroll height control | **YES** | `ScrollY="500"` on `<Table>` |
| Pagination | **YES** | `HidePagination="true"` to disable |
| Row selection | **YES** | `RowSelectionType.Radio` or `Checkbox` |
| ResizeObserver | **NO** | Use fixed heights or CSS `height: calc(100vh - Npx)` |

---

## Form Inputs

| WinForms | AntBlazor | Tag | Notes |
|---|---|---|---|
| `TextBox` | Input | `<Input @bind-Value="model.Name">` | Standard text input |
| `TextBox` (multiline) | TextArea | `<TextArea @bind-Value="model.Description" Rows="4">` | Multiline text |
| `NumericUpDown` | InputNumber | `<InputNumber @bind-Value="model.Amount" Min="0" Step="0.001">` | Generic: `<InputNumber<double>>` |
| `NumericTextBox` (custom) | InputNumber | `<InputNumber<decimal> Precision="3">` | 3 decimal places |
| `CurrencyNumericTextBox` | InputNumber | `<InputNumber<decimal> Formatter="..." Parser="...">` | Custom format |
| `ComboBox` (single select) | Select | `<Select TItemValue="string" TItem="string">` | Dropdown list |
| `ComboBox` (cascading unit type → symbol) | Two Select components | Two `<Select>` | Second depends on first; clear symbol on type change |
| `CheckedListBox` (working days) | CheckboxGroup | `<CheckboxGroup @bind-Value="selectedDays">` | Options = list of day items |
| `DateTimePicker` (time-only) | TimePicker | `<TimePicker @bind-Value="model.StartTime" Format="HH:mm">` | Working hours |
| `DateTimePicker` (date) | DatePicker | `<DatePicker @bind-Value="model.Date">` | Standard date |
| `SuperValidator` | EditForm + DataAnnotations | `<EditForm>` + `[Required]`, `[StringLength]` | Blazor built-in validation |

---

## Tag / Search Controls

| WinForms | AntBlazor | Tag | Notes |
|---|---|---|---|
| `CustomRadAutoCompleteBox` (tag multi-select) | Select (multiple) | `<Select Mode="multiple">` | `@bind-Values` (plural) for multi-select |
| `AutoCompleteBox` (single autocomplete) | AutoComplete | `<AutoComplete @bind-Value="...">` | For single-tag entry |
| Tag search toggle | Select onChange | `OnSelectedItemsChanged` | Re-filter list when tags change |

---

## Dialogs & Modals

| WinForms | AntBlazor | Tag | Notes |
|---|---|---|---|
| `ShowDialog()` (edit form as modal) | Modal | `<Modal @bind-Visible="modalVisible">` | Or use `IModalService` for imperative usage |
| `MessageBox.Show()` (delete confirm) | Popconfirm | `<Popconfirm OnConfirm="HandleDelete">` | Inline confirmation on Delete button |
| `WaitControl` (async spinner) | Spin | `<Spin Spinning="isLoading">` | Overlay during async ops |
| MDI child form (wide) | Drawer | `<Drawer @bind-Visible="drawerVisible" Width="720">` | Wide forms (Formula, Supplier) |

---

## Buttons

| Action | Type | Danger | Icon | Enabled when |
|---|---|---|---|---|
| New / Add | `primary` | false | `plus` | Always |
| Edit | `default` (orange via CSS) | false | `edit` | Row selected |
| Delete | `primary` | true | `delete` | Row selected |
| Export | `default` (green via CSS) | false | `export` | Always |
| Cancel / Close | `default` | false | — | Always (in modal/drawer footer) |

```razor
<Button Type="@ButtonType.Primary" Icon="plus" OnClick="OpenNew">Nuevo</Button>
<Button Type="@ButtonType.Default" Icon="edit" Disabled="@(selectedRow == null)" OnClick="OpenEdit">Editar</Button>
<Button Type="@ButtonType.Primary" Danger Icon="delete" Disabled="@(selectedRow == null)">Eliminar</Button>
<Button Type="@ButtonType.Default" Icon="export" OnClick="HandleExport">Exportar</Button>
```

---

## Feedback & Notifications

| WinForms | AntBlazor | API | Notes |
|---|---|---|---|
| `WaitControl` | Spin | `<Spin Spinning="isLoading">` | Overlay during operations |
| Success after save | IMessageService | `await _message.Success("Guardado exitosamente")` | Brief top-center toast |
| Success with detail | INotificationService | `await _notification.Open(new() { Message=..., Description=..., NotificationType=success })` | Richer toast, top-right |
| Error after failed save | IMessageService | `await _message.Error("Error al guardar")` | Brief toast |
| Delete conflict (409) | Alert | `<Alert Type="warning" Message="..." ShowIcon>` | Persistent inline alert |
| Validation errors | EditForm rules | `<ValidationMessage For="@(() => model.Name)">` | Inline under each field |
| Global errors (500, network) | IMessageService | `await _message.Error("Error inesperado. Intente de nuevo.")` | Intercepted globally |

### Injecting services in Blazor components

```razor
@inject IMessageService _message
@inject INotificationService _notification
```

---

## Layout Patterns

| WinForms | AntBlazor | Notes |
|---|---|---|
| `SplitContainer` (filter top, grid bottom) | CSS flex column | Toolbar `<div>` above `<Table>` |
| `TabControl` (inside edit form) | Tabs | `<Tabs>` within `<Modal>` or `<Drawer>` body |
| `GroupBox` | Card | `<Card>` or section with `<Divider>` header |
| `Panel` (transparent) | `<div>` or `<Space>` | Plain container |

---

## Specific Module Patterns

### Formula Edit Form Tabs

| WinForms Tab | AntBlazor Equivalent |
|---|---|
| Artículos (ingredient grid) | `<TabPane Key="ingredients">` → inline `<Table>` |
| Descuento por Volumen | `<TabPane Key="discounts">` → `<VolumeDiscountList>` component |
| Etiquetas de Búsqueda | `<TabPane Key="tags">` → `<Select Mode="multiple">` |

### Material Edit Form Tabs

| WinForms Tab | AntBlazor Equivalent |
|---|---|
| Proveedores | `<TabPane Key="suppliers">` → `<Select Mode="multiple">` |
| Etiquetas de Búsqueda | `<TabPane Key="tags">` → `<Select Mode="multiple">` |

### Supplier Edit Form Tabs

| WinForms Tab | AntBlazor Equivalent |
|---|---|
| Contactos | `<TabPane Key="contacts">` → inline editable `<Table>` |
| Etiquetas de Búsqueda | `<TabPane Key="tags">` → `<Select Mode="multiple">` |

---

## Price Display (Read-only Calculated Fields)

Prices are calculated by the C# service layer. Blazor components call `formulasService.SetCalculatePrices(formula)` directly (no HTTP for this). The result is bound directly to the component state.

```razor
<Descriptions Bordered Size="small">
    <DescriptionsItem Title="Precio Bruto">@formula.GrossPrice.ToString("C", CRCCulture)</DescriptionsItem>
    <DescriptionsItem Title="Precio Venta">@formula.SalePrice.ToString("C", CRCCulture)</DescriptionsItem>
    <DescriptionsItem Title="Precio Unitario">@formula.UnitPrice.ToString("C", CRCCulture)</DescriptionsItem>
</Descriptions>
```

Prices recalculate on any field change: call the service method synchronously (it's pure math, see `doc/archive/09-async-migration.md`) and call `StateHasChanged()`.

---

## Working Days (Supplier)

```razor
<CheckboxGroup @bind-Value="selectedDays">
    <Checkbox Value="@("Monday")">Lunes</Checkbox>
    <Checkbox Value="@("Tuesday")">Martes</Checkbox>
    <Checkbox Value="@("Wednesday")">Miércoles</Checkbox>
    <Checkbox Value="@("Thursday")">Jueves</Checkbox>
    <Checkbox Value="@("Friday")">Viernes</Checkbox>
    <Checkbox Value="@("Saturday")">Sábado</Checkbox>
    <Checkbox Value="@("Sunday")">Domingo</Checkbox>
</CheckboxGroup>
```

---

## Volume Discount Tiers

Shared `<VolumeDiscountList>` Blazor component renders an AntBlazor `<Table>` with inline editing:

| Column | Input |
|---|---|
| Desde | `<InputNumber<int> Min="1">` |
| Hasta | `<InputNumber<int>>` (optional) |
| Descuento % | `<InputNumber<decimal> Min="0" Max="100" Precision="2">` |
| Precio | Read-only, calculated by service |
| Acción | `<Button Danger Icon="delete">` |

Add-row button: `<Button Type="dashed" Icon="plus">Agregar nivel</Button>`

---

## Theming — AntBlazor Limitation

AntBlazor's `<ConfigProvider>` does **not** support global theme token customization (primary color, font, etc.) the way Ant Design React does. Theme is applied via **CSS custom property overrides** in `wwwroot/css/app.css`:

```css
/* Override AntBlazor default primary color */
:root {
    --ant-primary-color: #7B68EE;            /* MediumSlateBlue — matches WinForms */
    --ant-primary-color-hover: #6a57e0;
    --ant-primary-color-active: #5a47d0;
    --ant-font-family: 'Segoe UI', sans-serif;
    --ant-border-radius-base: 6px;
    /* Table header */
    --ant-table-header-bg: #e8e8e8;
    --ant-table-header-color: #262626;
}
```

**Locale**: Use `<LocaleProvider Locale="@enUS">` or the Spanish locale string when available.

---

## Summary — AntBlazor Components Used

| Category | Components |
|---|---|
| **Layout** | `Layout`, `Tabs`, `TabPane`, `Space`, `Divider` |
| **Navigation** | `Tabs` (top-level), `Menu` |
| **Data Display** | `Table`, `TableColumn`, `Tag`, `Descriptions`, `DescriptionsItem`, `Empty`, `Tooltip`, `Badge` |
| **Data Entry** | `Input`, `TextArea`, `InputNumber<T>`, `Select`, `AutoComplete`, `Checkbox`, `CheckboxGroup`, `TimePicker`, `DatePicker`, `RadioGroup` |
| **Feedback** | `Modal`, `Drawer`, `Popconfirm`, `Spin`, `Alert`, `IMessageService`, `INotificationService` |
| **Loading** | `Skeleton`, `SkeletonElement` (type: Button, Input, Avatar) |
| **General** | `Button`, `Icon`, `ConfigProvider` (locale only) |
| **Validation** | `EditForm`, `DataAnnotationsValidator`, `ValidationMessage` |
