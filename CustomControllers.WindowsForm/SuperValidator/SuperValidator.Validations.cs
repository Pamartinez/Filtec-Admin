using CustomControllers.WindowsForm.TextBoxs;
using System.Text.RegularExpressions;

namespace CustomControllers.WindowsForm.SuperValidator;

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

    public void Validate(System.Windows.Forms.DataGridView dgv, string message, ref bool enter)
    {
        ShowError(dgv, message, () => dgv.Rows.Count == 0, ref enter);
    }

    public void Validate(TextBox txtbox, string message, ref bool enter)
    {
        ShowError(txtbox, message, () => string.IsNullOrEmpty(txtbox.Text.Trim()), ref enter);
    }
    public void Validate(NumericTextBox txtbox, double minValue, string message, ref bool enter)
    {
        ShowError(txtbox, message, () => txtbox.Value < minValue, ref enter);
    }

    public void Validate(NumericTextBox txtbox, int minValue, string message, ref bool enter)
    {
        ShowError(txtbox, message, () => txtbox.Value < minValue, ref enter);
    }

    public void Validate(CurrencyNumericTextBox txtbox, int minValue, string message, ref bool enter)
    {
        ShowError(txtbox, message, () => txtbox.Value < minValue, ref enter);
    }

    public void Validate(CheckedListBox checkedListBox, int minValue, string message, ref bool enter)
    {
        ShowError(checkedListBox, message, () => checkedListBox.CheckedItems.Count < minValue, ref enter);
    }

    public void ValidateEmail(TextBox txtbox, string message, ref bool enter)
    {
        var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        ShowError(txtbox, message, () => !Regex.IsMatch(txtbox.Text, pattern), ref enter);
    }

    private void ShowError(Control control, string message, Func<bool> validFunc, ref bool enter)
    {
        if (!validFunc())
        {
                
        }
        else
        {
            errorProvider.SetError(control, message);
            enter = false;
            //highlighter.SetHighlightColor(control, eHighlightColor.None);
        }
    }
}