using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace CustomControllers.WindowsForm.Buttons;

public class RJButton : Button
{
    //Fields
    private int borderSize = 0;
    private int borderRadius = 10;
    private Color borderColor = Color.PaleVioletRed;

    //Properties
    [Category("RJ Code Advance")]
    public virtual int BorderSize
    {
        get { return borderSize; }
        set
        {
            borderSize = value;
            Invalidate();
        }
    }

    [Category("RJ Code Advance")]
    //[DefaultValue(10)]
    public virtual int BorderRadius
    {
        get { return borderRadius; }
        set
        {
            borderRadius = value;
            Invalidate();
        }
    }

    [Category("RJ Code Advance")]
    public virtual Color BorderColor
    {
        get { return borderColor; }
        set
        {
            borderColor = value;
            Invalidate();
        }
    }

    [Category("RJ Code Advance")]
    public virtual Color BackgroundColor
    {
        get { return base.BackColor; }
        set
        {
            base.BackColor = value;
            OriginalBackgroundColor = value;
        }
    }

    [Category("RJ Code Advance")]
    public virtual Color TextColor
    {
        get { return ForeColor; }
        set { ForeColor = value; }
    }

    [Browsable(false)]
    public override Color BackColor
    {
        get { return base.BackColor; }
        set
        {
            base.BackColor = value;
        }
    }

    public Color OriginalBackgroundColor;
    //Constructor
    public RJButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Size = new Size(150, 40);
        BackgroundColor = Color.MediumSlateBlue;
        ForeColor = Color.White;
        Resize += Button_Resize;
        Cursor = Cursors.Hand;
        //Font = new Font(this.Font.FontFamily, this.Font.Size, FontStyle.Bold);
    }

    //private Image image;
    //[Localizable(true)]
    //public new Image? Image
    //{
    //    get => image;
    //    set
    //    {
    //        image = value;
    //        base.Image = value;
    //    }
    //}

    //private Size size;
    //public new Size Size
    //{
    //    get => base.Size;
    //    set
    //    {
    //        size = value;
    //        base.Size = value;
    //    }
    //}

    //protected override void OnFontChanged(EventArgs e)
    //{
    //    var percentageDifference = ((Convert.ToDouble(base.Size.Width) - size.Width) / size.Width) * 100;
    //    var newWidth = image.Width * (1 + (percentageDifference / 100));
    //    var newHeight = image.Height * (1 + (percentageDifference / 100));
    //    base.Image = ResizeImage(Image, newWidth, newHeight); // Initial image size
    //}

    //private Image ResizeImage(Image img, double newWidth, double newHeight)
    //{
    //    var sizeW = (int)Math.Max(newWidth, image.Width); // Ensure minimum size
    //    var sizeH = (int)Math.Max(newHeight, image.Height); // Ensure minimum size
    //    var newImage = new Bitmap(img, new Size(sizeW, sizeH));
    //    return newImage;
    //}

    //Methods
    private GraphicsPath GetFigurePath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        var curveSize = radius * 2F;

        path.StartFigure();
        path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
        path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
        path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
        path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);

        var original = BackgroundColor;

        if (!this.Enabled)
        {
            var blendFactor = 0.01f; 

            blendFactor = Math.Max(0, Math.Min(1, blendFactor));

            var red = (int)(original.R * (1 - blendFactor) + Color.LightGray.R * blendFactor);
            var green = (int)(original.G * (1 - blendFactor) + Color.LightGray.G * blendFactor);
            var blue = (int)(original.B * (1 - blendFactor) + Color.LightGray.B * blendFactor);

            BackColor = Color.FromArgb(original.A, red, green, blue);
        }
        else
        {
            BackColor = OriginalBackgroundColor;
        }

        var rectSurface = ClientRectangle;
        var rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);
        var smoothSize = 2;
        if (borderSize > 0)
            smoothSize = borderSize;

        if (borderRadius > 2) //Rounded button
        {
            using (var pathSurface = GetFigurePath(rectSurface, borderRadius))
            using (var pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize))
            using (var penSurface = new Pen(BackColor, smoothSize))
            using (var penBorder = new Pen(borderColor, borderSize))
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                //Button surface
                Region = new Region(pathSurface);
                //Draw surface border for HD result
                pevent.Graphics.DrawPath(penSurface, pathSurface);

                //Button border                    
                if (borderSize >= 1)
                    //Draw control border
                    pevent.Graphics.DrawPath(penBorder, pathBorder);
            }
        }
        else //Normal button
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.None;
            //Button surface
            Region = new Region(rectSurface);
            //Button border
            if (borderSize >= 1)
            {
                using (var penBorder = new Pen(borderColor, borderSize))
                {
                    penBorder.Alignment = PenAlignment.Inset;
                    pevent.Graphics.DrawRectangle(penBorder, 0, 0, Width - 1, Height - 1);
                }
            }
        }
    }
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Parent.BackColorChanged += new EventHandler(Container_BackColorChanged);
    }

    private void Container_BackColorChanged(object sender, EventArgs e)
    {
        Invalidate();
    }
    private void Button_Resize(object sender, EventArgs e)
    {
        if (borderRadius > Height)
            borderRadius = Height;
    }
}