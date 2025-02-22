using System.ComponentModel;
using Library;

namespace CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn
{
    public class DataGridViewTextBoxCurrencyColumn : DataGridViewTextBoxColumn
    {

        public DataGridViewTextBoxCurrencyColumn()
        {
            CellTemplate = new DataGridViewCurrencyCell();
        }
    }

    internal class DataGridViewCurrencyCell : DataGridViewTextBoxCell
    {
        // Override the value formatting method
        protected override object GetFormattedValue(object value,
            int rowIndex,
            ref DataGridViewCellStyle cellStyle,
            TypeConverter valueTypeConverter,
            TypeConverter formattedValueTypeConverter,
            DataGridViewDataErrorContexts context)
        {
            if (OwningColumn is DataGridViewTextBoxCurrencyColumn && value is not null)
            {
                value = Convert.ToDecimal(value).ToCurrency();
            }

            return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter,
                formattedValueTypeConverter, context);
        }
    }
}