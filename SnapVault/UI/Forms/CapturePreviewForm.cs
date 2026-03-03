using SnapVault.Services;

namespace SnapVault.UI.Forms
{
    public class CapturePreviewForm : Form
    {
        private readonly Bitmap _image;
        private readonly ScreenshotService _screenshotService;
        private readonly ImageUploadService _uploadService;
        private readonly SettingsService _settings;
        private PictureBox _preview = null!;
        private Button _btnSave = null!, _btnCopy = null!, _btnUpload = null!, _btnEdit = null!, _btnCancel = null!;
        private Label _lblStatus = null!;

        public CapturePreviewForm(Bitmap image, ScreenshotService screenshotService, ImageUploadService uploadService, SettingsService settings)
        {
            _image = image;
            _screenshotService = screenshotService;
            _uploadService = uploadService;
            _settings = settings;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "SnapVault — معاينة اللقطة";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(860, 620);
            MinimumSize = new Size(600, 450);
            BackColor = SnapVaultTheme.Background;
            ForeColor = SnapVaultTheme.TextPrimary;
            ShowInTaskbar = true;
            TopMost = true;
            RightToLeft = RightToLeft.Yes;

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(12),
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            Label titleLabel = new Label
            {
                Text = "📸  معاينة اللقطة",
                ForeColor = SnapVaultTheme.Accent,
                Font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(titleLabel, 0, 0);

            Panel previewPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(255, 5, 7, 15),
                Padding = new Padding(4)
            };
            _preview = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = _image,
                BackColor = Color.Transparent
            };
            previewPanel.Controls.Add(_preview);
            layout.Controls.Add(previewPanel, 0, 1);

            FlowLayoutPanel btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0),
                WrapContents = false
            };

            _btnSave = SnapVaultTheme.CreateButton("💾  حفظ", SnapVaultTheme.Accent);
            _btnSave.Width = 120;
            _btnSave.Click += BtnSave_Click;

            _btnCopy = SnapVaultTheme.CreateButton("📋  نسخ", SnapVaultTheme.TextSecondary);
            _btnCopy.Width = 120;
            _btnCopy.Click += BtnCopy_Click;

            _btnUpload = SnapVaultTheme.CreateButton("☁  رفع", SnapVaultTheme.AccentSecondary);
            _btnUpload.Width = 120;
            _btnUpload.Click += BtnUpload_Click;

            _btnEdit = SnapVaultTheme.CreateButton("✏  تعديل", Color.FromArgb(255, 255, 180, 0));
            _btnEdit.Width = 120;
            _btnEdit.Click += BtnEdit_Click;

            _btnCancel = SnapVaultTheme.CreateButton("✕  إلغاء", SnapVaultTheme.Danger);
            _btnCancel.Width = 110;
            _btnCancel.Click += (_, _) => { _image.Dispose(); Close(); };

            _lblStatus = new Label
            {
                AutoSize = false, Width = 280, Height = 38,
                ForeColor = SnapVaultTheme.Success,
                Font = new Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Visible = false
            };

            btnPanel.Controls.AddRange(new Control[] { _btnSave, _btnCopy, _btnUpload, _btnEdit, _btnCancel, _lblStatus });
            layout.Controls.Add(btnPanel, 0, 2);
            Controls.Add(layout);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string format = _settings.Settings.DefaultImageFormat;
            string path = _screenshotService.SaveCapture(_image, format);
            ShowStatus($"✔ تم الحفظ: {Path.GetFileName(path)}");
        }

        private void BtnCopy_Click(object? sender, EventArgs e)
        {
            Clipboard.SetImage(_image);
            ShowStatus("✔ تم النسخ للحافظة");
        }

        private async void BtnUpload_Click(object? sender, EventArgs e)
        {
            _btnUpload.Enabled = false;
            ShowStatus("⏳ جاري الرفع...");
            string? url = await _uploadService.UploadBitmapAsync(_image);
            if (url != null)
            {
                Clipboard.SetText(url);
                ShowStatus("✔ تم الرفع — الرابط منسوخ!");
            }
            else
            {
                ShowStatus("✕ فشل الرفع", SnapVaultTheme.Danger);
            }
            _btnUpload.Enabled = true;
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            var editor = new ImageEditorForm((Bitmap)_image.Clone(), _screenshotService, _settings);
            editor.Show();
            Close();
        }

        private void ShowStatus(string text, Color? color = null)
        {
            _lblStatus.Text = text;
            _lblStatus.ForeColor = color ?? SnapVaultTheme.Success;
            _lblStatus.Visible = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _image.Dispose();
            base.Dispose(disposing);
        }
    }
}
