using System.Drawing;
using System.Windows.Forms;
using System;
using System.ComponentModel;

[TypeConverter(type: typeof(ColorWithAlphaTypeConverter)), DesignTimeVisible(false), ToolboxItem(false), Serializable]
internal class ColorWithAlpha : Component
{


    private Control _ctlParent;
    [Browsable(false)]
    public Control Parent
    {
        get { return _ctlParent; }
        set { _ctlParent = value; }
    }

    public ColorWithAlpha()
    {
        Invalidate();
    }

    public void Invalidate()
    {
        if ((Parent is not null))
        {
            Parent.Invalidate();
        }
    }

    private Color _clColor = SystemColors.Control;

    private int _iAlpha = 255;
    public Color Color
    {
        get { return _clColor; }
        set
        {
            _clColor = value;
            Invalidate();
        }
    }

    public int Alpha
    {
        get { return _iAlpha; }
        set
        {
            _iAlpha = value;
            Invalidate();
        }
    }

}
