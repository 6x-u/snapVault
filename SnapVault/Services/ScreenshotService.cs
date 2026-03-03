using System.Runtime.InteropServices;
using SnapVault.Core.Models;
using SnapVault.Helpers;

namespace SnapVault.Services
{
    public class ScreenshotService
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        private readonly SettingsService _settings;

        public ScreenshotService(SettingsService settings)
        {
            _settings = settings;
        }

        public CaptureResult CaptureFullScreen()
        {
            Rectangle bounds = GetVirtualScreenBounds();
            Bitmap bmp = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
            return CreateResult(bmp, CaptureType.FullScreen);
        }

        public CaptureResult CaptureActiveWindow()
        {
            IntPtr hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero) return CaptureFullScreen();

            GetWindowRect(hwnd, out RECT r);
            Rectangle bounds = new Rectangle(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
            if (bounds.Width <= 0 || bounds.Height <= 0) return CaptureFullScreen();

            Bitmap bmp = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
            return CreateResult(bmp, CaptureType.ActiveWindow);
        }

        public CaptureResult CaptureArea(Rectangle area)
        {
            if (area.Width <= 0 || area.Height <= 0) return CaptureFullScreen();

            using Bitmap fullScreen = new Bitmap(Screen.PrimaryScreen?.Bounds.Width ?? 1920,
                                                  Screen.PrimaryScreen?.Bounds.Height ?? 1080,
                                                  System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(fullScreen))
                g.CopyFromScreen(Point.Empty, Point.Empty, fullScreen.Size, CopyPixelOperation.SourceCopy);

            Bitmap cropped = new Bitmap(area.Width, area.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using Graphics gc = Graphics.FromImage(cropped);
            gc.DrawImage(fullScreen, 0, 0, area, GraphicsUnit.Pixel);
            return CreateResult(cropped, CaptureType.Area);
        }

        public string SaveCapture(Bitmap image, string format = "png")
        {
            string dir = _settings.Settings.SavePath;
            Directory.CreateDirectory(dir);
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string path = Path.Combine(dir, $"SnapVault_{timestamp}.{format}");
            image.Save(path, GetImageFormat(format));
            return path;
        }

        private static CaptureResult CreateResult(Bitmap bmp, CaptureType type) =>
            new CaptureResult { Image = bmp, Type = type, CapturedAt = DateTime.Now };

        private static Rectangle GetVirtualScreenBounds()
        {
            int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
            foreach (Screen s in Screen.AllScreens)
            {
                left = Math.Min(left, s.Bounds.Left);
                top = Math.Min(top, s.Bounds.Top);
                right = Math.Max(right, s.Bounds.Right);
                bottom = Math.Max(bottom, s.Bounds.Bottom);
            }
            return new Rectangle(left, top, right - left, bottom - top);
        }

        public static System.Drawing.Imaging.ImageFormat GetImageFormat(string ext) => ext.ToLower() switch
        {
            "jpeg" or "jpg" => System.Drawing.Imaging.ImageFormat.Jpeg,
            "bmp" => System.Drawing.Imaging.ImageFormat.Bmp,
            "gif" => System.Drawing.Imaging.ImageFormat.Gif,
            "tiff" or "tif" => System.Drawing.Imaging.ImageFormat.Tiff,
            _ => System.Drawing.Imaging.ImageFormat.Png
        };
    }
}
