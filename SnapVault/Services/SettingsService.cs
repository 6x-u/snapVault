using Newtonsoft.Json;
using SnapVault.Core.Models;

namespace SnapVault.Services
{
    public class SettingsService
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SnapVault", "settings.json");

        private AppSettings _settings;

        public AppSettings Settings => _settings;

        public SettingsService()
        {
            _settings = Load();
            EnsureDirectoriesExist();
        }

        private AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
                    return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
                File.WriteAllText(SettingsPath, JsonConvert.SerializeObject(_settings, Formatting.Indented));
            }
            catch { }
        }

        private void EnsureDirectoriesExist()
        {
            Directory.CreateDirectory(_settings.SavePath);
            Directory.CreateDirectory(_settings.VideoSavePath);
        }

        public void Update(Action<AppSettings> modifier)
        {
            modifier(_settings);
            Save();
            EnsureDirectoriesExist();
        }
    }
}
