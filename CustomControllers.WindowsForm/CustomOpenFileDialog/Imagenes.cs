using System.Drawing.Imaging;
using System.Windows.Forms;
using Telerik.WinControls;
public class Imagenes
{
    public static byte[] Convert_to_byte(Image img)
    {
        var stream = new MemoryStream();
        if (img != null)
            img.Save(stream, img.RawFormat);
        return stream.ToArray();
    }

    public static Image Convert_to_image(byte[] bytes)
    {
        if ((bytes == null) || (bytes.Length == 0))
            return null;
        return new Bitmap(new MemoryStream(bytes));
    }

    public static Image Open_FileDialog()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "JPG(.jpg)|*.jpg|JPEG(.jpeg)|*.jpeg|GIF(.gif)|*.gif|PNG(.png)|*.png|BMP(.bmp)|*.bmp"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            return new Bitmap(dialog.FileName);
        return null;
    }

    public static string Open_FileDialog_String()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "JPG(.jpg)|*.jpg|JPEG(.jpeg)|*.jpeg|GIF(.gif)|*.gif|PNG(.png)|*.png|BMP(.bmp)|*.bmp"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            return dialog.FileName;
        return String.Empty;
    }
}