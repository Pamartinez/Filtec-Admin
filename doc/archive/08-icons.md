# Icons

Navigation tabs and toolbar buttons use **AntBlazor's built-in icon system** — SVG icons referenced by string name, no npm packages needed.

AntBlazor ships all Ant Design icons as a built-in library. Use them via the `<Icon>` component or the `Icon` parameter on buttons, tabs, and menu items.

---

## Navigation Icons

Used in `MainLayout.razor` via AntBlazor `<Menu>` items. Order matches WinForms MainForm button order (top → bottom in sidebar, or left → right in top nav).

Icons render at the primary color (`#7B68EE`) when active; `#8c8c8c` when inactive — AntBlazor handles this automatically.

| Module | AntBlazor icon name | Nav label |
|---|---|---|
| Materiales | `experiment` | Materiales |
| Productos | `shopping` | Productos |
| Fórmulas | `function` | Fórmulas |
| Proveedores | `team` | Proveedores |
| Search Tags | `tags` | Search Tags |
| Exportar Todo | `file-excel` | Exportar Todo |

---

## Toolbar Action Button Icons

Used inside `ListToolbar.razor`. Color is controlled by the button `Type` and `Danger` parameters.

| Button | AntBlazor icon name | Button style |
|---|---|---|
| Nuevo | `plus` | `Type="@ButtonType.Primary"` |
| Editar | `edit` | `Type="@ButtonType.Primary"` + orange via CSS class |
| Eliminar | `delete` | `Danger="true"` |
| Exportar | `file-excel` | `Type="@ButtonType.Default"` + `#217346` color |
| Ver fórmulas | `unordered-list` | `Type="@ButtonType.Default"` (Materials only) |

---

## Usage in Blazor

### Sidebar navigation (MainLayout.razor)

```razor
<Menu Theme="MenuTheme.Dark" Mode="MenuMode.Inline">
    <MenuItem RouterLink="/materials" Icon="experiment">Materiales</MenuItem>
    <MenuItem RouterLink="/products"  Icon="shopping">Productos</MenuItem>
    <MenuItem RouterLink="/formulas"  Icon="function">Fórmulas</MenuItem>
    <MenuItem RouterLink="/suppliers" Icon="team">Proveedores</MenuItem>
    <MenuItem RouterLink="/search-tags" Icon="tags">Search Tags</MenuItem>
</Menu>
```

### Toolbar buttons (ListToolbar.razor)

```razor
<Button Type="@ButtonType.Primary" Icon="plus" OnClick="OnNew">Nuevo</Button>

<Button Type="@ButtonType.Primary" Icon="edit"
        Disabled="@(SelectedRow == null)"
        Class="btn-orange"
        OnClick="OnEdit">Editar</Button>

<Popconfirm Title="¿Eliminar este registro?"
            OnConfirm="OnDelete"
            Disabled="@(SelectedRow == null)">
    <Button Danger Icon="delete" Disabled="@(SelectedRow == null)">Eliminar</Button>
</Popconfirm>

<Button Icon="file-excel"
        Style="color:#217346"
        Loading="@LoadingExport"
        OnClick="OnExport">Exportar</Button>
```

### Standalone icon

```razor
@* Any icon by string name *@
<Icon Type="experiment" Theme="outline" />
<Icon Type="file-excel" Theme="outline" Style="color:#217346" />
<Icon Type="delete"     Theme="outline" Style="color:#ff4d4f; font-size:16px" />
```

### Icon themes

AntBlazor supports three icon themes via the `Theme` parameter:

| Theme value | Appearance |
|---|---|
| `outline` (default) | Line drawing |
| `fill` | Solid filled |
| `twotone` | Two-color (primary + tint) |

```razor
<Icon Type="file-excel" Theme="twotone" TwotoneColor="#217346" />
<Icon Type="delete"     Theme="twotone" TwotoneColor="#ff4d4f" />
<Icon Type="edit"       Theme="twotone" TwotoneColor="#7B68EE" />
```

---

## WinForms PNG Files (reference only)

Original PNGs are in `Filtec/Filtec.Formula.Calculator/Resources/`. They are **not copied to the web app** — AntBlazor icons replace them entirely.

| File | Was used for | AntBlazor replacement |
|---|---|---|
| `products1.png` | `btn_Materials` tab | `experiment` |
| `products.png` | `btn_Products` tab | `shopping` |
| `formula.png` | `btn_Formulas` tab | `function` |
| `Suppliers.png` | `btn_Suppliers` tab | `team` |
| `search.png` | `btn_SearchTags` tab | `tags` |
| `excel2.png` | `btn_Export` / Export All | `file-excel` |
| `add_icon.png` | New button | `plus` |
| `edit_icon.png` | Edit button | `edit` |
| `delete_icon.png` | Delete button | `delete` |
| `save_icon.png` | Save button | `save` |
| `exit_icon.png` | Cancel / Close button | `close` |
