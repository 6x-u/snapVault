namespace SnapVault.UI.Forms
{
    public class AreaSelectionOverlayForm : Form
    {
        private Point _startPoint;
        private Rectangle _selection;
        private bool _isDragging;
        private Bitmap? _screenCapture;

        public Rectangle SelectedArea { get; private set; }

        public AreaSelectionOverlayForm()
        {
            InitForm();
            CaptureScreen();
        }

        private void InitForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            TopMost = true;
            ShowInTaskbar = false;
            Cursor = Cursors.Cross;
            DoubleBuffered = true;
            KeyPreview = true;

            Rectangle bounds = GetVirtualBounds();
            Location = new Point(bounds.Left, bounds.Top);
            Size = new Size(bounds.Width, bounds.Height);
        }

        private void CaptureScreen()
        {
            Rectangle bounds = GetVirtualBounds();
            _screenCapture = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using Graphics g = Graphics.FromImage(_screenCapture);
            g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
        }

        private static Rectangle GetVirtualBounds()
        {
            int l = int.MaxValue, t = int.MaxValue, r = int.MinValue, b = int.MinValue;
            foreach (Screen s in Screen.AllScreens)
            {
                l = Math.Min(l, s.Bounds.Left); t = Math.Min(t, s.Bounds.Top);
                r = Math.Max(r, s.Bounds.Right); b = Math.Max(b, s.Bounds.Bottom);
            }
            return new Rectangle(l, t, r - l, b - t);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (_screenCapture != null)
                g.DrawImage(_screenCapture, 0, 0);

            using SolidBrush dimBrush = new SolidBrush(Color.FromArgb(130, 0, 0, 0));
            Region fullRegion = new Region(ClientRectangle);
            if (_selection.Width > 0 && _selection.Height > 0)
            {
                fullRegion.Exclude(_selection);
                g.FillRegion(dimBrush, fullRegion);

                using Pen selPen = new Pen(Color.FromArgb(255, 0, 200, 255), 2);
                g.DrawRectangle(selPen, _selection);

                using Pen cornerPen = new Pen(Color.FromArgb(255, 0, 220, 255), 3);
                DrawCornerAccents(g, _selection, cornerPen);

                using Font infoFont = new Font("Segoe UI", 12, FontStyle.Bold);
                string dims = $" {_selection.Width} × {_selection.Height} ";
                SizeF textSize = g.MeasureString(dims, infoFont);
                int tx = _selection.X + 4;
                int ty = _selection.Y - (int)textSize.Height - 8;
                if (ty < 4) ty = _selection.Y + 4;

                using SolidBrush infoBg = new SolidBrush(Color.FromArgb(180, 0, 10, 35));
                g.FillRectangle(infoBg, tx, ty, textSize.Width, textSize.Height);
                using SolidBrush infoFg = new SolidBrush(Color.FromArgb(255, 0, 220, 255));
                g.DrawString(dims, infoFont, infoFg, tx, ty);
            }
            else
            {
                g.FillRectangle(dimBrush, ClientRectangle);
                string hint = "اسحب لتحديد المنطقة   •   ESC للإلغاء";
                using Font hintFont = new Font("Segoe UI", 14, FontStyle.Bold);
                SizeF hs = g.MeasureString(hint, hintFont);
                float hx = (Width - hs.Width) / 2f;
                float hy = (Height - hs.Height) / 2f;
                using SolidBrush hintBg = new SolidBrush(Color.FromArgb(160, 0, 10, 35));
                g.FillRectangle(hintBg, hx - 12, hy - 8, hs.Width + 24, hs.Height + 16);
                using SolidBrush hintFg = new SolidBrush(Color.FromArgb(255, 0, 200, 255));
                g.DrawString(hint, hintFont, hintFg, hx, hy);
            }
        }

        private static void DrawCornerAccents(Graphics g, Rectangle r, Pen pen)
        {
            int len = 16;
            g.DrawLine(pen, r.Left, r.Top, r.Left + len, r.Top);
            g.DrawLine(pen, r.Left, r.Top, r.Left, r.Top + len);
            g.DrawLine(pen, r.Right - len, r.Top, r.Right, r.Top);
            g.DrawLine(pen, r.Right, r.Top, r.Right, r.Top + len);
            g.DrawLine(pen, r.Left, r.Bottom - len, r.Left, r.Bottom);
            g.DrawLine(pen, r.Left, r.Bottom, r.Left + len, r.Bottom);
            g.DrawLine(pen, r.Right - len, r.Bottom, r.Right, r.Bottom);
            g.DrawLine(pen, r.Right, r.Bottom - len, r.Right, r.Bottom);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _isDragging = true;
            _startPoint = e.Location;
            _selection = Rectangle.Empty;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!_isDragging) return;
            int x = Math.Min(_startPoint.X, e.X);
            int y = Math.Min(_startPoint.Y, e.Y);
            int w = Math.Abs(e.X - _startPoint.X);
            int h = Math.Abs(e.Y - _startPoint.Y);
            _selection = new Rectangle(x, y, w, h);
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (!_isDragging || e.Button != MouseButtons.Left) return;
            _isDragging = false;
            if (_selection.Width > 10 && _selection.Height > 10)
            {
                Rectangle vb = GetVirtualBounds();
                SelectedArea = new Rectangle(_selection.X + vb.Left, _selection.Y + vb.Top, _selection.Width, _selection.Height);
                DialogResult = DialogResult.OK;
            }
            else
            {
                _selection = Rectangle.Empty;
                Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _screenCapture?.Dispose();
            base.Dispose(disposing);
        }
    }
}
