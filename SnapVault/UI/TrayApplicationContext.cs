using SnapVault.Helpers;
using SnapVault.Services;
using SnapVault.UI.Forms;

namespace SnapVault.UI
{
    public class TrayApplicationContext : ApplicationContext
    {
        private NotifyIcon _trayIcon = null!;
        private readonly SettingsService _settings;
        private readonly HotkeyService _hotkeys;
        private readonly ScreenshotService _screenshots;
        private readonly ScreenRecorderService _recorder;
        private readonly HardwareAnalyzerService _hwAnalyzer;
        private readonly ImageUploadService _uploadService;
        private readonly StartupService _startup;
        private ContextMenuStrip _menu = null!;

        private int _hotkeyFull, _hotkeyArea, _hotkeyWindow;

        public TrayApplicationContext()
        {
            _settings = new SettingsService();
            _hotkeys = new HotkeyService();
            _screenshots = new ScreenshotService(_settings);
            _recorder = new ScreenRecorderService(_settings);
            _hwAnalyzer = new HardwareAnalyzerService();
            _uploadService = new ImageUploadService(_settings);
            _startup = new StartupService();

            _recorder.RecordingError += (_, msg) => MessageBox.Show(msg, "SnapVault", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            InitTray();
            RegisterHotkeys();
        }

        private void InitTray()
        {
            Icon icon = IconHelper.CreateSnapVaultIcon();
            _menu = BuildContextMenu();

            _trayIcon = new NotifyIcon
            {
                Icon = icon,
                Text = "SnapVault",
                Visible = true,
                ContextMenuStrip = _menu
            };

            _trayIcon.MouseClick += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    CaptureFullScreen();
            };

            _trayIcon.BalloonTipTitle = "SnapVault";
            _trayIcon.BalloonTipText = "يعمل في شريط النظام — كليك يمين للقائمة";
            _trayIcon.ShowBalloonTip(3000);
        }

        private ContextMenuStrip BuildContextMenu()
        {
            var menu = new ContextMenuStrip
            {
                BackColor = SnapVaultTheme.Surface,
                ForeColor = SnapVaultTheme.TextPrimary,
                Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel),
                Renderer = new DarkMenuRenderer(),
                RightToLeft = RightToLeft.Yes
            };

            var headerItem = new ToolStripLabel("  SnapVault  ")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel),
                ForeColor = SnapVaultTheme.Accent,
                IsLink = false
            };
            menu.Items.Add(headerItem);
            menu.Items.Add(new ToolStripSeparator());

            var screenshotMenu = new ToolStripMenuItem("📸  لقطة شاشة") { ForeColor = SnapVaultTheme.TextPrimary };
            screenshotMenu.DropDownItems.Add(CreateMenuItem("🖥  الشاشة كاملة", CaptureFullScreen));
            screenshotMenu.DropDownItems.Add(CreateMenuItem("✂  تحديد منطقة", CaptureArea));
            screenshotMenu.DropDownItems.Add(CreateMenuItem("🪟  النافذة النشطة", CaptureWindow));
            menu.Items.Add(screenshotMenu);

            menu.Items.Add(CreateMenuItem("⏺  تسجيل الشاشة", OpenRecorder));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(CreateMenuItem("⚙  الإعدادات", OpenSettings));
            menu.Items.Add(CreateMenuItem("🖼  المعرض", OpenGallery));
            menu.Items.Add(new ToolStripSeparator());

            var footerLabel = new ToolStripLabel("  Developer: MERO:TG@QP4RM  ")
            {
                ForeColor = SnapVaultTheme.TextSecondary,
                Font = new Font("Segoe UI", 9, GraphicsUnit.Pixel)
            };
            menu.Items.Add(footerLabel);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(CreateMenuItem("⏻  خروج", ExitApp, SnapVaultTheme.Danger));

            return menu;
        }

        private static ToolStripMenuItem CreateMenuItem(string text, Action action, Color? color = null)
        {
            var item = new ToolStripMenuItem(text) { ForeColor = color ?? SnapVaultTheme.TextPrimary };
            item.Click += (_, _) => action();
            return item;
        }

        private void RegisterHotkeys()
        {
            _hotkeyFull = _hotkeys.Register(_settings.Settings.HotkeyFullScreen, CaptureFullScreen);
            _hotkeyArea = _hotkeys.Register(_settings.Settings.HotkeyArea, CaptureArea);
            _hotkeyWindow = _hotkeys.Register(_settings.Settings.HotkeyWindow, CaptureWindow);
        }

        private void CaptureFullScreen()
        {
            var result = _screenshots.CaptureFullScreen();
            ShowCapturePreview(result.Image!);
        }

        private void CaptureArea()
        {
            using var overlay = new AreaSelectionOverlayForm();
            overlay.TopMost = true;
            if (overlay.ShowDialog() != DialogResult.OK) return;
            var result = _screenshots.CaptureArea(DpiHelper.ScaleRect(overlay.SelectedArea));
            ShowCapturePreview(result.Image!);
        }

        private void CaptureWindow()
        {
            var result = _screenshots.CaptureActiveWindow();
            ShowCapturePreview(result.Image!);
        }

        private void ShowCapturePreview(Bitmap image)
        {
            var preview = new CapturePreviewForm(image, _screenshots, _uploadService, _settings);
            preview.Show();
            if (_settings.Settings.AutoCopyToClipboard)
                Clipboard.SetImage(image);
        }

        private void OpenRecorder()
        {
            var form = new RecorderControlForm(_recorder, _hwAnalyzer, _settings);
            form.Show();
        }

        private void OpenSettings()
        {
            var form = new SettingsForm(_settings, _startup, _hotkeys);
            form.ShowDialog();
            _hotkeys.UnregisterAll();
            RegisterHotkeys();
        }

        private void OpenGallery()
        {
            var form = new GalleryForm(_settings, _screenshots, _uploadService);
            form.Show();
        }

        private void ExitApp()
        {
            _trayIcon.Visible = false;
            _hotkeys.Dispose();
            _recorder.Dispose();
            Application.Exit();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _trayIcon?.Dispose(); _hotkeys?.Dispose(); _recorder?.Dispose(); _menu?.Dispose(); }
            base.Dispose(disposing);
        }
    }

    internal class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkMenuColorTable()) { }
    }

    internal class DarkMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(255, 30, 38, 70);
        public override Color MenuItemBorder => Color.FromArgb(255, 0, 200, 255);
        public override Color MenuBorder => Color.FromArgb(255, 40, 50, 90);
        public override Color ToolStripDropDownBackground => Color.FromArgb(255, 18, 22, 38);
        public override Color ImageMarginGradientBegin => Color.FromArgb(255, 18, 22, 38);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(255, 18, 22, 38);
        public override Color ImageMarginGradientEnd => Color.FromArgb(255, 18, 22, 38);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(255, 25, 35, 65);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(255, 30, 42, 75);
        public override Color SeparatorDark => Color.FromArgb(255, 40, 50, 90);
    }
}
