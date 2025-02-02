
namespace CustomControllers.WindowsForm;

[System.Drawing.ToolboxBitmap("NumericTextBox.ico")]
public class NumericTextBox : TextBox
{
    public int DecimalPlaces { get; set; }

    protected override void OnTextChanged(EventArgs e)
    {
        if (Text.IndexOf('.') == 0)
        {
            Text = Text.Remove(0, 1);
        }

        if (Text.Length > 1)
        {
            string text = Text;
            int num = 0;
            while (num < text.Length && text.Substring(num, 1) == "0")
            {
                text = text.Remove(num, 1);
                num--;
                num++;
            }

            Text = text;
        }

        if (Text.Length == 0)
        {
            Text = "0";
        }
        base.OnTextChanged(e);
    }

    //protected override void OnKeyPress(KeyPressEventArgs e)
    //{
    //    // allows 0-9, backspace, and decimal
    //    if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
    //    {
    //        e.Handled = true;
    //        return;
    //    }

    //    // checks to make sure only 1 decimal is allowed
    //    if (e.KeyChar == 46)
    //    {
    //        if (Text.IndexOf(e.KeyChar) != -1)
    //            e.Handled = true;
    //    }

    //    base.OnKeyPress(e);
    //}

    public decimal Value => IsNullOrWhiteSpaceOrEmpty() ? 0 : Convert.ToDecimal(Text);
    
    public bool IsNullOrWhiteSpaceOrEmpty()
    {
        return string.IsNullOrEmpty(Text) || string.IsNullOrWhiteSpace(Text);
    }
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        if (e.KeyChar >= '0' && e.KeyChar <= '9')
        {
            if (DecimalPlaces >= 0 && SelectionLength == 0)
            {
                int num = Text.IndexOf('.');
                if (base.SelectionStart > num && num >= 0 && Text.Length - num - 1 >= DecimalPlaces)
                {
                    e.Handled = true;
                    return;
                }
            }

            e.Handled = false;
        }
        else if (e.KeyChar == '\b')
        {
            e.Handled = false;
        }
        else if (e.KeyChar == '-')
        {
            e.Handled = false;
        }
        else if (e.KeyChar == '.')
        {
            if (Text.Length == 0 || DecimalPlaces == 0 || Text.IndexOf('.') >= 0)
            {
                e.Handled = true;
            }
            else
            {
                e.Handled = false;
            }
        }
        else
        {
            e.Handled = true;
        }
    }
    public decimal GetDecimalValue()
    {
        return Convert.ToDecimal(Text);
    }
    public double GetDoubleValue()
    {
        return Convert.ToDouble(Text);
    }

    public float GetFloatValue()
    {
        return Convert.ToSingle(Text);
    }

    public int GetInt32Value()
    {
        return Convert.ToInt32(GetDoubleValue());
    }
}