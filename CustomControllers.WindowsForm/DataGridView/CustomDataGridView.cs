
namespace CustomControllers.WindowsForm.DataGridView
{
    public class CustomDataGridView : System.Windows.Forms.DataGridView
    {
        public CustomDataGridView()
        {
            AutoGenerateColumns = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToOrderColumns = false; 
            TabStop = false; 
            MultiSelect = false;


            var dataGridViewCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = SystemColors.Control,
                Font = new Font("Segoe UI", 12F),
                ForeColor = SystemColors.WindowText,
                SelectionBackColor = SystemColors.Highlight,
                SelectionForeColor = SystemColors.HighlightText,
                WrapMode = DataGridViewTriState.False
            };
            ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
        }
    }
}
