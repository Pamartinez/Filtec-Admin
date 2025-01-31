//using CustomControllers.WindowsForm;
//using CustomControllers.WindowsForm.TextBoxes;
//using Library;

//namespace Prices.Calculation.Helpers;

//public static partial class ErrorHelperValidate
//{
//    public static void Validate(this ErrorProvider errorProvider, RJTextBox integerInput, string message, ref bool enter)
//    {
//        if (integerInput.Text.IsNullOrWhiteSpaceOrEmpty())
//        {
//            errorProvider.SetError(integerInput, message);
//            enter = false;
//        }
//    }
//    public static void Validate(this ErrorProvider errorProvider, NumericTextBox integerInput, string message, ref bool enter)
//    {
//        if (integerInput.Value <= 0)
//        {
//            errorProvider.SetError(integerInput, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, ComboBox cb, string message, ref bool enter)
//    {
//        if (cb.SelectedIndex == -1)
//        {
//            errorProvider.SetError(cb, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, DataGridView dgv, string message, ref bool enter)
//    {
//        if (dgv.Rows.Count == 0)
//        {
//            errorProvider.SetError(dgv, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, ListView list, string message, ref bool enter)
//    {
//        if (list.Items.Count == 0)
//        {
//            errorProvider.SetError(list, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, MaskedTextBox msk, string message, ref bool enter)
//    {
//        if (!msk.MaskFull)
//        {
//            errorProvider.SetError(msk, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, TextBox txtbox, string message, ref bool enter)
//    {
//        if (string.IsNullOrEmpty(txtbox.Text))
//        {
//            errorProvider.SetError(txtbox, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, NumericTextBox txtbox, int ValorMinimo, string message, ref bool enter)
//    {
//        if (txtbox.Value < ValorMinimo)
//        {
//            errorProvider.SetError(txtbox, message);
//            enter = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, NumericTextBox txtbox, int ValorMinimo, int ValorMaximo, string message, ref bool enter)
//    {
//        var value = txtbox.Value;
//        if (value <= ValorMinimo && value >= ValorMaximo)
//        {
//            errorProvider.SetError(txtbox, message);
//            enter = false;
//        }
//    }


//    public static void Validate(this ErrorProvider errorProvider, TextBox txtbox, string comparar, string message, ref bool enter)
//    {
//        if (!txtbox.Text.Trim().Contains(comparar))
//        {
//            errorProvider.SetError(txtbox, message);
//            enter = false;
//        }
//    }

//    public static void Validate(ErrorProvider errorProvider, TextBox txtbox, TextBox txtbox2, string message, ref bool enter)
//    {
//        if (!txtbox.Text.Trim().Equals(txtbox2.Text.Trim()))
//        {
//            errorProvider.SetError(txtbox2, message);
//            enter = false;
//        }
//    }
//}