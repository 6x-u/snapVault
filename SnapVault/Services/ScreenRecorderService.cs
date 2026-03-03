using System.Diagnostics;
using SnapVault.Core.Models;
using SnapVault.Core.Enums;

namespace SnapVault.Services
{
    public class ScreenRecorderService : IDisposable
    {
        private readonly SettingsService _settings;
        private Process? _ffmpegProcess;
        private string? _outputPath;
        private bool _isRecording;
        private string? _ffmpegExePath;

        public bool IsRecording => _isRecording;
        public bool FFmpegAvailable => _ffmpegExePath != null && File.Exists(_ffmpegExePath);
        public string? FFmpegLocation => _ffmpegExePath;
        public event EventHandler? RecordingStarted;
        public event EventHandler<string>? RecordingStopped;
        public event EventHandler<string>? RecordingError;

        public ScreenRecorderService(SettingsService settings)
        {
            _settings = settings;
            InitFFmpeg();
        }

        private void InitFFmpeg()
        {
            _ffmpegExePath = FFmpegDownloaderService.GetFFmpegExePath();
        }

        public void RefreshFFmpeg()
        {
            _ffmpegExePath = FFmpegDownloaderService.GetFFmpegExePath();
        }

        public Task StartAsync(RecorderProfile profile)
        {
            if (_isRecording) return Task.CompletedTask;

            if (_ffmpegExePath == null)
                RefreshFFmpeg();

            if (!FFmpegAvailable)
            {
                RecordingError?.Invoke(this, "FFmpeg غير موجود!\n\nيرجى إعادة تشغيل التطبيق ليتم تحميله تلقائياً.");
                return Task.CompletedTask;
            }

            _isRecording = true;

            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                _outputPath = Path.Combine(_settings.Settings.VideoSavePath, $"SnapVault_{timestamp}.mp4");
                Directory.CreateDirectory(_settings.Settings.VideoSavePath);

                Rectangle region = profile.CaptureRegion.IsEmpty
                    ? Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080)
                    : profile.CaptureRegion;

                string args = BuildFFmpegArgs(profile, region, _outputPath);

                var startInfo = new ProcessStartInfo
                {
                    FileName = _ffmpegExePath!,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true
                };

                _ffmpegProcess = new Process { StartInfo = startInfo, EnableRaisingEvents = true };

                _ffmpegProcess.Exited += (_, _) =>
                {
                    _isRecording = false;
                    string? path = _outputPath;
                    if (path != null && File.Exists(path) && new FileInfo(path).Length > 0)
                        RecordingStopped?.Invoke(this, path);
                    else
                        RecordingError?.Invoke(this, "فشل التسجيل — الملف فارغ أو غير موجود");
                };

                _ffmpegProcess.Start();
                _ffmpegProcess.BeginErrorReadLine();

                RecordingStarted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _isRecording = false;
                RecordingError?.Invoke(this, $"خطأ في بدء التسجيل: {ex.Message}");
            }

            return Task.CompletedTask;
        }

        public void Stop()
        {
            if (!_isRecording || _ffmpegProcess == null) return;

            try
            {
                _ffmpegProcess.StandardInput.Write("q");
                _ffmpegProcess.StandardInput.Flush();

                if (!_ffmpegProcess.WaitForExit(8000))
                {
                    try { _ffmpegProcess.Kill(); } catch { }
                }
            }
            catch
            {
                try { _ffmpegProcess?.Kill(); } catch { }
            }
        }

        private static string BuildFFmpegArgs(RecorderProfile profile, Rectangle region, string outputPath)
        {
            int fps = Math.Max(5, Math.Min(120, profile.Fps));
            int crf = QualityPresets.GetCrf(profile.Quality);
            int bitrate = QualityPresets.GetBitrate(profile.Quality);

            string videoCodec = profile.VideoCodec;
            string codecArgs;

            if (videoCodec.Contains("nvenc"))
                codecArgs = $"-c:v h264_nvenc -preset p4 -tune hq -rc vbr -cq {crf} -b:v {bitrate}k -maxrate {bitrate * 2}k -bufsize {bitrate * 4}k";
            else if (videoCodec.Contains("amf"))
                codecArgs = $"-c:v h264_amf -quality balanced -rc cqp -qp_i {crf} -qp_p {crf + 2} -b:v {bitrate}k";
            else if (videoCodec.Contains("qsv"))
                codecArgs = $"-c:v h264_qsv -preset medium -global_quality {crf} -b:v {bitrate}k";
            else if (videoCodec == "libx265")
                codecArgs = $"-c:v libx265 -crf {crf} -preset fast -x265-params \"log-level=error\"";
            else
                codecArgs = $"-c:v libx264 -crf {crf} -preset fast -tune zerolatency -profile:v high -level 4.1";

            string audioArgs = (profile.RecordSystemAudio || profile.RecordMicrophone)
                ? "-c:a aac -b:a 192k -ar 44100" : "-an";

            int w = region.Width % 2 == 0 ? region.Width : region.Width - 1;
            int h = region.Height % 2 == 0 ? region.Height : region.Height - 1;

            return $"-f gdigrab -framerate {fps} -offset_x {region.X} -offset_y {region.Y} " +
                   $"-video_size {w}x{h} -draw_mouse 1 -i desktop " +
                   $"{codecArgs} -pix_fmt yuv420p {audioArgs} -movflags +faststart -y \"{outputPath}\"";
        }

        public void Dispose()
        {
            if (_ffmpegProcess != null)
            {
                try
                {
                    if (!_ffmpegProcess.HasExited)
                    {
                        _ffmpegProcess.StandardInput.Write("q");
                        _ffmpegProcess.StandardInput.Flush();
                        _ffmpegProcess.WaitForExit(3000);
                        if (!_ffmpegProcess.HasExited) _ffmpegProcess.Kill();
                    }
                }
                catch { }
                _ffmpegProcess.Dispose();
            }
        }
    }
}
