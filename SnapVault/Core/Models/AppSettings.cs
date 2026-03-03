using Newtonsoft.Json;

namespace SnapVault.Core.Models
{
    public class AppSettings
    {
        public string SavePath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "SnapVault");
        public string VideoSavePath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "SnapVault");

        public HotkeyBinding HotkeyFullScreen { get; set; } = new HotkeyBinding { Key = Keys.F2, Modifiers = 2 };
        public HotkeyBinding HotkeyArea { get; set; } = new HotkeyBinding { Key = Keys.F3, Modifiers = 2 };
        public HotkeyBinding HotkeyWindow { get; set; } = new HotkeyBinding { Key = Keys.F4, Modifiers = 2 };

        public bool PlaySoundOnCapture { get; set; } = true;
        public bool RunAtStartup { get; set; } = false;
        public bool DarkMode { get; set; } = true;
        public bool AutoCopyToClipboard { get; set; } = false;

        public string DefaultImageFormat { get; set; } = "png";
        public string DefaultVideoCodec { get; set; } = "libx264";
        public string DefaultAudioCodec { get; set; } = "aac";
        public int DefaultFps { get; set; } = 30;
        public string DefaultQuality { get; set; } = "High";

        public string ImgBBApiKey { get; set; } = "b97e74c9dea09c31e93cdff5e26c84fb";
    }

    public class HotkeyBinding
    {
        public Keys Key { get; set; }
        public int Modifiers { get; set; }
    }
}
