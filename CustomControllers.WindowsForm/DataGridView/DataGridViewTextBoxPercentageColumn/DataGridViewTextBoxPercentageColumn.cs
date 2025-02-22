using Library;
using System.ComponentModel;

namespace CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxPercentageColumn
{
    public class DataGridViewTextBoxPercentageColumn : DataGridViewTextBoxColumn
    {
        public DataGridViewTextBoxPercentageColumn()
        {
            CellTemplate = new DataGridViewTextBoxPercentageCell();
        }
    }

    internal class DataGridViewTextBoxPercentageCell : DataGridViewTextBoxCell
    {
        protected override object GetFormattedValue(object? value,
            int rowIndex,
            ref DataGridViewCellStyle cellStyle,
            TypeConverter valueTypeConverter,
            TypeConverter formattedValueTypeConverter,
            DataGridViewDataErrorContexts context)
        {

            if (OwningColumn is DataGridViewTextBoxPercentageColumn && value is not null)
            {
                value = Convert.ToDecimal(value).ToPercentage();
            }

            return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter,
                formattedValueTypeConverter, context);
        }
    }
}