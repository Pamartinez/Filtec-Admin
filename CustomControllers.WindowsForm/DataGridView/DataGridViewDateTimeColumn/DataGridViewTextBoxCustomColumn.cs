using CustomControllers.WindowsForm.Properties;
using System.ComponentModel;

namespace CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn
{
    public class DataGridViewDateTimeColumn : DataGridViewTextBoxColumn
    {
        public DataGridViewDateTimeColumn()
        {
            CellTemplate = new DataGridViewDateTimeColumnCell(); 

        }
    }

    internal class DataGridViewDateTimeColumnCell : DataGridViewTextBoxCell
    {
        protected override object GetFormattedValue(object? value,
            int rowIndex,
            ref DataGridViewCellStyle cellStyle,
            TypeConverter valueTypeConverter,
            TypeConverter formattedValueTypeConverter,
            DataGridViewDataErrorContexts context)
        {

            if (value is DateTime dateTimeValue && dateTimeValue != DateTime.MinValue)
            {
                var formattedDate = dateTimeValue.ToLocalTime().ToString(Resources.DateFormat);
                return base.GetFormattedValue(formattedDate, rowIndex, ref cellStyle, valueTypeConverter,
                    formattedValueTypeConverter, context);
            }

            return base.GetFormattedValue("", rowIndex, ref cellStyle, valueTypeConverter,
                formattedValueTypeConverter, context);
        }
    }
}