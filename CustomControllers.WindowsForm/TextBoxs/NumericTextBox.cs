using Library;
using System.ComponentModel;
using System.Globalization;
using static System.Double;

namespace CustomControllers.WindowsForm.TextBoxs;

[ToolboxBitmap("NumericTextBox.ico")]
public class NumericTextBox : TextBox
{
    public int DecimalPlaces { get; set; }
    [Browsable(false)]
    //[EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public virtual double Value
    {
        get => Text.ToDouble();
        set => Text = value.ToString();
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        var decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
      
        if (e.KeyChar == '\b')
        {
            e.Handled = false;
            return;
        }

        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != decimalSeparator)
        {
            e.Handled = true;
            return;
        }

        // Ensure only one decimal separator
        if (e.KeyChar == decimalSeparator && Text.Contains(decimalSeparator.ToString()))
        {
            e.Handled = true;
            return;
        }

        // Limit decimal places while typing
        if (Text.Contains(decimalSeparator.ToString()))
        {
            int decimalIndex = Text.IndexOf(decimalSeparator);
            if (SelectionStart > decimalIndex && Text.Substring(decimalIndex + 1).Length >= DecimalPlaces)
            {
                e.Handled = true;
                return;
            }
        }
        if (e.KeyChar == '\b')
        {
            e.Handled = false;
        }
        base.OnKeyPress(e);
    }

    protected override void OnLeave(EventArgs e)
    {
        var ok = TryParse(Text, NumberStyles.Number, CultureInfo.CurrentCulture.NumberFormat, out var amount);

        Text = ok ? amount.ToNumberFormat() : 0.ToNumberFormat();
        //base.OnLeave(e);
    }

    public int GetInt32Value()
    {
        return Convert.ToInt32(Value, CultureInfo.InvariantCulture);
    }
}

public class CurrencyNumericTextBox : NumericTextBox
{
    private string CurrencySymbol => CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol;

    [Browsable(false)]
    //[EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override double Value
    {
        get => Text.CurrencyToDouble();
        set => Text = value.ToCurrency();
    }

    protected override void OnEnter(EventArgs e)
    {
        if (string.IsNullOrEmpty(Text) || !Text.StartsWith(CurrencySymbol))
        {
            Text = CurrencySymbol;
        }
        base.OnEnter(e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        if (string.IsNullOrEmpty(Text) || !Text.StartsWith(CurrencySymbol))
        {
            Text = CurrencySymbol;
            SelectionStart = Text.Length;
        }
        base.OnTextChanged(e);
    }

    protected override void OnLeave(EventArgs e)
    {
        var ok = TryParse(Text, NumberStyles.Currency,  CultureInfo.CurrentCulture.NumberFormat, out var amount);

        Text = ok ? amount.ToCurrency() : 0.ToCurrency();
        //base.OnLeave(e);
    }
}
