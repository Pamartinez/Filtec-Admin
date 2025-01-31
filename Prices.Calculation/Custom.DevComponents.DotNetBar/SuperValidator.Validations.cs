using CustomControllers.WindowsForm;
using DevComponents.DotNetBar.Validator;

namespace Prices.Calculation.Custom.DevComponents.DotNetBar
{
    public partial class SuperValidator
    {
        public void Clear()
        {
            errorProvider.Clear();
        }

        public void Validate(ComboBox cb, string message, ref bool enter)
        {
            ShowError(cb, message, () => cb.SelectedIndex == -1, ref enter);
        }

        public void Validate(DataGridView dgv, string message, ref bool enter)
        {
            ShowError(dgv, message, () => dgv.Rows.Count == 0, ref enter);
        }


        public void Validate(TextBox txtbox, string message, ref bool enter)
        {
            ShowError(txtbox, message, () => string.IsNullOrEmpty(txtbox.Text), ref enter);
        }

        public void Validate(NumericTextBox txtbox, int minValue, string message, ref bool enter)
        {
            ShowError(txtbox, message, () => txtbox.Value < minValue, ref enter);
        }

        private void ShowError(Control control, string message, Func<bool> validFunc, ref bool enter)
        {
            if (validFunc())
            {
                highlighter.SetHighlightColor(control, highlightColor);
                errorProvider.SetError(control, message);
                enter = false;
            }
            else
            {
                highlighter.SetHighlightColor(control, eHighlightColor.None);
            }
        }
    }
}