namespace Filtec.Formula.Calculator;

public partial class BaseForm : Form
{
    public BaseForm()
    {
        InitializeComponent();
    }

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    protected override void WndProc(ref Message m)
    {
        if (IsMdiChild)
        {
            if (m.Msg == WM_NCLBUTTONDOWN && m.WParam.ToInt32() == HTCAPTION)
            {
                return; // Ignore dragging attempt
            }
        }

        base.WndProc(ref m);
    }
}