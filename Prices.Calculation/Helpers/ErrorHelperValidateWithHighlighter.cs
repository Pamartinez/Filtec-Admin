//using CustomControllers.WindowsForm;
//using DevComponents.DotNetBar.Validator;
//using Library;
//using Telerik.WinControls.UI;

//namespace Prices.Calculation.Helpers;

//public static class ErrorHelperValidateWithHighlighter
//{
//    public static void Validate(this ErrorProvider errorProvider, RadMaskedEditBox txtbox, Highlighter highlighter, eHighlightColor color, decimal minimum, string message, ref bool valid)
//    {
//        try
//        {
//            if (txtbox.Value.CurrencyToDecimal() < minimum)
//            {
//                highlighter.SetHighlightColor(txtbox, color);
//                errorProvider.SetError(txtbox, message);
//                valid = false;
//            }
//            else
//            {
//                highlighter.SetHighlightColor(txtbox, eHighlightColor.None);
//            }
//        }
//        catch
//        {
//            highlighter.SetHighlightColor(txtbox, color);
//            valid = false;
//        }
//    }
//    public static void Validate(this ErrorProvider errorProvider, TextBox txtbox, Highlighter highlighter, eHighlightColor color, decimal minimum, string message, ref bool valid)
//    {
//        try
//        {
//            if (txtbox.Text.CurrencyToDecimal() < minimum)
//            {
//                highlighter.SetHighlightColor(txtbox, color);
//                errorProvider.SetError(txtbox, message);
//                valid = false;
//            }
//            else
//            {
//                highlighter.SetHighlightColor(txtbox, eHighlightColor.None);
//            }
//        }
//        catch
//        {
//            highlighter.SetHighlightColor(txtbox, color);
//            valid = false;
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, NumericTextBox txtbox, Highlighter highlighter, eHighlightColor color, decimal minimum, string message, ref bool valid)
//    {
//        try
//        {
//            if (Convert.ToDecimal(txtbox.Text) < minimum)
//            {
//                highlighter.SetHighlightColor(txtbox, color);
//                errorProvider.SetError(txtbox, message);
//                valid = false;
//            }
//            else
//            {
//                highlighter.SetHighlightColor(txtbox, eHighlightColor.None);
//            }
//        }
//        catch
//        {
//            highlighter.SetHighlightColor(txtbox, color);
//            valid = false;
//        }
//    }


//    public static void Validate(this ErrorProvider errorProvider, TextBox txtbox, Highlighter highlighter, eHighlightColor color, string message, ref bool valid)
//    {
//        if (string.IsNullOrEmpty(txtbox.Text))
//        {
//            highlighter.SetHighlightColor(txtbox, color);
//            errorProvider.SetError(txtbox, message);
//            valid = false;
//        }
//        else
//        {
//            highlighter.SetHighlightColor(txtbox, eHighlightColor.None);
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, RadDropDownList cb, Highlighter highlighter, eHighlightColor color, string message, ref bool valid)
//    {
//        if (cb.SelectedIndex == -1)
//        {
//            highlighter.SetHighlightColor(cb, color);
//            errorProvider.SetError(cb, message);
//            valid = false;
//        }
//        else
//        {
//            highlighter.SetHighlightColor(cb, eHighlightColor.None);
//        }
//    }


//    public static void Validate(this ErrorProvider errorProvider, ComboBox cb, Highlighter highlighter, eHighlightColor color, string message, ref bool valid)
//    {
//        if (cb.SelectedIndex == -1)
//        {
//            highlighter.SetHighlightColor(cb, color);
//            errorProvider.SetError(cb, message);
//            valid = false;
//        }
//        else
//        {
//            highlighter.SetHighlightColor(cb, eHighlightColor.None);
//        }
//    }

//    public static void Validate(this ErrorProvider errorProvider, Control control, Func<bool> func, Highlighter highlighter, eHighlightColor color, string message,
//        ref bool valid)
//    {
//        if (func())
//        {
//            highlighter.SetHighlightColor(control, color);
//            errorProvider.SetError(control, message);
//            valid = false;
//        }
//        else
//        {
//            highlighter.SetHighlightColor(control, eHighlightColor.None);
//        }
//    }
//}