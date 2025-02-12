//using System.Drawing.Drawing2D;
//using System.Drawing;

//namespace Library
//{
//    public static class ImageHelper
//    {
//        public static string SalvarImageServer(Image image, string folder, string name, ImageFormat rawFormat = ImageFormat.None)
//        {
//            var extension = "";
//            if (rawFormat != ImageFormat.None)
//            {
//                extension = "." + rawFormat.ImageType();
//            }
//            else
//            {
//                extension = "." + image.RawFormat.ImageType();
//            }

//            // Create a new DirectoryInfo object corresponding to the remote folder.
//            var dirInfo = new DirectoryInfo(folder);
//            if (!dirInfo.Exists)
//                dirInfo.Create();

//            var imagePath = Path.Combine(folder, name + extension);

//            if (File.Exists(imagePath))
//                File.Delete(imagePath);


//            //if (extension == ".png")
//            //{
//                image.Save(imagePath);
//            //}
//            //else
//            //{
//            //    image.ChangeBackGroundColor(Color.White).Salvar(imagePath);
//            //}

//            return imagePath;
//        }

//        public static string ImageType(this System.Drawing.Imaging.ImageFormat rawFormat)
//        {
//            if (rawFormat.Equals(System.Drawing.Imaging.ImageFormat.Bmp))
//                return "bmp";
//            if (rawFormat.Equals(System.Drawing.Imaging.ImageFormat.Gif))
//                return "gif";
//            if (rawFormat.Equals(System.Drawing.Imaging.ImageFormat.Jpeg))
//                return "jpg";
//            if (rawFormat.Equals(System.Drawing.Imaging.ImageFormat.Png))
//                return "png";
//            if (rawFormat.Equals(System.Drawing.Imaging.ImageFormat.Tiff))
//                return "tiff";
//            if (rawFormat.Equals(System.Drawing.Imaging.ImageFormat.Icon))
//                return "ico";
//            return "png";
//        }

//        public static string ImageType(this ImageFormat rawFormat)
//        {
//            switch (rawFormat)
//            {
//                case ImageFormat.Jpeg:
//                case ImageFormat.Jpg:
//                    return "jpg";
//                case ImageFormat.Png:
//                    return "png";
//                case ImageFormat.Gif:
//                    return "gif";
//                case ImageFormat.Webp:
//                    return "webp";
//                case ImageFormat.Bmp:
//                    return "bmp";
//                case ImageFormat.None:
//                default:
//                    return "";
//            }
//        }

//        public static Bitmap ResizeImage(this System.Drawing.Image imgToResize, Size size)
//        {
//            var sourceWidth = imgToResize.Width;
//            var sourceHeight = imgToResize.Height;

//            var nPercentW = (Convert.ToSingle(size.Width) / Convert.ToSingle(sourceWidth));
//            var nPercentH = (Convert.ToSingle(size.Height) / Convert.ToSingle(sourceHeight));

//            var nPercent = nPercentH < nPercentW ? nPercentH : nPercentW;

//            var destWidth = Convert.ToInt32(sourceWidth * nPercent);
//            var destHeight = Convert.ToInt32(sourceHeight * nPercent);

//            var b = new Bitmap(destWidth, destHeight);
//            var g = Graphics.FromImage(b);
//            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

//            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
//            g.Dispose();

//            return b;
//        }

//        public static System.Drawing.Image ChangeBackGroundColor(this System.Drawing.Image myImage, Color color)
//        {
//            var b = new Bitmap(myImage.Width, myImage.Height);
//            b.SetResolution(myImage.HorizontalResolution, myImage.VerticalResolution);
//            using (var g = Graphics.FromImage(b))
//            {
//                g.Clear(color);
//                g.DrawImageUnscaled(myImage, 0, 0);
//            }

//            return b;
//        }
//    }

//    public enum ImageFormat
//    {
//        None,
//        Jpg,
//        Jpeg,
//        Png,
//        Gif,
//        Webp,
//        Bmp
//    }
//}
