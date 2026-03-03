namespace SnapVault.Core.Models
{
    public class RecorderProfile
    {
        public string Name { get; set; } = "Default";
        public string VideoCodec { get; set; } = "libx264";
        public string AudioCodec { get; set; } = "aac";
        public int Fps { get; set; } = 30;
        public string Quality { get; set; } = "High";
        public int Bitrate { get; set; } = 5000;
        public bool RecordSystemAudio { get; set; } = true;
        public bool RecordMicrophone { get; set; } = false;
        public string AspectRatio { get; set; } = "Native";
        public Rectangle CaptureRegion { get; set; } = Rectangle.Empty;
    }

    public class HardwareProfile
    {
        public string CpuName { get; set; } = string.Empty;
        public string GpuName { get; set; } = string.Empty;
        public int RamMb { get; set; }
        public bool SupportsNvenc { get; set; }
        public bool SupportsAmf { get; set; }
        public bool SupportsQsv { get; set; }
        public string RecommendedVideoCodec { get; set; } = "libx264";
        public int RecommendedFps { get; set; } = 30;
        public string RecommendedQuality { get; set; } = "High";
    }
}
