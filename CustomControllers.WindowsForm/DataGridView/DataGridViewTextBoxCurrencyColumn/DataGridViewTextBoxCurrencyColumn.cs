using System.ComponentModel;
using System.Globalization;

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
            if (OwningColumn is DataGridViewTextBoxCurrencyColumn customColumn && value != null)
            {
                value = ToCurrency(Convert.ToDecimal(value));
            }

            return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter,
                formattedValueTypeConverter, context);
        }

        public string ToCurrency(decimal value)
        {
            var parts = value.ToString(CultureInfo.InvariantCulture).Split('.');
            var decimalPart = 0;
            if (parts.Length > 1)
            {
                decimalPart = parts[1].Length;
            }

            return value.ToString("C" + decimalPart, CultureInfo.CurrentCulture);
        }
    }
}