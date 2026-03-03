using SnapVault.Core.Models;
using SnapVault.Services;

namespace SnapVault.UI.Forms
{
    public class SettingsForm : Form
    {
        private readonly SettingsService _settings;
        private readonly StartupService _startup;
        private readonly HotkeyService _hotkeyService;

        private TextBox _tbSavePath = null!, _tbVideoPath = null!;
        private CheckBox _chkStartup = null!, _chkSound = null!, _chkAutoCopy = null!, _chkDarkMode = null!;
        private TrackBar _tbFps = null!;
        private Label _lblFpsValue = null!;

        private TextBox _tbHkFull = null!, _tbHkArea = null!, _tbHkWindow = null!;
        private HotkeyBinding _bindFull, _bindArea, _bindWindow;

        public SettingsForm(SettingsService settings, StartupService startup, HotkeyService hotkeyService)
        {
            _settings = settings;
            _startup = startup;
            _hotkeyService = hotkeyService;
            _bindFull = Clone(_settings.Settings.HotkeyFullScreen);
            _bindArea = Clone(_settings.Settings.HotkeyArea);
            _bindWindow = Clone(_settings.Settings.HotkeyWindow);
            InitializeComponent();
        }

        private static HotkeyBinding Clone(HotkeyBinding b) => new HotkeyBinding { Key = b.Key, Modifiers = b.Modifiers };

        private void InitializeComponent()
        {
            Text = "SnapVault — الإعدادات";
            Size = new Size(620, 780);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = SnapVaultTheme.Background;
            ForeColor = SnapVaultTheme.TextPrimary;
            ShowInTaskbar = true;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24) };
            var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Width = 560 };

            AddSection(flow, "المسارات");
            flow.Controls.Add(MakeLabel("مسار حفظ الصور"));
            _tbSavePath = MakeTextBox(_settings.Settings.SavePath);
            flow.Controls.Add(WithBrowse(_tbSavePath));
            flow.Controls.Add(MakeLabel("مسار حفظ الفيديو"));
            _tbVideoPath = MakeTextBox(_settings.Settings.VideoSavePath);
            flow.Controls.Add(WithBrowse(_tbVideoPath));

            AddSection(flow, "اختصارات لوحة المفاتيح");
            flow.Controls.Add(MakeLabel("اضغط على الحقل ثم اضغط الاختصار الجديد"));
            _tbHkFull = MakeHotkeyBox("الشاشة كاملة", _bindFull);
            flow.Controls.Add(BuildHotkeyRow("الشاشة كاملة", _tbHkFull));
            _tbHkArea = MakeHotkeyBox("تحديد منطقة", _bindArea);
            flow.Controls.Add(BuildHotkeyRow("تحديد منطقة", _tbHkArea));
            _tbHkWindow = MakeHotkeyBox("النافذة النشطة", _bindWindow);
            flow.Controls.Add(BuildHotkeyRow("النافذة النشطة", _tbHkWindow));

            AddSection(flow, "السلوك");
            _chkStartup = MakeCheck("تشغيل مع بدء النظام", _startup.IsEnabled());
            _chkSound = MakeCheck("صوت عند الالتقاط", _settings.Settings.PlaySoundOnCapture);
            _chkAutoCopy = MakeCheck("نسخ تلقائي للحافظة بعد الالتقاط", _settings.Settings.AutoCopyToClipboard);
            flow.Controls.AddRange(new Control[] { _chkStartup, _chkSound, _chkAutoCopy });

            AddSection(flow, "إعدادات التسجيل");
            _tbFps = new TrackBar { Minimum = 15, Maximum = 120, Value = _settings.Settings.DefaultFps, TickFrequency = 15, Width = 360, BackColor = SnapVaultTheme.Surface };
            _lblFpsValue = new Label { Text = $"{_settings.Settings.DefaultFps} إطار/ثانية", ForeColor = SnapVaultTheme.Accent, AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold, GraphicsUnit.Pixel) };
            _tbFps.Scroll += (_, _) => _lblFpsValue.Text = $"{_tbFps.Value} إطار/ثانية";
            flow.Controls.AddRange(new Control[] { _tbFps, _lblFpsValue });

            AddSection(flow, "المظهر");
            _chkDarkMode = MakeCheck("الوضع الداكن (يتطلب إعادة تشغيل)", _settings.Settings.DarkMode);
            flow.Controls.Add(_chkDarkMode);

            AddSection(flow, "مفتاح رفع الصور");
            flow.Controls.Add(MakeLabel("مفتاح ImgBB API (مجاني من imgbb.com)"));
            var tbApiKey = MakeTextBox(_settings.Settings.ImgBBApiKey);
            flow.Controls.Add(tbApiKey);

            flow.Controls.Add(new Panel { Height = 16, Width = 560, BackColor = Color.Transparent });
            var btnSave = SnapVaultTheme.CreateButton("💾  حفظ الإعدادات", SnapVaultTheme.Success);
            btnSave.Width = 200;
            btnSave.Click += (_, _) => SaveSettings(tbApiKey.Text);
            var btnCancel = SnapVaultTheme.CreateButton("✕  إلغاء", SnapVaultTheme.Danger);
            btnCancel.Width = 110;
            btnCancel.Click += (_, _) => Close();
            var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, BackColor = Color.Transparent };
            btnPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            flow.Controls.Add(btnPanel);

            scroll.Controls.Add(flow);
            Controls.Add(scroll);
        }

        private void SaveSettings(string apiKey)
        {
            _settings.Update(s =>
            {
                s.SavePath = _tbSavePath.Text;
                s.VideoSavePath = _tbVideoPath.Text;
                s.PlaySoundOnCapture = _chkSound.Checked;
                s.AutoCopyToClipboard = _chkAutoCopy.Checked;
                s.DarkMode = _chkDarkMode.Checked;
                s.DefaultFps = _tbFps.Value;
                s.ImgBBApiKey = apiKey;
                s.HotkeyFullScreen = _bindFull;
                s.HotkeyArea = _bindArea;
                s.HotkeyWindow = _bindWindow;
            });

            if (_chkStartup.Checked) _startup.Enable();
            else _startup.Disable();

            MessageBox.Show("تم حفظ الإعدادات!", "SnapVault", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private TextBox MakeHotkeyBox(string name, HotkeyBinding binding)
        {
            var tb = new TextBox
            {
                Text = FormatHotkey(binding),
                ReadOnly = true,
                BackColor = SnapVaultTheme.SurfaceAlt,
                ForeColor = SnapVaultTheme.Accent,
                Font = new Font("Consolas", 12, GraphicsUnit.Pixel),
                BorderStyle = BorderStyle.FixedSingle,
                Width = 200,
                TextAlign = HorizontalAlignment.Center,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };
            tb.KeyDown += (_, e) =>
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu) return;
                int mods = 0;
                if (e.Control) mods |= 2;
                if (e.Alt) mods |= 1;
                if (e.Shift) mods |= 4;
                binding.Modifiers = mods;
                binding.Key = e.KeyCode;
                tb.Text = FormatHotkey(binding);
            };
            tb.GotFocus += (_, _) => tb.BackColor = Color.FromArgb(255, 30, 40, 80);
            tb.LostFocus += (_, _) => tb.BackColor = SnapVaultTheme.SurfaceAlt;
            return tb;
        }

        private static string FormatHotkey(HotkeyBinding b)
        {
            string mods = "";
            if ((b.Modifiers & 2) != 0) mods += "Ctrl+";
            if ((b.Modifiers & 1) != 0) mods += "Alt+";
            if ((b.Modifiers & 4) != 0) mods += "Shift+";
            return mods + b.Key.ToString();
        }

        private Panel BuildHotkeyRow(string label, TextBox hotkeyBox)
        {
            Panel p = new Panel { Width = 560, Height = 38, BackColor = Color.Transparent };
            var lbl = new Label { Text = label, ForeColor = SnapVaultTheme.TextSecondary, Font = new Font("Segoe UI", 12, GraphicsUnit.Pixel), Width = 160, Location = new Point(0, 8) };
            hotkeyBox.Location = new Point(175, 4);
            p.Controls.AddRange(new Control[] { lbl, hotkeyBox });
            return p;
        }

        private static void AddSection(FlowLayoutPanel flow, string title)
        {
            flow.Controls.Add(new Panel { Height = 8, Width = 560, BackColor = Color.Transparent });
            flow.Controls.Add(new Label { Text = title, ForeColor = SnapVaultTheme.Accent, Font = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Pixel), AutoSize = true });
            flow.Controls.Add(new Panel { Height = 1, Width = 560, BackColor = SnapVaultTheme.Border });
            flow.Controls.Add(new Panel { Height = 4, Width = 560, BackColor = Color.Transparent });
        }

        private static Panel WithBrowse(TextBox tb)
        {
            Panel p = new Panel { Width = 560, Height = 34, BackColor = Color.Transparent };
            tb.Width = 440; tb.Location = new Point(0, 2);
            var btn = new Button { Text = "استعراض", Location = new Point(450, 2), Width = 100, Height = 30, FlatStyle = FlatStyle.Flat, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary };
            btn.FlatAppearance.BorderColor = SnapVaultTheme.Border;
            btn.Click += (_, _) =>
            {
                using FolderBrowserDialog fbd = new FolderBrowserDialog { SelectedPath = tb.Text };
                if (fbd.ShowDialog() == DialogResult.OK) tb.Text = fbd.SelectedPath;
            };
            p.Controls.AddRange(new Control[] { tb, btn });
            return p;
        }

        private static Label MakeLabel(string text) =>
            new Label { Text = text, ForeColor = SnapVaultTheme.TextSecondary, Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel), AutoSize = true, Padding = new Padding(0, 4, 0, 2) };

        private static TextBox MakeTextBox(string value) =>
            new TextBox { Text = value, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel), Height = 28 };

        private static CheckBox MakeCheck(string text, bool value) =>
            new CheckBox { Text = text, Checked = value, ForeColor = SnapVaultTheme.TextPrimary, Font = new Font("Segoe UI", 12, GraphicsUnit.Pixel), AutoSize = true, BackColor = Color.Transparent };
    }
}
