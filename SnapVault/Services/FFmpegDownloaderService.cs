using System.IO.Compression;

namespace SnapVault.Services
{
    public static class FFmpegDownloaderService
    {
        private static readonly string FFmpegDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SnapVault", "ffmpeg");

        private const string DownloadUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip";

        public static string FFmpegExePath => Path.Combine(FFmpegDir, "ffmpeg.exe");
        public static string FFmpegDirectory => FFmpegDir;

        public static bool IsReady()
        {
            return File.Exists(FFmpegExePath);
        }

        public static string? GetFFmpegExePath()
        {
            if (File.Exists(FFmpegExePath))
                return FFmpegExePath;

            string? systemPath = SearchEverywhere();
            return systemPath;
        }

        private static string? SearchEverywhere()
        {
            string? pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                foreach (string dir in pathEnv.Split(Path.PathSeparator))
                {
                    string trimmed = dir.Trim().Trim('"');
                    string candidate = Path.Combine(trimmed, "ffmpeg.exe");
                    try { if (File.Exists(candidate)) return candidate; } catch { }
                }
            }

            string appBase = AppDomain.CurrentDomain.BaseDirectory;
            string[] searchDirs = new[]
            {
                Path.Combine(appBase, "ffmpeg"),
                Path.Combine(appBase, "ffmpeg", "bin"),
                @"C:\ffmpeg\bin",
                @"C:\ffmpeg",
                @"C:\Program Files\ffmpeg\bin",
                @"C:\ProgramData\chocolatey\bin",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "scoop", "shims"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "scoop", "apps", "ffmpeg", "current", "bin"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "ffmpeg", "bin"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "ffmpeg"),
            };

            foreach (string dir in searchDirs)
            {
                string candidate = Path.Combine(dir, "ffmpeg.exe");
                try { if (File.Exists(candidate)) return candidate; } catch { }
            }

            try
            {
                string[] roots = { appBase, @"C:\ffmpeg", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "ffmpeg") };
                foreach (string root in roots)
                {
                    if (!Directory.Exists(root)) continue;
                    foreach (string file in Directory.GetFiles(root, "ffmpeg.exe", SearchOption.AllDirectories))
                        return file;
                }
            }
            catch { }

            return null;
        }

        public static async Task DownloadAsync(IProgress<(string status, int percent)>? progress = null)
        {
            Directory.CreateDirectory(FFmpegDir);
            string zipPath = Path.Combine(Path.GetTempPath(), $"ffmpeg_{Guid.NewGuid()}.zip");

            try
            {
                progress?.Report(("جاري تحميل FFmpeg...", 2));

                using HttpClient http = new HttpClient { Timeout = TimeSpan.FromMinutes(15) };
                http.DefaultRequestHeaders.UserAgent.ParseAdd("SnapVault/1.0");

                using var response = await http.GetAsync(DownloadUrl, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                long? totalBytes = response.Content.Headers.ContentLength;

                using (var contentStream = await response.Content.ReadAsStreamAsync())
                using (var fileStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None, 131072, true))
                {
                    byte[] buffer = new byte[131072];
                    long totalRead = 0;
                    int bytesRead;
                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await fileStream.WriteAsync(buffer, 0, bytesRead);
                        totalRead += bytesRead;
                        if (totalBytes > 0)
                        {
                            int pct = (int)(totalRead * 70 / totalBytes.Value);
                            double mb = totalRead / 1048576.0;
                            double totalMb = totalBytes.Value / 1048576.0;
                            progress?.Report(($"جاري التحميل... {mb:F1} / {totalMb:F1} MB", Math.Min(70, pct)));
                        }
                    }
                }

                progress?.Report(("جاري الاستخراج...", 75));

                using (var zip = ZipFile.OpenRead(zipPath))
                {
                    foreach (var entry in zip.Entries)
                    {
                        string fileName = Path.GetFileName(entry.FullName).ToLower();
                        if (fileName == "ffmpeg.exe" || fileName == "ffprobe.exe" || fileName == "ffplay.exe")
                        {
                            string destPath = Path.Combine(FFmpegDir, fileName);
                            entry.ExtractToFile(destPath, true);
                            progress?.Report(($"تم استخراج {fileName}", 80));
                        }
                    }
                }

                progress?.Report(("جاري إضافة FFmpeg لمتغير PATH...", 90));
                AddToUserPath(FFmpegDir);

                if (File.Exists(FFmpegExePath))
                    progress?.Report(("✔ تم تثبيت FFmpeg بنجاح!", 100));
                else
                    throw new Exception("فشل استخراج ffmpeg.exe من الملف المضغوط");
            }
            finally
            {
                try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { }
            }
        }

        private static void AddToUserPath(string directory)
        {
            try
            {
                string? currentPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User);
                if (string.IsNullOrEmpty(currentPath))
                {
                    Environment.SetEnvironmentVariable("PATH", directory, EnvironmentVariableTarget.User);
                }
                else
                {
                    bool alreadyExists = currentPath.Split(Path.PathSeparator)
                        .Any(p => p.Trim().Equals(directory, StringComparison.OrdinalIgnoreCase));
                    if (!alreadyExists)
                    {
                        string newPath = currentPath.TrimEnd(Path.PathSeparator) + Path.PathSeparator + directory;
                        Environment.SetEnvironmentVariable("PATH", newPath, EnvironmentVariableTarget.User);
                    }
                }

                string? processPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Process) ?? "";
                if (!processPath.Contains(directory, StringComparison.OrdinalIgnoreCase))
                    Environment.SetEnvironmentVariable("PATH", processPath + Path.PathSeparator + directory, EnvironmentVariableTarget.Process);
            }
            catch { }
        }
    }
}
