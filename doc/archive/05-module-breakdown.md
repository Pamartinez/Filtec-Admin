# Module-by-Module Migration Breakdown

Each module follows the same pattern: a **List page** (`<BaseTable>` component) and an **Edit form** (AntBlazor `<Modal>` or `<Drawer>`). All data operations call C# services directly — no HTTP for CRUD.

> **Stack:** Blazor Server + AntBlazor. Components inject service interfaces and call them via `await`. See `doc/02-frontend-architecture.md` for the state service pattern.

---

## Common Pattern

```
@page "/module"
ListPage.razor
  ├── <TagFilter> (SelectedTagIdsChanged → state.LoadAsync(service, tagIds))
  ├── @if (state.IsLoading) { <TableSkeleton> }
  ├── @else if (state.ErrorMessage != null) { <Alert Type="error"> }
  ├── @else { <BaseTable> }
  │     Columns: [...module-specific BaseTableColumn]
  │     OnNew    → open form (EditForm mode: new)
  │     OnEdit   → load record → open form (EditForm mode: edit)
  │     OnDelete → CanByDeletedAsync check → service.RemoveAsync → state.Invalidate
  │     OnExport → ExportService.Export...Async (JSInterop Plan A)
  └── <ModuleForm @bind-Visible="_formVisible" ...>   (Modal or Drawer)
        EditForm + DataAnnotationsValidator
        FormItems per field
        Guardar → service.AddAsync / UpdateAsync → state.Invalidate → Notification.Success
        Cancelar → close form
```

---

## 1. Search Tags

Simplest module — no tabs, no sub-tables, no tag filter.

### List: `SearchTagsList.razor`

**Service:** `ISearchTagsServices`

**BaseTable columns:**

| Column | Field | ColumnType | Sortable |
|---|---|---|---|
| Nombre | `Name` | Text | ✅ |
| Creado | `CreateDateTime` | Date | — |
| Actualizado | `UpdateDateTime` | Date | — |

**Toolbar actions:** New, Edit, Delete (no Export — tags are internal)

### Form: `SearchTagForm.razor`

**Component:** `<Modal>` (small, centered)

```
EditForm fields:
  - Nombre: <Input @bind-Value="model.Name">  [Required, MaxLength 100]
```

**Service calls:**
- New: `await _searchTagsService.AddAsync(tag)`
- Edit: `await _searchTagsService.UpdateAsync(tag)`
- Delete: `await _searchTagsService.RemoveAsync(id)`

---

## 2. Suppliers (Proveedores)

### List: `SuppliersList.razor`

**Service:** `ISuppliersServices`

**BaseTable columns:**

| Column | Field | ColumnType | Notes |
|---|---|---|---|
| Nombre | `Name` | Text | sortable |
| Descripción | `Description` | Text | truncated |
| Días laborales | `WorkingDays` | Text | comma-separated Spanish day abbr |
| Horario | computed | Text | `WorkingHoursStart – WorkingHoursEnd` (formatted `HH:mm`) |
| Contactos | `Contacts.Count` | Number | |
| Creado | `CreateDateTime` | Date | |
| Actualizado | `UpdateDateTime` | Date | |

**Toolbar:** New, Edit, Delete, Export, `<TagFilter>`

### Form: `SupplierForm.razor`

**Component:** `<Drawer Width="600">`

```
Tabs:
  ├── General
  │     - Nombre:       <Input>         [Required]
  │     - Descripción:  <TextArea>      [MaxLength 3000]
  │     - Hora inicio:  <TimePicker Format="HH:mm">
  │     - Hora fin:     <TimePicker Format="HH:mm">
  │     - Días:         <CheckboxGroup> (7 days, English enum values → Spanish labels)
  ├── Contactos
  │     - <Table> inline — columns: Nombre, Cargo, Teléfono, Email, (delete icon)
  │     - "Agregar contacto" button appends empty row
  │     - IsUpdate = false for new rows; true for existing
  └── Etiquetas de Búsqueda
        - <Select Mode="multiple"> from SearchTagsState
```

**Service calls:**
- New: `await _suppliersService.AddAsync(supplier)`
- Edit: `await _suppliersService.UpdateAsync(supplier)`
- Delete: `await _suppliersService.RemoveAsync(id)`
- Load for edit: `await _suppliersService.GetAsync(id)`

---

## 3. Materials (Materiales)

### List: `MaterialsList.razor`

**Service:** `IMaterialesService`

**BaseTable columns:**

| Column | Field | ColumnType | Notes |
|---|---|---|---|
| ID | `LogicalIdNumber` | Text | e.g. M001 |
| Nombre | `Name` | Text | sortable |
| Unidad | computed | Text | `UnitOf + UnitSymbol` display name |
| Cantidad | `Amount` | Number | 3 decimal places |
| Precio/Unidad | `PriceByUnit` | CurrencyCRC | sortable |
| Proveedores | `SupplierIds.Count` | Number | |
| Creado | `CreateDateTime` | Date | |

**Toolbar:** New, Edit, Delete, Export, `<TagFilter>`

**Extra button:** "Ver fórmulas" — enabled when row selected → opens `MaterialFormulasModal`

**Delete conflict (material in use):**
```razor
@if (_deleteConflictMessage != null)
{
    <Alert Type="@AlertType.Warning" Message="@_deleteConflictMessage" Closable
           OnClose="@(() => _deleteConflictMessage = null)" />
}
```
Message: `"Este material está siendo usado en una o más fórmulas y no puede eliminarse."`

### Form: `MaterialForm.razor`

**Component:** `<Modal Width="600">`

```
Tabs:
  ├── General
  │     - Nombre:         <Input>             [Required]
  │     - Tipo de Unidad: <UnitSelect>        [Required — both type and symbol]
  │     - Cantidad:       <InputNumber<decimal> Precision="3" Min="0.001">
  │     - Precio (₡/unit):<InputNumber<decimal> Precision="3" Min="0.001">
  │     - Precio/Unidad:  (read-only display, recalculates on Amount or Price change)
  ├── Proveedores
  │     - <Select Mode="multiple"> from SuppliersState
  └── Etiquetas de Búsqueda
        - <Select Mode="multiple"> from SearchTagsState
```

**Service calls:**
- New: `await _materialsService.AddAsync(material)`
- Edit: `await _materialsService.UpdateAsync(material)` 
- Delete check: `await _materialsService.CanByDeletedAsync(id)` → if false, show warning Alert
- Delete: `await _materialsService.RemoveAsync(id)`
- Load for edit: `await _materialsService.GetAsync(id)`

### MaterialFormulasModal.razor

Read-only modal. Opened by "Ver fórmulas" toolbar button.

**Service call:** `await _formulasService.GetByMaterialIdAsync(selectedMaterial.Id)`

**BaseTable columns (read-only, no toolbar):** Nombre (Text), Presentación (Text), Precio Bruto (CurrencyCRC), Precio Venta (CurrencyCRC)

Shows `<TableSkeleton>` while loading. "Cerrar" button only.

---

## 4. Formulas

Most complex module — ingredient sub-table, price preview (direct service call), volume discounts.

### List: `FormulasList.razor`

**Service:** `IFormulasService`

**BaseTable columns:**

| Column | Field | ColumnType | Notes |
|---|---|---|---|
| Nombre | `Name` | Text | sortable |
| Presentación | computed | Text | Amount + UnitSymbol display |
| Ingreso | `Revenue` | Percent | |
| Precio Bruto | `GrossPrice` | CurrencyCRC | |
| Precio Venta | `SalePrice` | CurrencyCRC | |
| Precio Unitario | `UnitPrice` | CurrencyCRC | |

**Footer row** (custom `<div>` below table): total GrossPrice, total SalePrice (sum of all visible rows)

**Toolbar:** New, Edit, Delete, Export, "Exportar por separado" (extra button), `<TagFilter>`

### Form: `FormulaForm.razor`

**Component:** `<Drawer Width="720">`

```
Tabs:
  ├── General
  │     - Nombre:           <Input>              [Required]
  │     - <UnitSelect>
  │     - Cantidad:         <InputNumber<decimal>>
  │     - Impuesto (%):     <InputNumber<decimal> Min="0" Max="100" Precision="2">
  │     - Ingreso:          <RadioGroup> (% de Ganancia | Precio de Venta)
  │                         <InputNumber<decimal>> (value meaning changes with radio)
  │     - Redondeo:         <InputNumber<int> Min="0" Max="2">
  ├── Ingredientes
  │     - <FormulaItemsTable> (inline editable — Material select, Amount, Unit, Price read-only)
  │     - On any change: recalculate prices via direct service call (debounced 300ms)
  ├── Descuento por Volumen
  │     - <VolumeDiscountList> (on change: recalculate prices)
  └── Etiquetas de Búsqueda
        - <Select Mode="multiple">

Price preview (persistent, always visible at drawer bottom — not in a tab):
  <PriceDisplay GrossPrice="formula.GrossPrice" SalePrice="formula.SalePrice" UnitPrice="formula.UnitPrice" />
```

**Price recalculation:** Call `FormulaHelper.SetCalculatePrices(formula)` directly (it's pure math, synchronous) then `StateHasChanged()`. No HTTP call needed — Blazor Server runs on the server.

**Service calls:**
- New: `await _formulasService.AddAsync(formula)`
- Edit: `await _formulasService.UpdateAsync(formula)`
- Delete: `await _formulasService.RemoveAsync(id)`
- Load for edit: `await _formulasService.GetAsync(id)` (returns formula with ingredients + prices)
- Materials for ingredient picker: `MaterialsState.Items` (already loaded)

---

## 5. Products (Productos)

Very similar to Formulas but without the ingredient sub-table. Has supplier links instead.

### List: `ProductsList.razor`

**Service:** `IProductosService`

**BaseTable columns:** Same price columns as Formulas + `LogicalIdNumber` (Text)

**Footer row:** total GrossPrice, total SalePrice

**Toolbar:** New, Edit, Delete, Export, `<TagFilter>`

### Form: `ProductForm.razor`

**Component:** `<Drawer Width="720">`

```
Tabs:
  ├── General
  │     - Same pricing fields as FormulaForm (Name, UnitSelect, Amount, Tax, Revenue radio, Round)
  ├── Proveedores
  │     - <Select Mode="multiple"> from SuppliersState
  ├── Descuento por Volumen
  │     - <VolumeDiscountList> (reused component)
  └── Etiquetas de Búsqueda
        - <Select Mode="multiple">

Price preview (persistent at bottom):
  <PriceDisplay> (same as Formulas — recalculates on field change)
```

**Service calls:**
- New/Edit/Delete: `await _productsService.AddAsync/UpdateAsync/RemoveAsync`
- Load for edit: `await _productsService.GetAsync(id)`

---

## Shared Sub-Components

### `VolumeDiscountList.razor`

Used in both Formula and Product forms.

```razor
<VolumeDiscountList @bind-Discounts="formula.Discounts"
                    OnDiscountsChanged="RecalculatePrices" />
```

AntBlazor `<Table>` with inline editing:

| Column | Input | Notes |
|---|---|---|
| Desde | `<InputNumber<int> Min="1">` | |
| Hasta | `<InputNumber<int>>` | null = open-ended |
| Descuento % | `<InputNumber<decimal> Min="0" Max="100" Precision="2">` | |
| Precio | Read-only | Calculated by service after recalculate |
| Acción | `<Button Danger Icon="delete">` | Removes row |

"Agregar nivel" button: `<Button Type="dashed" Icon="plus">Agregar nivel</Button>`

### `UnitSelect.razor`

Cascading unit type → unit symbol. Used in Material, Formula, Product forms.

```razor
<UnitSelect @bind-UnitOf="model.UnitOf" @bind-UnitSymbol="model.UnitSymbol" />
```

Two `<Select>` components. On UnitOf change: reset UnitSymbol and reload symbol options from `UnitTypesCache`.

### `TagFilter.razor`

```razor
<TagFilter @bind-SelectedTagIds="_selectedTags"
           OnSelectedTagIdsChanged="HandleTagFilterChange" />
```

`<Select Mode="multiple">` loaded from `SearchTagsState`. On change: calls `state.LoadAsync(service, selectedTagIds)`.

### `PriceDisplay.razor`

```razor
<PriceDisplay GrossPrice="@formula.GrossPrice"
              SalePrice="@formula.SalePrice"
              UnitPrice="@formula.UnitPrice" />
```

AntBlazor `<Descriptions Bordered Size="small">` with three `<DescriptionsItem>` entries, formatted via `FormatHelper.AsCRC()`.

---

## Export Flow

**Plan A (primary):** Component calls `ExportService.Export*Async()` which serializes data and calls `IJSRuntime.InvokeVoidAsync("exportHelpers.downloadJson", data, filename)`. SheetJS in the browser builds the `.xlsx` and triggers a save-as dialog.

**Plan B (fallback):** Navigate to `/api/export/{module}?filename={name}` — the `ExportController` in Filtec.Admin returns a ClosedXML-generated file stream.

See `doc/11-export-frontend.md` for the exact column structure, grouping, currency formats, and sheet layout matching WinForms `ExportServices.cs`.
