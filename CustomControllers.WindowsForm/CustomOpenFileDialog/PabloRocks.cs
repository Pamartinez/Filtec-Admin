using System.Drawing.Imaging;
public class PabloRocks
{
    public static byte[] Convert_to_byte(Image img)
    {
        MemoryStream ms = new MemoryStream();
        img.Save(ms, ImageFormat.Bmp);
        return ms.ToArray();
    }

    public static Image Convert_to_image(byte[] bytes)
    {
        if (bytes == null) return null;

        MemoryStream ms = new MemoryStream(bytes);
        return new Bitmap(ms);
    }

    public static Image Open_FileDialog()
    {
        OpenFileDialog controlex = new OpenFileDialog();
        controlex.AddExtension = true;
        controlex.Filter = "Image Files(*.bmp;*.jpg;*.gif;*.png)|*.bmp;*.jpg;*.gif;*.png";
        if (controlex.ShowDialog() == DialogResult.OK)
            return new Bitmap(controlex.FileName);
        return null;
    }
}