using System.Reflection;
using SnapVault.Helpers;
using SnapVault.Services;
using SnapVault.UI;

[assembly: AssemblyTitle("SnapVault")]
[assembly: AssemblyDescription("Professional Screenshot & Screen Recorder")]
[assembly: AssemblyCompany("MERO:TG@QP4RM")]
[assembly: AssemblyProduct("SnapVault")]
[assembly: AssemblyCopyright("© 2024-2026 MERO:TG@QP4RM — All Rights Reserved")]
[assembly: AssemblyTrademark("SnapVault™ by MERO")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace SnapVault
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
#if !DEBUG
            AntiReverseEngineering.Initialize();
#endif

            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (_, e) =>
                MessageBox.Show($"خطأ غير متوقع:\n{e.Exception.Message}", "SnapVault", MessageBoxButtons.OK, MessageBoxIcon.Error);

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                MessageBox.Show($"خطأ حرج:\n{e.ExceptionObject}", "SnapVault", MessageBoxButtons.OK, MessageBoxIcon.Error);

            EnsureFFmpeg();

            Application.Run(new TrayApplicationContext());
        }

        private static void EnsureFFmpeg()
        {
            string? exePath = FFmpegDownloaderService.GetFFmpegExePath();
            if (exePath != null && File.Exists(exePath))
                return;

            var splashForm = new Form
            {
                Text = "SnapVault — تثبيت FFmpeg",
                Size = new Size(520, 280),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(255, 12, 14, 28),
                ForeColor = Color.FromArgb(255, 220, 225, 240),
                ShowInTaskbar = true,
                TopMost = true
            };

            var lblTitle = new Label
            {
                Text = "⚙ SnapVault — تثبيت تلقائي لـ FFmpeg",
                Font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel),
                ForeColor = Color.FromArgb(255, 0, 200, 255),
                Location = new Point(20, 16),
                AutoSize = true
            };

            var lblStatus = new Label
            {
                Text = "FFmpeg غير موجود — جاري التحميل التلقائي...",
                Font = new Font("Segoe UI", 12, GraphicsUnit.Pixel),
                ForeColor = Color.FromArgb(255, 180, 190, 210),
                Location = new Point(20, 52),
                Size = new Size(460, 36)
            };

            var progressBar = new ProgressBar
            {
                Location = new Point(20, 96),
                Size = new Size(460, 26),
                Style = ProgressBarStyle.Continuous,
                Minimum = 0,
                Maximum = 100
            };

            var lblPercent = new Label
            {
                Text = "0%",
                Font = new Font("Consolas", 14, FontStyle.Bold, GraphicsUnit.Pixel),
                ForeColor = Color.FromArgb(255, 0, 255, 200),
                Location = new Point(20, 130),
                AutoSize = true
            };

            var lblPath = new Label
            {
                Text = $"المسار: {FFmpegDownloaderService.FFmpegDirectory}",
                Font = new Font("Segoe UI", 9, GraphicsUnit.Pixel),
                ForeColor = Color.FromArgb(255, 100, 110, 140),
                Location = new Point(20, 160),
                AutoSize = true
            };

            var lblDev = new Label
            {
                Text = "Developer: MERO:TG@QP4RM",
                Font = new Font("Segoe UI", 9, GraphicsUnit.Pixel),
                ForeColor = Color.FromArgb(255, 80, 90, 120),
                Location = new Point(20, 210),
                AutoSize = true
            };

            splashForm.Controls.AddRange(new Control[] { lblTitle, lblStatus, progressBar, lblPercent, lblPath, lblDev });

            splashForm.Shown += async (_, _) =>
            {
                var progress = new Progress<(string status, int percent)>(p =>
                {
                    try
                    {
                        if (!splashForm.IsDisposed)
                        {
                            lblStatus.Text = p.status;
                            progressBar.Value = Math.Min(100, Math.Max(0, p.percent));
                            lblPercent.Text = $"{p.percent}%";
                        }
                    }
                    catch { }
                });

                try
                {
                    await FFmpegDownloaderService.DownloadAsync(progress);

                    if (File.Exists(FFmpegDownloaderService.FFmpegExePath))
                    {
                        lblStatus.Text = "✔ تم تثبيت FFmpeg بنجاح!";
                        lblStatus.ForeColor = Color.FromArgb(255, 0, 255, 120);
                        progressBar.Value = 100;
                        lblPercent.Text = "100%";
                        await Task.Delay(2000);
                    }
                    else
                    {
                        lblStatus.Text = "⚠ تم التحميل لكن الملف غير موجود في المسار";
                        lblStatus.ForeColor = Color.FromArgb(255, 255, 200, 0);
                        await Task.Delay(3000);
                    }
                    splashForm.Close();
                }
                catch (Exception ex)
                {
                    lblStatus.Text = $"⚠ فشل التحميل: {ex.Message}";
                    lblStatus.ForeColor = Color.FromArgb(255, 255, 80, 80);
                    lblPercent.Text = "!";

                    var btnRetry = new Button
                    {
                        Text = "إعادة المحاولة",
                        Location = new Point(20, 185),
                        Size = new Size(140, 32),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(255, 0, 120, 180),
                        ForeColor = Color.White
                    };
                    btnRetry.Click += async (_, _) =>
                    {
                        btnRetry.Enabled = false;
                        try
                        {
                            await FFmpegDownloaderService.DownloadAsync(progress);
                            splashForm.Close();
                        }
                        catch (Exception ex2)
                        {
                            lblStatus.Text = $"⚠ فشل مرة أخرى: {ex2.Message}";
                            btnRetry.Enabled = true;
                        }
                    };

                    var btnSkip = new Button
                    {
                        Text = "تخطي",
                        Location = new Point(170, 185),
                        Size = new Size(100, 32),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(255, 50, 55, 80),
                        ForeColor = Color.FromArgb(255, 200, 210, 230)
                    };
                    btnSkip.Click += (_, _) => splashForm.Close();

                    splashForm.Controls.AddRange(new Control[] { btnRetry, btnSkip });
                }
            };

            splashForm.ShowDialog();
        }
    }
}