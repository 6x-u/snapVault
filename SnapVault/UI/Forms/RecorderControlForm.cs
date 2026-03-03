using SnapVault.Core.Enums;
using SnapVault.Core.Models;
using SnapVault.Services;

namespace SnapVault.UI.Forms
{
    public class RecorderControlForm : Form
    {
        private readonly ScreenRecorderService _recorder;
        private readonly HardwareAnalyzerService _hwAnalyzer;
        private readonly SettingsService _settings;
        private HardwareProfile? _hwProfile;

        private Button _btnStart = null!, _btnStop = null!;
        private Label _lblStatus = null!, _lblTimer = null!, _lblHw = null!;
        private ComboBox _cboCodec = null!, _cboQuality = null!, _cboAspect = null!, _cboAudio = null!;
        private NumericUpDown _nudFps = null!, _nudBitrate = null!;
        private CheckBox _chkSysAudio = null!, _chkMic = null!;
        private System.Windows.Forms.Timer _timer = null!;
        private DateTime _startTime;

        public RecorderControlForm(ScreenRecorderService recorder, HardwareAnalyzerService hwAnalyzer, SettingsService settings)
        {
            _recorder = recorder;
            _hwAnalyzer = hwAnalyzer;
            _settings = settings;
            InitializeComponent();
            AnalyzeHardwareAsync();
            _recorder.RecordingStarted += (_, _) => UpdateUiState(true);
            _recorder.RecordingStopped += (_, path) => { UpdateUiState(false); ShowPreview(path); };
        }

        private void InitializeComponent()
        {
            Text = "SnapVault — تسجيل الشاشة";
            Size = new Size(640, 580);
            MinimumSize = new Size(600, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = SnapVaultTheme.Background;
            ForeColor = SnapVaultTheme.TextPrimary;
            ShowInTaskbar = true;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 6 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 135));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(CreateTitleRow(), 0, 0);
            layout.Controls.Add(CreateHwRow(), 0, 1);
            layout.Controls.Add(CreateCodecRow(), 0, 2);
            layout.Controls.Add(CreateParamsRow(), 0, 3);
            layout.Controls.Add(CreateAudioRow(), 0, 4);
            layout.Controls.Add(CreateControlRow(), 0, 5);

            Controls.Add(layout);

            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (_, _) =>
            {
                TimeSpan elapsed = DateTime.Now - _startTime;
                _lblTimer.Text = elapsed.ToString(@"hh\:mm\:ss");
            };
        }

        private Panel CreateTitleRow()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            var lbl = new Label
            {
                Text = "⏺  تسجيل الشاشة",
                ForeColor = Color.FromArgb(255, 255, 60, 100),
                Font = new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Left, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft
            };
            _lblTimer = new Label
            {
                Text = "00:00:00",
                ForeColor = SnapVaultTheme.Accent,
                Font = new Font("Consolas", 22, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Right, AutoSize = true, TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No
            };
            p.Controls.AddRange(new Control[] { lbl, _lblTimer });
            return p;
        }

        private Panel CreateHwRow()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(255, 15, 18, 35), Padding = new Padding(10) };
            _lblHw = new Label
            {
                Text = "⏳ جاري تحليل العتاد...",
                ForeColor = SnapVaultTheme.TextSecondary,
                Font = new Font("Segoe UI", 11, FontStyle.Regular, GraphicsUnit.Pixel),
                Dock = DockStyle.Fill, AutoSize = false,
                RightToLeft = RightToLeft.No
            };
            p.Controls.Add(_lblHw);
            return p;
        }

        private Panel CreateCodecRow()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 5, 0, 0) };
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = Color.Transparent };
            for (int i = 0; i < 4; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            grid.Controls.Add(MakeLabel("كودك الفيديو"), 0, 0);
            grid.Controls.Add(MakeLabel("كودك الصوت"), 1, 0);
            grid.Controls.Add(MakeLabel("نسبة العرض"), 2, 0);
            grid.Controls.Add(MakeLabel("الجودة"), 3, 0);

            _cboCodec = MakeCombo(VideoCodecs.All);
            _cboCodec.SelectedItem = _settings.Settings.DefaultVideoCodec;
            grid.Controls.Add(_cboCodec, 0, 1);

            _cboAudio = MakeCombo(AudioCodecs.All);
            _cboAudio.SelectedItem = _settings.Settings.DefaultAudioCodec;
            grid.Controls.Add(_cboAudio, 1, 1);

            _cboAspect = MakeCombo(AspectRatios.All);
            grid.Controls.Add(_cboAspect, 2, 1);

            _cboQuality = MakeCombo(QualityPresets.All);
            _cboQuality.SelectedItem = _settings.Settings.DefaultQuality;
            grid.Controls.Add(_cboQuality, 3, 1);

            p.Controls.Add(grid);
            return p;
        }

        private Panel CreateParamsRow()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 5, 0, 0) };
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = Color.Transparent };
            for (int i = 0; i < 4; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            grid.Controls.Add(MakeLabel("الإطارات"), 0, 0);
            grid.Controls.Add(MakeLabel("معدل البت (kbps)"), 1, 0);

            _nudFps = new NumericUpDown { Minimum = 5, Maximum = 240, Value = _settings.Settings.DefaultFps, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill };
            grid.Controls.Add(_nudFps, 0, 1);

            _nudBitrate = new NumericUpDown { Minimum = 500, Maximum = 100000, Value = 8000, Increment = 500, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill };
            grid.Controls.Add(_nudBitrate, 1, 1);

            p.Controls.Add(grid);
            return p;
        }

        private Panel CreateAudioRow()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 8, 0, 0) };
            _chkSysAudio = MakeCheckBox("🔊  صوت النظام", true);
            _chkSysAudio.Location = new Point(0, 4);
            _chkMic = MakeCheckBox("🎙  الميكروفون", false);
            _chkMic.Location = new Point(220, 4);
            p.Controls.AddRange(new Control[] { _chkSysAudio, _chkMic });
            return p;
        }

        private Panel CreateControlRow()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            _btnStart = SnapVaultTheme.CreateButton("⏺  بدء التسجيل", Color.FromArgb(255, 255, 60, 100));
            _btnStart.Width = 200; _btnStart.Height = 44; _btnStart.Location = new Point(0, 0);
            _btnStart.Click += BtnStart_Click;

            _btnStop = SnapVaultTheme.CreateButton("⏹  إيقاف", SnapVaultTheme.Danger);
            _btnStop.Width = 120; _btnStop.Height = 44; _btnStop.Location = new Point(215, 0);
            _btnStop.Enabled = false;
            _btnStop.Click += (_, _) => _recorder.Stop();

            _lblStatus = new Label
            {
                Text = "جاهز",
                ForeColor = SnapVaultTheme.TextSecondary,
                Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel),
                AutoSize = true, Location = new Point(350, 14)
            };

            p.Controls.AddRange(new Control[] { _btnStart, _btnStop, _lblStatus });
            return p;
        }

        private async void BtnStart_Click(object? sender, EventArgs e)
        {
            if (!_recorder.FFmpegAvailable)
            {
                MessageBox.Show("FFmpeg غير موجود!\n\nيرجى تحميل FFmpeg ووضعه في أحد المسارات المعروفة أو إضافته لمتغير PATH.", "SnapVault", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var profile = new RecorderProfile
            {
                VideoCodec = _cboCodec.SelectedItem?.ToString() ?? "libx264",
                AudioCodec = _cboAudio.SelectedItem?.ToString() ?? "aac",
                Quality = _cboQuality.SelectedItem?.ToString() ?? "High",
                Fps = (int)_nudFps.Value,
                Bitrate = (int)_nudBitrate.Value,
                RecordSystemAudio = _chkSysAudio.Checked,
                RecordMicrophone = _chkMic.Checked,
                AspectRatio = _cboAspect.SelectedItem?.ToString() ?? "Native"
            };

            await _recorder.StartAsync(profile);
        }

        private void UpdateUiState(bool recording)
        {
            if (InvokeRequired) { Invoke(() => UpdateUiState(recording)); return; }
            _btnStart.Enabled = !recording;
            _btnStop.Enabled = recording;
            _lblStatus.Text = recording ? "● جاري التسجيل..." : "متوقف";
            _lblStatus.ForeColor = recording ? SnapVaultTheme.Danger : SnapVaultTheme.TextSecondary;
            if (recording) { _startTime = DateTime.Now; _timer.Start(); }
            else _timer.Stop();
        }

        private void ShowPreview(string path)
        {
            if (InvokeRequired) { Invoke(() => ShowPreview(path)); return; }
            if (File.Exists(path))
            {
                var prev = new RecorderPreviewForm(path, _settings);
                prev.Show();
            }
        }

        private async void AnalyzeHardwareAsync()
        {
            _hwProfile = await Task.Run(() => _hwAnalyzer.Analyze());
            if (InvokeRequired) Invoke(() => ApplyHwProfile());
            else ApplyHwProfile();
        }

        private void ApplyHwProfile()
        {
            if (_hwProfile == null) return;
            string cpuShort = _hwProfile.CpuName.Length > 40 ? _hwProfile.CpuName[..40] + "…" : _hwProfile.CpuName;
            string gpuShort = _hwProfile.GpuName.Length > 35 ? _hwProfile.GpuName[..35] + "…" : _hwProfile.GpuName;
            _lblHw.Text = $"🖥  CPU: {cpuShort} | GPU: {gpuShort} | RAM: {_hwProfile.RamMb / 1024:F1} GB | " +
                          $"الموصى: {_hwProfile.RecommendedVideoCodec} @ {_hwProfile.RecommendedFps}fps ({_hwProfile.RecommendedQuality})";
            if (_cboCodec.Items.Contains(_hwProfile.RecommendedVideoCodec))
                _cboCodec.SelectedItem = _hwProfile.RecommendedVideoCodec;
        }

        private static Label MakeLabel(string text) =>
            new Label { Text = text, ForeColor = SnapVaultTheme.TextSecondary, Font = new Font("Segoe UI", 11, GraphicsUnit.Pixel), AutoSize = true };

        private static ComboBox MakeCombo(IEnumerable<string> items)
        {
            var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, BackColor = SnapVaultTheme.SurfaceAlt, ForeColor = SnapVaultTheme.TextPrimary, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, RightToLeft = RightToLeft.No };
            foreach (string item in items) cbo.Items.Add(item);
            if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
            return cbo;
        }

        private static CheckBox MakeCheckBox(string text, bool @checked) =>
            new CheckBox { Text = text, ForeColor = SnapVaultTheme.TextPrimary, Font = new Font("Segoe UI", 12, GraphicsUnit.Pixel), Checked = @checked, AutoSize = true, BackColor = Color.Transparent };
    }
}
