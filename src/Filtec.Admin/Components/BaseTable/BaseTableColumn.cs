using System.Linq.Expressions;
using AntDesign;
using AntDesign.TableModels;
using Microsoft.AspNetCore.Components;

namespace Filtec.Admin.Components.BaseTable;

public class BaseTableColumn<TItem>
{
    public string Title { get; init; } = "";

    /// Property expression for direct model fields — renders as PropertyColumn (type-aware sort).
    public Expression<Func<TItem, object?>>? Property { get; init; }

    /// Function for computed/derived values — renders as Column. Ignored when CustomCell is set.
    public Func<TItem, object?>? GetValue { get; init; }

    public ColumnType Type { get; init; } = ColumnType.Text;

    public bool Sortable { get; init; } = true;

    /// Custom sort comparer — overrides the default GetDefaultSorter(ColumnType). Nulls must be handled.
    public Func<object?, object?, int>? SorterCompare { get; init; }

    public string? Width { get; init; }

    /// Pins column: "left" or "right". Requires ScrollX on BaseTable.
    public string? Fixed { get; init; }

    public ColumnAlign Align { get; init; } = ColumnAlign.Left;

    public bool Ellipsis { get; init; }

    public bool Hidden { get; init; }

    /// Custom cell content — overrides Type/Currency/GetValue for rendering.
    public RenderFragment<TItem>? CustomCell { get; init; }

    /// Footer row value computed from all rows.
    public Func<IEnumerable<TItem>, object?>? FooterValue { get; init; }

    // ── AntDesign built-in column filters (opt-in; null/default ⇒ no filter, unchanged) ──

    /// Discrete filter entries shown in the column's built-in filter dropdown.
    public IEnumerable<TableFilter<object>>? Filters { get; init; }

    /// Predicate <c>(filterValue, cellValue) =&gt; keep</c> applied per selected filter entry.
    public Expression<Func<object, object, bool>>? OnFilter { get; init; }

    /// Single-select (radio) when false; multi-select (checkbox) when true.
    public bool FilterMultiple { get; init; } = true;

    /// Custom filter panel (e.g. a From/To date range) rendered in the column header.
    public RenderFragment? FilterDropdown { get; init; }
}
