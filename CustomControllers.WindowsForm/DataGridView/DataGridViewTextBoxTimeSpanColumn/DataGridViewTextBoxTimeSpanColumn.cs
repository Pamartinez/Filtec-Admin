using System.ComponentModel;
using Library;

namespace CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxTimeSpanColumn
{
    public class DataGridViewTextBoxTimeSpanColumn : DataGridViewTextBoxColumn
    {
        public DataGridViewTextBoxTimeSpanColumn()
        {
            CellTemplate = new DataGridViewTextBoxTimeSpanColumnCell();
        }
    }

    internal class DataGridViewTextBoxTimeSpanColumnCell : DataGridViewTextBoxCell
    {
        protected override object GetFormattedValue(object? value,
            int rowIndex,
            ref DataGridViewCellStyle cellStyle,
            TypeConverter valueTypeConverter,
            TypeConverter formattedValueTypeConverter,
            DataGridViewDataErrorContexts context)
        {

            if (value is TimeSpan timeSpan)
            {
                var formattedDate = timeSpan.FormatTimeSpan();
                return base.GetFormattedValue(formattedDate, rowIndex, ref cellStyle, valueTypeConverter,
                    formattedValueTypeConverter, context);
            }

            return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter,
                formattedValueTypeConverter, context);
        }
    }
}