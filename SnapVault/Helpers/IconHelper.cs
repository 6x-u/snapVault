using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace SnapVault.Helpers
{
    public static class IconHelper
    {
        public static Icon CreateSnapVaultIcon()
        {
            using Bitmap bmp = new Bitmap(256, 256, PixelFormat.Format32bppArgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using LinearGradientBrush bg = new LinearGradientBrush(
                new Rectangle(0, 0, 256, 256),
                Color.FromArgb(255, 10, 10, 20),
                Color.FromArgb(255, 20, 20, 45),
                45f);
            g.FillRectangle(bg, 0, 0, 256, 256);

            using GraphicsPath hexPath = CreateHexagonPath(128, 128, 110);
            using (LinearGradientBrush hexBrush = new LinearGradientBrush(
                new Rectangle(18, 18, 220, 220),
                Color.FromArgb(200, 0, 180, 255),
                Color.FromArgb(200, 100, 0, 255),
                135f))
            {
                g.FillPath(hexBrush, hexPath);
            }
            using (Pen borderPen = new Pen(Color.FromArgb(255, 0, 220, 255), 3))
                g.DrawPath(borderPen, hexPath);

            using Font iconFont = new Font("Segoe UI", 80, FontStyle.Bold, GraphicsUnit.Pixel);
            using LinearGradientBrush textBrush = new LinearGradientBrush(
                new Rectangle(60, 70, 136, 100),
                Color.FromArgb(255, 0, 255, 255),
                Color.FromArgb(255, 255, 255, 255),
                90f);
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("SV", iconFont, textBrush, new RectangleF(0, 0, 256, 256), sf);

            using Pen neon1 = new Pen(Color.FromArgb(120, 0, 255, 200), 2);
            g.DrawLine(neon1, 40, 200, 216, 200);

            return CreateIconFromBitmap(bmp);
        }

        private static GraphicsPath CreateHexagonPath(int cx, int cy, int r)
        {
            GraphicsPath path = new GraphicsPath();
            PointF[] pts = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double angle = Math.PI / 180 * (60 * i - 30);
                pts[i] = new PointF(cx + r * (float)Math.Cos(angle), cy + r * (float)Math.Sin(angle));
            }
            path.AddPolygon(pts);
            return path;
        }

        public static Icon CreateIconFromBitmap(Bitmap bmp)
        {
            byte[] icoData = BuildIcoBytes(bmp);
            using MemoryStream ms = new MemoryStream(icoData);
            return new Icon(ms);
        }

        private static byte[] BuildIcoBytes(Bitmap bmp)
        {
            using MemoryStream ms = new MemoryStream();
            int[] sizes = { 16, 32, 48, 64, 128, 256 };
            BinaryWriter writer = new BinaryWriter(ms, System.Text.Encoding.Default, true);
            writer.Write((short)0);
            writer.Write((short)1);
            writer.Write((short)sizes.Length);

            long dirOffset = ms.Position;
            long dataOffset = dirOffset + sizes.Length * 16;

            List<byte[]> images = new List<byte[]>();
            foreach (int size in sizes)
            {
                using Bitmap resized = new Bitmap(bmp, new Size(size, size));
                using MemoryStream imgMs = new MemoryStream();
                resized.Save(imgMs, ImageFormat.Png);
                images.Add(imgMs.ToArray());
            }

            long currentOffset = dataOffset;
            for (int i = 0; i < sizes.Length; i++)
            {
                writer.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                writer.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((short)1);
                writer.Write((short)32);
                writer.Write(images[i].Length);
                writer.Write((int)currentOffset);
                currentOffset += images[i].Length;
            }

            foreach (byte[] img in images)
                writer.Write(img);

            writer.Flush();
            return ms.ToArray();
        }
    }
}
