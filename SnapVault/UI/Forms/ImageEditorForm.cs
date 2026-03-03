using System.Drawing.Drawing2D;
using SnapVault.Services;

namespace SnapVault.UI.Forms
{
    public class ImageEditorForm : Form
    {
        private Bitmap _original;
        private Bitmap _current;
        private Bitmap _displayBitmap;
        private readonly ScreenshotService _screenshotService;
        private readonly SettingsService _settings;
        private PictureBox _canvas = null!;
        private Panel _toolPanel = null!;

        private bool _isDrawing;
        private Point _lastPoint;
        private EditorTool _activeTool = EditorTool.Select;
        private Color _drawColor = Color.FromArgb(255, 0, 200, 255);
        private int _brushSize = 4;
        private Rectangle _cropRect;
        private bool _cropping;
        private Point _cropStart;

        private TrackBar _tbBrightness = null!, _tbContrast = null!;

        private enum EditorTool { Select, Draw, Text, Blur, Crop }

        public ImageEditorForm(Bitmap image, ScreenshotService svc, SettingsService settings)
        {
            _original = image;
            _current = (Bitmap)image.Clone();
            _displayBitmap = (Bitmap)_current.Clone();
            _screenshotService = svc;
            _settings = settings;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "SnapVault — محرر الصور";
            Size = new Size(1100, 720);
            MinimumSize = new Size(800, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = SnapVaultTheme.Background;
            ForeColor = SnapVaultTheme.TextPrimary;
            ShowInTaskbar = true;

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _toolPanel = BuildToolPanel();
            mainLayout.Controls.Add(_toolPanel, 0, 0);

            var canvasPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(255, 5, 7, 15), AutoScroll = true };
            _canvas = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill,
                BackColor = Color.Transparent, Image = _displayBitmap, Cursor = Cursors.Cross
            };
            _canvas.MouseDown += Canvas_MouseDown;
            _canvas.MouseMove += Canvas_MouseMove;
            _canvas.MouseUp += Canvas_MouseUp;
            _canvas.Paint += Canvas_Paint;
            canvasPanel.Controls.Add(_canvas);
            mainLayout.Controls.Add(canvasPanel, 1, 0);

            Controls.Add(mainLayout);
        }

        private Panel BuildToolPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = SnapVaultTheme.Surface, Padding = new Padding(12) };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.Transparent };

            flow.Controls.Add(MakeSectionLabel("الأدوات"));
            flow.Controls.Add(MakeToolButton("✏  رسم", () => SetTool(EditorTool.Draw)));
            flow.Controls.Add(MakeToolButton("🔤  نص", AddText));
            flow.Controls.Add(MakeToolButton("✂  قص", () => SetTool(EditorTool.Crop)));
            flow.Controls.Add(MakeToolButton("💧  ضبابي", () => SetTool(EditorTool.Blur)));
            flow.Controls.Add(MakeToolButton("🎨  لون", PickColor));
            flow.Controls.Add(MakeToolButton("↩  تراجع", Reset));
            flow.Controls.Add(MakeToolButton("📐  تغيير الحجم", ResizeImage));
            flow.Controls.Add(MakeToolButton("🔄  تدوير 90°", RotateImage));

            flow.Controls.Add(MakeSectionLabel("السطوع"));
            _tbBrightness = MakeTrackBar(-100, 100, 0);
            _tbBrightness.Scroll += (_, _) => ApplyAdjustments();
            flow.Controls.Add(_tbBrightness);

            flow.Controls.Add(MakeSectionLabel("التباين"));
            _tbContrast = MakeTrackBar(-100, 100, 0);
            _tbContrast.Scroll += (_, _) => ApplyAdjustments();
            flow.Controls.Add(_tbContrast);

            flow.Controls.Add(MakeSectionLabel("الفلاتر"));
            flow.Controls.Add(MakeToolButton("رمادي", ApplyGrayscale));
            flow.Controls.Add(MakeToolButton("بني", ApplySepia));
            flow.Controls.Add(MakeToolButton("عكس", ApplyInvert));
            flow.Controls.Add(MakeToolButton("حدّة", ApplySharpen));

            flow.Controls.Add(MakeSectionLabel("حفظ"));
            var btnSave = SnapVaultTheme.CreateButton("💾  حفظ", SnapVaultTheme.Accent);
            btnSave.Width = 190;
            btnSave.Click += (_, _) => SaveImage();
            flow.Controls.Add(btnSave);

            panel.Controls.Add(flow);
            return panel;
        }

        private void SetTool(EditorTool tool) => _activeTool = tool;

        private void Canvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            Point imgPt = CanvasToImage(e.Location);
            _isDrawing = true;
            _lastPoint = imgPt;
            if (_activeTool == EditorTool.Crop) { _cropStart = imgPt; _cropping = true; }
        }

        private void Canvas_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_isDrawing) return;
            Point imgPt = CanvasToImage(e.Location);
            if (_activeTool == EditorTool.Draw) DrawLine(_lastPoint, imgPt);
            else if (_activeTool == EditorTool.Blur) ApplyBlurAt(imgPt);
            else if (_activeTool == EditorTool.Crop) { _cropRect = MakeRect(_cropStart, imgPt); _canvas.Invalidate(); }
            _lastPoint = imgPt;
        }

        private void Canvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!_isDrawing) return;
            _isDrawing = false;
            if (_activeTool == EditorTool.Crop && _cropping) { ApplyCrop(); _cropping = false; }
            RefreshCanvas();
        }

        private void Canvas_Paint(object? sender, PaintEventArgs e)
        {
            if (_activeTool == EditorTool.Crop && _cropping && _cropRect.Width > 0)
            {
                using Pen p = new Pen(Color.FromArgb(255, 0, 220, 255), 2) { DashStyle = DashStyle.Dash };
                e.Graphics.DrawRectangle(p, ImageToCanvas(_cropRect));
            }
        }

        private void DrawLine(Point from, Point to)
        {
            using Graphics g = Graphics.FromImage(_current);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen pen = new Pen(_drawColor, _brushSize) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, from, to);
            RefreshCanvas();
        }

        private void ApplyBlurAt(Point center)
        {
            int radius = 20;
            Rectangle r = new Rectangle(center.X - radius, center.Y - radius, radius * 2, radius * 2);
            r.Intersect(new Rectangle(0, 0, _current.Width, _current.Height));
            if (r.Width <= 0 || r.Height <= 0) return;
            for (int y = r.Top; y < r.Bottom; y += 3)
                for (int x = r.Left; x < r.Right; x += 3)
                {
                    Color avg = AvgColor(x, y, 5);
                    for (int dy = 0; dy < 3 && y + dy < r.Bottom; dy++)
                        for (int dx = 0; dx < 3 && x + dx < r.Right; dx++)
                            _current.SetPixel(x + dx, y + dy, avg);
                }
            RefreshCanvas();
        }

        private Color AvgColor(int cx, int cy, int size)
        {
            int r = 0, g = 0, b = 0, count = 0;
            for (int dy = -size; dy <= size; dy++)
                for (int dx = -size; dx <= size; dx++)
                {
                    int nx = cx + dx, ny = cy + dy;
                    if (nx < 0 || ny < 0 || nx >= _current.Width || ny >= _current.Height) continue;
                    Color c = _current.GetPixel(nx, ny);
                    r += c.R; g += c.G; b += c.B; count++;
                }
            if (count == 0) return Color.Black;
            return Color.FromArgb(r / count, g / count, b / count);
        }

        private void ApplyCrop()
        {
            if (_cropRect.Width < 4 || _cropRect.Height < 4) return;
            Rectangle safe = _cropRect;
            safe.Intersect(new Rectangle(0, 0, _current.Width, _current.Height));
            if (safe.Width <= 0 || safe.Height <= 0) return;
            Bitmap cropped = new Bitmap(safe.Width, safe.Height);
            using Graphics g = Graphics.FromImage(cropped);
            g.DrawImage(_current, 0, 0, safe, GraphicsUnit.Pixel);
            _current.Dispose();
            _current = cropped;
            _cropRect = Rectangle.Empty;
        }

        private void ApplyAdjustments()
        {
            _current.Dispose();
            _current = (Bitmap)_original.Clone();
            float brightness = _tbBrightness.Value / 255f;
            float contrast = 1f + _tbContrast.Value / 100f;
            for (int y = 0; y < _current.Height; y++)
                for (int x = 0; x < _current.Width; x++)
                {
                    Color c = _current.GetPixel(x, y);
                    int nr = Clamp((int)((c.R / 255f * contrast + brightness) * 255));
                    int ng = Clamp((int)((c.G / 255f * contrast + brightness) * 255));
                    int nb = Clamp((int)((c.B / 255f * contrast + brightness) * 255));
                    _current.SetPixel(x, y, Color.FromArgb(c.A, nr, ng, nb));
                }
            RefreshCanvas();
        }

        private void ApplyGrayscale()
        {
            for (int y = 0; y < _current.Height; y++)
                for (int x = 0; x < _current.Width; x++)
                {
                    Color c = _current.GetPixel(x, y);
                    int g = (int)(c.R * 0.299 + c.G * 0.587 + c.B * 0.114);
                    _current.SetPixel(x, y, Color.FromArgb(c.A, g, g, g));
                }
            RefreshCanvas();
        }

        private void ApplySepia()
        {
            for (int y = 0; y < _current.Height; y++)
                for (int x = 0; x < _current.Width; x++)
                {
                    Color c = _current.GetPixel(x, y);
                    int r = Clamp((int)(c.R * .393 + c.G * .769 + c.B * .189));
                    int g = Clamp((int)(c.R * .349 + c.G * .686 + c.B * .168));
                    int b = Clamp((int)(c.R * .272 + c.G * .534 + c.B * .131));
                    _current.SetPixel(x, y, Color.FromArgb(c.A, r, g, b));
                }
            RefreshCanvas();
        }

        private void ApplyInvert()
        {
            for (int y = 0; y < _current.Height; y++)
                for (int x = 0; x < _current.Width; x++)
                {
                    Color c = _current.GetPixel(x, y);
                    _current.SetPixel(x, y, Color.FromArgb(c.A, 255 - c.R, 255 - c.G, 255 - c.B));
                }
            RefreshCanvas();
        }

        private void ApplySharpen()
        {
            Bitmap src = (Bitmap)_current.Clone();
            int[,] kernel = { { 0, -1, 0 }, { -1, 5, -1 }, { 0, -1, 0 } };
            for (int y = 1; y < src.Height - 1; y++)
                for (int x = 1; x < src.Width - 1; x++)
                {
                    int r = 0, g = 0, b = 0;
                    for (int ky = -1; ky <= 1; ky++)
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            Color c = src.GetPixel(x + kx, y + ky);
                            int k = kernel[ky + 1, kx + 1];
                            r += c.R * k; g += c.G * k; b += c.B * k;
                        }
                    _current.SetPixel(x, y, Color.FromArgb(src.GetPixel(x, y).A, Clamp(r), Clamp(g), Clamp(b)));
                }
            src.Dispose();
            RefreshCanvas();
        }

        private void AddText()
        {
            string? txt = Prompt("أدخل النص:");
            if (string.IsNullOrEmpty(txt)) return;
            using Graphics g = Graphics.FromImage(_current);
            using Font f = new Font("Segoe UI", 24, FontStyle.Bold);
            g.DrawString(txt, f, new SolidBrush(_drawColor), 20, 20);
            RefreshCanvas();
        }

        private void PickColor()
        {
            using ColorDialog cd = new ColorDialog { Color = _drawColor };
            if (cd.ShowDialog() == DialogResult.OK) _drawColor = cd.Color;
        }

        private void Reset() { _current.Dispose(); _current = (Bitmap)_original.Clone(); _tbBrightness.Value = 0; _tbContrast.Value = 0; RefreshCanvas(); }

        private void ResizeImage()
        {
            string? input = Prompt($"العرض الجديد (الحالي: {_current.Width}):");
            if (!int.TryParse(input, out int newW) || newW <= 0) return;
            int newH = (int)((float)newW / _current.Width * _current.Height);
            Bitmap resized = new Bitmap(_current, new Size(newW, newH));
            _current.Dispose();
            _current = resized;
            RefreshCanvas();
        }

        private void RotateImage()
        {
            _current.RotateFlip(RotateFlipType.Rotate90FlipNone);
            RefreshCanvas();
        }

        private void SaveImage()
        {
            string path = _screenshotService.SaveCapture(_current, _settings.Settings.DefaultImageFormat);
            MessageBox.Show($"تم الحفظ في:\n{path}", "SnapVault", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshCanvas()
        {
            _displayBitmap?.Dispose();
            _displayBitmap = (Bitmap)_current.Clone();
            _canvas.Image = _displayBitmap;
            _canvas.Invalidate();
        }

        private Point CanvasToImage(Point p)
        {
            if (_canvas.Image == null) return p;
            Rectangle imgRect = GetImageRectInPictureBox(_canvas);
            float ox = (float)(p.X - imgRect.X) / imgRect.Width * _current.Width;
            float oy = (float)(p.Y - imgRect.Y) / imgRect.Height * _current.Height;
            return new Point((int)Math.Max(0, Math.Min(_current.Width - 1, ox)), (int)Math.Max(0, Math.Min(_current.Height - 1, oy)));
        }

        private Rectangle ImageToCanvas(Rectangle r)
        {
            Rectangle imgRect = GetImageRectInPictureBox(_canvas);
            float sx = (float)imgRect.Width / _current.Width;
            float sy = (float)imgRect.Height / _current.Height;
            return new Rectangle((int)(r.X * sx + imgRect.X), (int)(r.Y * sy + imgRect.Y), (int)(r.Width * sx), (int)(r.Height * sy));
        }

        private static Rectangle GetImageRectInPictureBox(PictureBox pb)
        {
            if (pb.Image == null) return pb.ClientRectangle;
            float pw = pb.ClientSize.Width, ph = pb.ClientSize.Height;
            float iw = pb.Image.Width, ih = pb.Image.Height;
            float scale = Math.Min(pw / iw, ph / ih);
            int w = (int)(iw * scale), h = (int)(ih * scale);
            return new Rectangle((int)((pw - w) / 2), (int)((ph - h) / 2), w, h);
        }

        private static Rectangle MakeRect(Point a, Point b) =>
            new Rectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));

        private static int Clamp(int v) => Math.Max(0, Math.Min(255, v));

        private static string? Prompt(string message)
        {
            Form f = new Form { Text = "SnapVault", Size = new Size(400, 130), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, StartPosition = FormStartPosition.CenterScreen, BackColor = SnapVaultTheme.Background };
            var lbl = new Label { Text = message, ForeColor = SnapVaultTheme.TextSecondary, Location = new Point(12, 12), AutoSize = true };
            var txt = new TextBox { Location = new Point(12, 36), Width = 356, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary, BorderStyle = BorderStyle.FixedSingle };
            var btn = new Button { Text = "موافق", Location = new Point(293, 64), Width = 75, BackColor = SnapVaultTheme.Accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            btn.Click += (_, _) => { f.DialogResult = DialogResult.OK; f.Close(); };
            f.Controls.AddRange(new Control[] { lbl, txt, btn });
            f.AcceptButton = btn;
            return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }

        private static Label MakeSectionLabel(string text) =>
            new Label { Text = text, ForeColor = SnapVaultTheme.Accent, Font = new Font("Segoe UI", 10, FontStyle.Bold, GraphicsUnit.Pixel), AutoSize = true, Padding = new Padding(0, 8, 0, 2) };

        private Button MakeToolButton(string text, Action action)
        {
            var btn = new Button
            {
                Text = text, Width = 190, Height = 32, FlatStyle = FlatStyle.Flat,
                BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary,
                Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel),
                TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = SnapVaultTheme.Border;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 0, 200, 255);
            btn.Click += (_, _) => action();
            return btn;
        }

        private static TrackBar MakeTrackBar(int min, int max, int val) =>
            new TrackBar { Minimum = min, Maximum = max, Value = val, Width = 190, TickFrequency = 50, BackColor = SnapVaultTheme.Surface };

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _original?.Dispose(); _current?.Dispose(); _displayBitmap?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
