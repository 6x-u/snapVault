namespace SnapVault.Core.Models
{
    public class CaptureResult
    {
        public string FilePath { get; set; } = string.Empty;
        public Bitmap? Image { get; set; }
        public DateTime CapturedAt { get; set; } = DateTime.Now;
        public CaptureType Type { get; set; }
        public bool IsTemporary { get; set; } = true;
    }

    public enum CaptureType
    {
        FullScreen,
        ActiveWindow,
        Area
    }
}
