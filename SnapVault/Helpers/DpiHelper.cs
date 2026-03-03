using System.Runtime.InteropServices;

namespace SnapVault.Helpers
{
    public static class DpiHelper
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        private const int LOGPIXELSX = 88;

        public static float GetScaleFactor()
        {
            IntPtr hdc = GetDC(IntPtr.Zero);
            try
            {
                int dpi = GetDeviceCaps(hdc, LOGPIXELSX);
                return dpi / 96.0f;
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, hdc);
            }
        }

        public static Rectangle ScaleRect(Rectangle r)
        {
            float scale = GetScaleFactor();
            return new Rectangle(
                (int)(r.X * scale), (int)(r.Y * scale),
                (int)(r.Width * scale), (int)(r.Height * scale));
        }

        public static Rectangle UnscaleRect(Rectangle r)
        {
            float scale = GetScaleFactor();
            return new Rectangle(
                (int)(r.X / scale), (int)(r.Y / scale),
                (int)(r.Width / scale), (int)(r.Height / scale));
        }
    }
}
