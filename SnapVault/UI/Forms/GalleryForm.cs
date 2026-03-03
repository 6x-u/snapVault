using SnapVault.Helpers;
using SnapVault.Services;

namespace SnapVault.UI.Forms
{
    public class GalleryForm : Form
    {
        private readonly SettingsService _settings;
        private readonly ScreenshotService _screenshotService;
        private readonly ImageUploadService _uploadService;
        private FlowLayoutPanel _flow = null!;
        private TabControl _tabs = null!;

        public GalleryForm(SettingsService settings, ScreenshotService screenshotService, ImageUploadService uploadService)
        {
            _settings = settings;
            _screenshotService = screenshotService;
            _uploadService = uploadService;
            InitializeComponent();
            LoadFiles();
        }

        private void InitializeComponent()
        {
            Text = "SnapVault — المعرض";
            Size = new Size(1000, 680);
            MinimumSize = new Size(740, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = SnapVaultTheme.Background;
            ForeColor = SnapVaultTheme.TextPrimary;
            ShowInTaskbar = true;
            RightToLeft = RightToLeft.Yes;

            var header = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = SnapVaultTheme.Surface, Padding = new Padding(16, 0, 16, 0) };
            var title = new Label
            {
                Text = "🖼  المعرض",
                ForeColor = SnapVaultTheme.Accent,
                Font = new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft, AutoSize = true
            };
            var btnRefresh = SnapVaultTheme.CreateButton("↻  تحديث", SnapVaultTheme.TextSecondary);
            btnRefresh.Width = 110;
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.Click += (_, _) => LoadFiles();
            header.Controls.AddRange(new Control[] { title, btnRefresh });

            _tabs = new TabControl { Dock = DockStyle.Fill, BackColor = SnapVaultTheme.Background };
            _tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            _tabs.DrawItem += DrawTabItem;

            var screenshotsTab = new TabPage("لقطات الشاشة") { BackColor = SnapVaultTheme.Background, ForeColor = SnapVaultTheme.TextPrimary };
            var videosTab = new TabPage("التسجيلات") { BackColor = SnapVaultTheme.Background, ForeColor = SnapVaultTheme.TextPrimary };

            _flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true,
                BackColor = SnapVaultTheme.Background, Padding = new Padding(8)
            };
            screenshotsTab.Controls.Add(_flow);

            var videoList = new ListView { Dock = DockStyle.Fill, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary, BorderStyle = BorderStyle.None, View = View.Details, FullRowSelect = true, GridLines = false, RightToLeft = RightToLeft.No };
            videoList.Columns.Add("الملف", 400);
            videoList.Columns.Add("الحجم", 100);
            videoList.Columns.Add("التاريخ", 180);
            LoadVideoList(videoList);
            videoList.DoubleClick += (_, _) =>
            {
                if (videoList.SelectedItems.Count > 0)
                {
                    string tag = videoList.SelectedItems[0].Tag?.ToString() ?? "";
                    if (File.Exists(tag))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tag) { UseShellExecute = true });
                }
            };
            videosTab.Controls.Add(videoList);

            _tabs.TabPages.Add(screenshotsTab);
            _tabs.TabPages.Add(videosTab);

            Controls.Add(_tabs);
            Controls.Add(header);
        }

        private void DrawTabItem(object? sender, DrawItemEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush(e.State == DrawItemState.Selected ? SnapVaultTheme.SurfaceAlt : SnapVaultTheme.Surface), e.Bounds);
            e.Graphics.DrawString(_tabs.TabPages[e.Index].Text, new Font("Segoe UI", 12, e.State == DrawItemState.Selected ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel),
                new SolidBrush(e.State == DrawItemState.Selected ? SnapVaultTheme.Accent : SnapVaultTheme.TextSecondary), e.Bounds, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        }

        private void LoadFiles()
        {
            _flow.Controls.Clear();
            string dir = _settings.Settings.SavePath;
            if (!Directory.Exists(dir)) return;

            string[] exts = { "*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif" };
            List<string> allFiles = new List<string>();
            foreach (string ext in exts)
                allFiles.AddRange(Directory.GetFiles(dir, ext).OrderByDescending(f => File.GetCreationTime(f)));

            foreach (string file in allFiles.Take(100))
            {
                try { _flow.Controls.Add(CreateThumbnail(file)); }
                catch { }
            }
        }

        private Panel CreateThumbnail(string filePath)
        {
            Panel panel = new Panel
            {
                Size = new Size(160, 140),
                BackColor = SnapVaultTheme.SurfaceAlt,
                Cursor = Cursors.Hand, Margin = new Padding(6), Tag = filePath
            };

            PictureBox pb = new PictureBox
            {
                Size = new Size(160, 115), Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(255, 5, 7, 15)
            };
            try { pb.Image = Image.FromFile(filePath); } catch { }

            Label lbl = new Label
            {
                Text = Path.GetFileName(filePath),
                ForeColor = SnapVaultTheme.TextSecondary,
                Font = new Font("Segoe UI", 9, GraphicsUnit.Pixel),
                Location = new Point(4, 118), Size = new Size(152, 18), AutoEllipsis = true,
                RightToLeft = RightToLeft.No
            };

            panel.Controls.AddRange(new Control[] { pb, lbl });
            panel.Click += (_, _) => OpenImagePreview(filePath, pb.Image as Bitmap);
            pb.Click += (_, _) => OpenImagePreview(filePath, pb.Image as Bitmap);
            return panel;
        }

        private void OpenImagePreview(string path, Bitmap? img)
        {
            if (img == null) { try { img = new Bitmap(path); } catch { return; } }
            var preview = new CapturePreviewForm((Bitmap)img.Clone(), _screenshotService, _uploadService, _settings);
            preview.Show();
        }

        private void LoadVideoList(ListView list)
        {
            string dir = _settings.Settings.VideoSavePath;
            if (!Directory.Exists(dir)) return;
            foreach (string file in Directory.GetFiles(dir, "*.mp4").Concat(Directory.GetFiles(dir, "*.mkv")).OrderByDescending(f => File.GetCreationTime(f)))
            {
                var fi = new FileInfo(file);
                var item = new ListViewItem(fi.Name) { Tag = file, ForeColor = SnapVaultTheme.TextPrimary, BackColor = SnapVaultTheme.SurfaceAlt };
                item.SubItems.Add(PathHelper.FormatFileSize(fi.Length));
                item.SubItems.Add(fi.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"));
                list.Items.Add(item);
            }
        }
    }
}
