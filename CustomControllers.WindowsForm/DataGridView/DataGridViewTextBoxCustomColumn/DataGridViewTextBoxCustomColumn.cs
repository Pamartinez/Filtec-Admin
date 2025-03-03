using System.ComponentModel;

namespace CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn;

public class DataGridViewTextBoxCustomColumn : DataGridViewTextBoxColumn
{
    public DataGridViewTextBoxCustomColumn()
    {
        CellTemplate = new DataGridViewTextBoxCustomCell();
    }

    public event Func<object, DataGridViewTextBoxCell, object?>? DoWork;

    internal object? OnDoWork(object dataBoundItem, DataGridViewTextBoxCell cell)
    {
        return DoWork?.Invoke(dataBoundItem,cell);
    }
}

internal class DataGridViewTextBoxCustomCell : DataGridViewTextBoxCell
{
    protected override object GetFormattedValue(object? value,
        int rowIndex,
        ref DataGridViewCellStyle cellStyle,
        TypeConverter valueTypeConverter,
        TypeConverter formattedValueTypeConverter,
        DataGridViewDataErrorContexts context)
    {
        if (OwningColumn is DataGridViewTextBoxCustomColumn customColumn)
        {
            var dataBoundItem = DataGridView?.Rows[rowIndex].DataBoundItem;
            value = customColumn.OnDoWork(dataBoundItem, this);
            if (value is not null)
            {
                return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter,
                    formattedValueTypeConverter, context);
            }
        }

        return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter,
            formattedValueTypeConverter, context);
    }
}