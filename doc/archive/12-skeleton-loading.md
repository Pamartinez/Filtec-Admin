# Skeleton Loading — Filtec.Admin (Blazor + AntBlazor)

> **Stack change:** Original doc used React antd Skeleton. This doc uses AntBlazor `<Skeleton>` and `<SkeletonElement>`.

---

## Why Skeleton Instead of Spinner

| Spinner (`<Spin>` default) | Skeleton |
|---|---|
| Blocks the entire table area with an overlay | Shows placeholder blocks that match the page structure |
| User has no sense of how much content is coming | User sees the layout before data arrives |
| Feels like a "frozen" page | Feels like content is on its way |

Skeletons only appear on **first tab visit**. After that the scoped state service returns cached data instantly — skeleton never shows again.

---

## AntBlazor Skeleton Components

| Component | Tag | Use for |
|---|---|---|
| Skeleton | `<Skeleton>` | Block-level placeholder (paragraph rows, title, avatar) |
| SkeletonElement (button) | `<SkeletonElement Type="SkeletonElementType.Button">` | Toolbar button placeholders |
| SkeletonElement (input) | `<SkeletonElement Type="SkeletonElementType.Input">` | Header cell + data cell placeholders |

All use `Active="true"` for the shimmer animation.

---

## TableSkeleton Component

```razor
@* Components/BaseTable/TableSkeleton.razor *@
@* Props: Rows (default 8), Columns (default 5) *@

<div class="table-skeleton">

    @* Toolbar row: 3 button placeholders (New / Edit / Delete) *@
    <div class="skeleton-toolbar">
        <SkeletonElement Active Type="SkeletonElementType.Button" Style="width:80px" />
        <SkeletonElement Active Type="SkeletonElementType.Button" Style="width:80px" />
        <SkeletonElement Active Type="SkeletonElementType.Button" Style="width:80px" />
    </div>

    @* Header row: N column placeholders *@
    <div class="skeleton-row skeleton-header">
        @for (var c = 0; c < Columns; c++)
        {
            <SkeletonElement Active Type="SkeletonElementType.Input"
                             Style="@(c == 0 ? "flex:2" : "flex:1")" />
        }
    </div>

    @* Data rows *@
    @for (var r = 0; r < Rows; r++)
    {
        <div class="skeleton-row">
            @for (var c = 0; c < Columns; c++)
            {
                <SkeletonElement Active Type="SkeletonElementType.Input"
                                 Style="@(c == 0 ? "flex:2" : "flex:1")" />
            }
        </div>
    }

</div>

@code {
    [Parameter] public int Rows    { get; set; } = 8;
    [Parameter] public int Columns { get; set; } = 5;
}
```

```css
/* Components/BaseTable/TableSkeleton.razor.css */
.table-skeleton {
    display: flex;
    flex-direction: column;
    gap: 8px;
    padding: 12px;
    background: #fff;
}

.skeleton-toolbar {
    display: flex;
    gap: 8px;
    margin-bottom: 8px;
}

.skeleton-row {
    display: flex;
    gap: 8px;
    align-items: center;
}

.skeleton-header {
    margin-bottom: 4px;
}
```

---

## FormSkeleton Component

Shown inside a `<Modal>` or `<Drawer>` while an edit record loads.

```razor
@* Components/BaseTable/FormSkeleton.razor *@

<div class="form-skeleton">
    @for (var i = 0; i < 4; i++)
    {
        <div class="form-skeleton-row">
            <SkeletonElement Active Type="SkeletonElementType.Input"
                             Style="width:100px;flex-shrink:0" />
            <SkeletonElement Active Type="SkeletonElementType.Input"
                             Style="flex:1" />
        </div>
    }
</div>

@code { }
```

---

## Usage in List Components

Show `<TableSkeleton>` when `IsLoading` is true (first load only):

```razor
@* Pages/Materials/MaterialsList.razor — skeleton usage *@

@if (MaterialsState.IsLoading)
{
    <TableSkeleton Rows="8" Columns="6" />
}
else if (MaterialsState.ErrorMessage is not null)
{
    <Alert Type="@AlertType.Error"
           Message="Error al cargar los materiales"
           Description="@MaterialsState.ErrorMessage"
           ShowIcon>
        <ActionTemplate>
            <Button OnClick="Retry">Reintentar</Button>
        </ActionTemplate>
    </Alert>
}
else
{
    <BaseTable TItem="Material"
               Data="MaterialsState.Items"
               Columns="_columns" />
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

## Usage in Forms

Show `<FormSkeleton>` inside Modal/Drawer when loading an edit record:

```razor
@* Pages/Materials/MaterialForm.razor — form skeleton *@

<Modal @bind-Visible="_visible" Title="@Title">
    @if (_loadingRecord)
    {
        <FormSkeleton />
    }
    else
    {
        <EditForm Model="_model" OnValidSubmit="HandleSubmit">
            @* ... form fields ... *@
        </EditForm>
    }
</Modal>

@code {
    private bool _loadingRecord;

    private async Task OpenEdit(Material record)
    {
        _loadingRecord = true;
        _visible = true;
        StateHasChanged();

        var full = await MaterialsService.GetAsync(record.Id);
        MapToModel(full);

        _loadingRecord = false;
    }
}
```

---

## When Skeleton Appears

| Trigger | Component shown |
|---|---|
| Module first loaded (state `IsLoading=true`) | `<TableSkeleton>` replaces entire table area |
| Edit button clicked (loading record from service) | `<FormSkeleton>` inside Modal/Drawer |
| Subsequent tab visits (cache warm) | Neither — data renders immediately |
| After create/update/delete (`Invalidate()` called, `LoadAsync()` re-fired) | `<TableSkeleton>` again (one re-fetch) |
