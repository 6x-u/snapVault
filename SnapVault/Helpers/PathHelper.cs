namespace SnapVault.Helpers
{
    public static class PathHelper
    {
        public static string EnsureDirectory(string path)
        {
            Directory.CreateDirectory(path);
            return path;
        }

        public static string GetUniqueFilePath(string directory, string prefix, string extension)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string path = Path.Combine(directory, $"{prefix}_{timestamp}.{extension}");
            int counter = 1;
            while (File.Exists(path))
            {
                path = Path.Combine(directory, $"{prefix}_{timestamp}_{counter}.{extension}");
                counter++;
            }
            return path;
        }

        public static string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / 1024.0 / 1024.0:F1} MB";
            return $"{bytes / 1024.0 / 1024.0 / 1024.0:F2} GB";
        }

        public static string AppDataPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SnapVault");
    }
}
