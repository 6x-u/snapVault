using Microsoft.Win32;

namespace SnapVault.Services
{
    public class StartupService
    {
        private const string RegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "SnapVault";

        public void Enable()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
                key?.SetValue(AppName, $"\"{Environment.ProcessPath}\"");
            }
            catch { }
        }

        public void Disable()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
                key?.DeleteValue(AppName, false);
            }
            catch { }
        }

        public bool IsEnabled()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryKey);
                return key?.GetValue(AppName) != null;
            }
            catch { return false; }
        }
    }
}
