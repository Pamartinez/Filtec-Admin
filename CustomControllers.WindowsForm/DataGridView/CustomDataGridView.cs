
using System.Windows.Forms;

namespace CustomControllers.WindowsForm.DataGridView
{
    public class CustomDataGridView : System.Windows.Forms.DataGridView
    {
        public CustomDataGridView()
        {
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AutoGenerateColumns = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToOrderColumns = false;
            TabStop = false;
            MultiSelect = false;


            EnableHeadersVisualStyles = false;
            var dataGridViewCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                SelectionBackColor = SystemColors.Highlight,
                SelectionForeColor = SystemColors.HighlightText,
                WrapMode = DataGridViewTriState.False,
                BackColor = Color.FromArgb(79, 129, 189),
                ForeColor = Color.White
            };
            ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;


            // Row styles
            DefaultCellStyle.BackColor = Color.White;
            RowsDefaultCellStyle.BackColor = Color.FromArgb(220, 230, 241);
            AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(184, 204, 242);
            DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.DataBindingComplete+=OnDataBindingComplete; 
        }

        private void OnDataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            AutoResizeColumns();
        }

        public void AutoResizeAllColumns()
        {
            AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
    }
}
