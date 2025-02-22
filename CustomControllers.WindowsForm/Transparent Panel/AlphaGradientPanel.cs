using System.Windows.Forms;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Linq;

internal class AlphaGradientPanel : Panel
{

    public AlphaGradientPanel()
    {
        Paint += AlphaGradientPanel_Paint;
        PaddingChanged += AlphaGradientPanel_PaddingChanged;
        FontChanged += AlphaGradientPanel_FontChanged;
        SetStyle(ControlStyles.AllPaintingInWmPaint, true);
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        SetStyle(ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        _clGradient = new ColorWithAlphaCollection(this);
    }

    #region "PROPERTIES"
    private bool _bRoundCorners = true;
    [Category("Borders")]
    public bool Rounded
    {
        get { return _bRoundCorners; }
        set
        {
            _bRoundCorners = value;
            Invalidate();
        }
    }

    private Corner _eCorners = Corner.All;
    [Category("Borders")]
    public Corner Corners
    {
        get { return _eCorners; }
        set
        {
            _eCorners = value;
            Invalidate();
        }
    }

    private Color _clBorder = SystemColors.ActiveBorder;
    [Category("Borders")]
    public Color BorderColor
    {
        get { return _clBorder; }
        set
        {
            _clBorder = value;
            Invalidate();
        }
    }

    private bool _bGradient = true;
    [Category("Content")]
    public bool Gradient
    {
        get { return _bGradient; }
        set
        {
            _bGradient = value;
            Invalidate();
        }
    }

    private bool _bBorder = true;
    [Category("Borders")]
    public bool Border
    {
        get { return _bBorder; }
        set
        {
            _bBorder = value;
            Invalidate();
        }
    }

    private int _iCornerRadius = 20;
    [Category("Borders")]
    public int CornerRadius
    {
        get { return _iCornerRadius; }
        set
        {
            _iCornerRadius = value;
            Invalidate();
        }
    }

    private LinearGradientMode _gmMode = LinearGradientMode.Vertical;
    [Category("Content")]
    public LinearGradientMode GradientMode
    {
        get { return _gmMode; }
        set
        {
            _gmMode = value;
            Invalidate();
        }
    }

    private Image _imImage;
    [Category("Image")]
    public Image Image
    {
        get { return _imImage; }
        set
        {
            _imImage = value;
            Invalidate();
        }
    }

    private bool _animateImage;
    [Category("AnimateImage")]
    public bool AnimateImage
    {
        get { return _animateImage; }
        set
        {
            _animateImage = value;
            Invalidate();
        }
    }

    private ImagePosition _eImagePosition = ImagePosition.BottomRight;
    [Category("Image")]
    public ImagePosition ImagePosition
    {
        get { return _eImagePosition; }
        set
        {
            _eImagePosition = value;
            Invalidate();
        }
    }

    private Size _szImageSize = new Size(48, 48);
    [Category("Image")]
    public Size ImageSize
    {
        get { return _szImageSize; }
        set
        {
            _szImageSize = value;
            Invalidate();
        }
    }

    private int _iImageAlpha = 75;
    [Category("Image")]
    public int ImageAlpha
    {
        get { return _iImageAlpha; }
        set
        {
            _iImageAlpha = value;
            Invalidate();
        }
    }

    private Padding _pdImage = new Padding(5);
    [Category("Image")]
    public Padding ImagePadding
    {
        get { return _pdImage; }
        set
        {
            _pdImage = value;
            Invalidate();
        }
    }

    private Padding _pdContent = new Padding(0);
    [Category("Content")]
    public Padding ContentPadding
    {
        get { return _pdContent; }
        set
        {
            _pdContent = value;
            Invalidate();
        }
    }

    private bool _bGrayscale;
    [Category("Image")]
    public bool Grayscale
    {
        get { return _bGrayscale; }
        set
        {
            _bGrayscale = value;
            Invalidate();
        }
    }

    private Size _szGradient;
    [Category("Content")]
    public Size GradientSize
    {
        get { return _szGradient; }
        set
        {
            _szGradient = value;
            Invalidate();
        }
    }

    private WrapMode _wmWrap = WrapMode.Tile;
    [Category("Content")]
    public WrapMode GradientWrapMode
    {
        get { return _wmWrap; }
        set
        {
            _wmWrap = value;
            Invalidate();
        }
    }

    private float _snOffset = 1;
    [Category("Content")]
    public float GradientOffset
    {
        get { return _snOffset; }
        set
        {
            _snOffset = value;
            Invalidate();
        }
    }

    readonly ColorWithAlphaCollection _clGradient;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Content")]
    public ColorWithAlphaCollection Colors
    {
        get { return _clGradient; }
    }

    #endregion

    #region "EVENTS"
    private void AlphaGradientPanel_FontChanged(object sender, EventArgs e)
    {
        Invalidate();
    }

    private void AlphaGradientPanel_PaddingChanged(object sender, EventArgs e)
    {
        Invalidate();
    }
    #endregion

    private void AlphaGradientPanel_Paint(object sender, PaintEventArgs e)
    {
        Brush brBrush;

        var rcClient = new Rectangle(ContentPadding.Left, ContentPadding.Top, Width - ContentPadding.Right - ContentPadding.Left, Height - ContentPadding.Bottom - ContentPadding.Top);

        if (Gradient)
        {
            Rectangle rcBrush = default(Rectangle);
            if (!(GradientSize == null))
            {
                rcBrush = new Rectangle(0, 0, GradientSize.Width, GradientSize.Height);
            }
            else
            {
                rcBrush = rcClient;
            }

            if (Colors.Count > 1)
            {
                brBrush = new LinearGradientBrush(rcBrush, Color.White, Color.White, GradientMode);
                var with1 = (LinearGradientBrush)brBrush;
                if (GradientWrapMode == WrapMode.Clamp)
                    GradientWrapMode = WrapMode.Tile;
                with1.WrapMode = GradientWrapMode;
                with1.SetSigmaBellShape(_snOffset);
                var cb = new ColorBlend(Colors.Count);
                for (int i = 0; i <= Colors.Count - 1; i++)
                {
                    cb.Positions[i] = (1f / (cb.Positions.Length - 1)) * i;
                    cb.Colors[i] = Color.FromArgb(Colors[i].Alpha, Colors[i].Color.R, Colors[i].Color.G, Colors[i].Color.B);
                }
                with1.InterpolationColors = cb;
            }
            else
            {
                brBrush = new SolidBrush(Color.Transparent);
                e.Graphics.DrawString("[GRADIENT] Not enough color (at least 2 needed)", SystemFonts.DialogFont, Brushes.Black, 5, 5);
            }
        }
        else
        {
            if (Colors.Count > 0)
            {
                var cwa = Colors[0];
                brBrush = new SolidBrush(Color.FromArgb(cwa.Alpha, cwa.Color.R, cwa.Color.G, cwa.Color.B));
            }
            else
            {
                brBrush = new SolidBrush(Color.Transparent);
                e.Graphics.DrawString("[SOLID] Not enough color (at least 1 needed)", SystemFonts.DialogFont, Brushes.Black, 5, 5);
            }

        }

        e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
        e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
        e.Graphics.CompositingMode = CompositingMode.SourceOver;
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rcBorder = new Rectangle(rcClient.X, rcClient.Y, rcClient.Width - 1, rcClient.Height - 1);
        var rcContent = rcClient;

        if (Rounded)
        {
            e.Graphics.FillPath(brBrush, DrawingHelper.RoundedRect(rcContent, _iCornerRadius, Corners));
            if (Border)
            {
                e.Graphics.DrawPath(new Pen(BorderColor), DrawingHelper.RoundedRect(rcBorder, _iCornerRadius, Corners));
            }
        }
        else
        {
            e.Graphics.FillRectangle(brBrush, rcContent);
            if (Border)
            {
                e.Graphics.DrawRectangle(new Pen(BorderColor), rcBorder);
            }
        }


        //Dim brShadow As New SolidBrush(Color.FromArgb(85, 0, 0, 0))

        //e.Graphics.DrawString("This is a title", Font, brShadow, ContentPadding.Left + 2, ContentPadding.Right + 2)
        //e.Graphics.DrawString("This is a title", Font, Brushes.White, ContentPadding.Left, ContentPadding.Right)

        if (!AnimateImage)
        {
            if ((Image is not null))
            {
                var btBitmap = Image;

                ColorMatrix clrMatrix;
                if (Grayscale)
                {
                    clrMatrix = new ColorMatrix(new[]
                {
					new[] {(float) 0.299,(float) 0.299,(float) 0.299,0,0},
					new[] {(float) 0.587,(float) 0.587,(float) 0.587,0,0},
					new[] {(float) 0.114,(float) 0.114,(float) 0.114,0,0},
					new[] {0,0,0,Convert.ToSingle(ImageAlpha / 100),0},
					new float[] {0,0,0,0,1}
				});
                }
                else
                {
                    clrMatrix = new ColorMatrix(new[]
                {
					new float[] {1,0,0,0,0},
					new float[] {0,1,0,0,0},
					new float[] {0,0,1,0,0},
					new[] {0,0,0,Convert.ToSingle(ImageAlpha / 100),0},
					new float[] {0,0,0,0,1}
				});
                }

                var imgAttributes = new ImageAttributes();

                imgAttributes.SetColorMatrix(clrMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                var rcImage = default(Rectangle);
                switch (ImagePosition)
                {
                    case ImagePosition.TopLeft:
                        rcImage = new Rectangle(ContentPadding.Left + ImagePadding.Left, ImagePadding.Top + ContentPadding.Top, ImageSize.Width, ImageSize.Height);
                        break;
                    case ImagePosition.BottomRight:
                        rcImage = new Rectangle(ContentPadding.Right + rcContent.Width - ImageSize.Width - ImagePadding.Right, ContentPadding.Top + rcContent.Height - ImageSize.Height - ImagePadding.Bottom, ImageSize.Width, ImageSize.Height);
                        break;
                    case ImagePosition.TopRight:
                        rcImage = new Rectangle(ContentPadding.Right + rcContent.Width - ImageSize.Width - ImagePadding.Right, ImagePadding.Top + ContentPadding.Top, ImageSize.Width, ImageSize.Height);
                        break;
                    case ImagePosition.BottomLeft:
                        rcImage = new Rectangle(ContentPadding.Right + ImagePadding.Left, rcContent.Height - ImageSize.Height - ImagePadding.Bottom + ContentPadding.Top, ImageSize.Width, ImageSize.Height);
                        break;
                    case ImagePosition.Center:
                        rcImage = new Rectangle(((rcContent.Width - ImageSize.Width) / 2) + ContentPadding.Left, ((rcContent.Height - ImageSize.Height) / 2) + ContentPadding.Top, ImageSize.Width, ImageSize.Height);
                        break;
                }

                e.Graphics.DrawImage(btBitmap, rcImage, 0, 0, btBitmap.Width, btBitmap.Height, GraphicsUnit.Pixel, imgAttributes);
            } 
        }
        else
        {
            if (Controls.Find("animateImage", true).Length == 0)
                CreateAnimateImages();
        }
    }


    public void CreateAnimateImages()
    {
        var box = new PictureBox {Name = "animateImage",Image = Image, Size = new Size(ImageSize.Width, ImageSize.Height), SizeMode = PictureBoxSizeMode.AutoSize };
        var point = new Point
        {
            Y = (ClientRectangle.Height - box.Height) / 2,
            X = (ClientRectangle.Width - box.Width) / 2
        };
        box.Location = point;
        Controls.Add(box);
    }
}
