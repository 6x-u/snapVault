using SnapVault.Helpers;
using SnapVault.Services;

namespace SnapVault.UI.Forms
{
    public class RecorderPreviewForm : Form
    {
        private readonly string _videoPath;
        private readonly ImageUploadService? _uploadService;
        private Label? _lblUploadStatus;

        public RecorderPreviewForm(string videoPath, SettingsService? settings = null)
        {
            _videoPath = videoPath;
            if (settings != null) _uploadService = new ImageUploadService(settings);
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "SnapVault — معاينة التسجيل";
            Size = new Size(600, 360);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = SnapVaultTheme.Background;
            ForeColor = SnapVaultTheme.TextPrimary;
            ShowInTaskbar = true;
            RightToLeft = RightToLeft.Yes;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 5 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var titleLabel = new Label
            {
                Text = "⏹  اكتمل التسجيل",
                ForeColor = SnapVaultTheme.Success,
                Font = new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(titleLabel, 0, 0);

            var fileInfo = new FileInfo(_videoPath);
            var infoPanel = new Panel { Dock = DockStyle.Fill, BackColor = SnapVaultTheme.SurfaceAlt, Padding = new Padding(12) };
            var lblFile = new Label
            {
                Text = $"📂  {Path.GetFileName(_videoPath)}\n🗂  {PathHelper.FormatFileSize(fileInfo.Exists ? fileInfo.Length : 0)}   📍  {Path.GetDirectoryName(_videoPath)}",
                ForeColor = SnapVaultTheme.TextPrimary,
                Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel),
                Dock = DockStyle.Fill, AutoSize = false, RightToLeft = RightToLeft.No
            };
            infoPanel.Controls.Add(lblFile);
            layout.Controls.Add(infoPanel, 0, 1);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            var btnOpen = SnapVaultTheme.CreateButton("📂  فتح الملف", SnapVaultTheme.Accent);
            btnOpen.Width = 130;
            btnOpen.Click += (_, _) =>
            {
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(_videoPath) { UseShellExecute = true }); }
                catch { }
            };

            var btnFolder = SnapVaultTheme.CreateButton("📁  فتح المجلد", SnapVaultTheme.TextSecondary);
            btnFolder.Width = 130;
            btnFolder.Click += (_, _) =>
            {
                try { System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{_videoPath}\""); }
                catch { }
            };

            var btnUpload = SnapVaultTheme.CreateButton("☁  رفع", SnapVaultTheme.AccentSecondary);
            btnUpload.Width = 100;
            btnUpload.Click += async (_, _) => await UploadVideo(btnUpload);

            var btnDelete = SnapVaultTheme.CreateButton("🗑  حذف", SnapVaultTheme.Danger);
            btnDelete.Width = 100;
            btnDelete.Click += (_, _) =>
            {
                if (MessageBox.Show("هل تريد حذف هذا التسجيل؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try { File.Delete(_videoPath); } catch { }
                    Close();
                }
            };

            var btnClose = SnapVaultTheme.CreateButton("✕  إغلاق", SnapVaultTheme.TextSecondary);
            btnClose.Width = 100;
            btnClose.Click += (_, _) => Close();

            btnPanel.Controls.AddRange(new Control[] { btnOpen, btnFolder, btnUpload, btnDelete, btnClose });
            layout.Controls.Add(btnPanel, 0, 2);

            _lblUploadStatus = new Label
            {
                Text = "", AutoSize = true, ForeColor = SnapVaultTheme.Success,
                Font = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(_lblUploadStatus, 0, 3);

            Controls.Add(layout);
        }

        private async Task UploadVideo(Button btn)
        {
            if (_uploadService == null) return;
            btn.Enabled = false;
            _lblUploadStatus!.Text = "⏳ جاري الرفع...";
            _lblUploadStatus.ForeColor = SnapVaultTheme.Accent;

            string? url = await _uploadService.UploadFileAsync(_videoPath);
            if (url != null)
            {
                Clipboard.SetText(url);
                _lblUploadStatus.Text = "✔ تم الرفع — الرابط منسوخ!";
                _lblUploadStatus.ForeColor = SnapVaultTheme.Success;
            }
            else
            {
                _lblUploadStatus.Text = "✕ فشل الرفع";
                _lblUploadStatus.ForeColor = SnapVaultTheme.Danger;
            }
            btn.Enabled = true;
        }
    }
}
