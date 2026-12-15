using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace rental
{
    public static class ImageHelper
    {
        private const int MaxSize = 1024;     // longest side in pixels
        private const long JpegQuality = 85L; // 0-100

        public static byte[] ToBytes(Image img)
        {
            if (img == null) return null;

            // Work out the smaller size, keeping the same proportions
            double scale = System.Math.Min(1.0,
                (double)MaxSize / System.Math.Max(img.Width, img.Height));
            int w = System.Math.Max(1, (int)(img.Width * scale));
            int h = System.Math.Max(1, (int)(img.Height * scale));

            using (var resized = new Bitmap(w, h))
            {
                using (var g = Graphics.FromImage(resized))
                {
                    g.Clear(Color.White); // JPEG has no transparency
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(img, 0, 0, w, h);
                }

                var jpegCodec = ImageCodecInfo.GetImageEncoders()
                    .First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                using (var ep = new EncoderParameters(1))
                using (var ms = new MemoryStream())
                {
                    ep.Param[0] = new EncoderParameter(Encoder.Quality, JpegQuality);
                    resized.Save(ms, jpegCodec, ep);
                    return ms.ToArray();
                }
            }
        }

        public static Image FromBytes(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            using (var ms = new MemoryStream(data))
            using (var temp = Image.FromStream(ms))
                return new Bitmap(temp);  
        }
    }
}