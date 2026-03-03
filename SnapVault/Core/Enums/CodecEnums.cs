namespace SnapVault.Core.Enums
{
    public static class VideoCodecs
    {
        public static readonly string[] All = new[]
        {
            "libx264", "libx265", "libx264rgb", "libaom-av1", "libvpx-vp9", "libvpx",
            "mpeg4", "libxvid", "wmv2", "libtheora", "prores", "dnxhd",
            "nvenc_h264", "nvenc_hevc", "h264_amf", "hevc_amf",
            "h264_qsv", "hevc_qsv", "av1_qsv", "av1_nvenc",
            "libsvtav1", "librav1e", "cfhd", "rawvideo"
        };
    }

    public static class ImageFormats
    {
        public static readonly string[] All = new[]
        {
            "png", "jpeg", "webp", "bmp", "tiff", "gif", "ico",
            "avif", "heic", "psd", "svg", "raw", "tga"
        };
    }

    public static class AudioCodecs
    {
        public static readonly string[] All = new[]
        {
            "aac", "libmp3lame", "libvorbis", "libopus", "flac",
            "pcm_s16le", "ac3", "eac3", "wmav2", "alac"
        };
    }

    public static class AspectRatios
    {
        public static readonly string[] All = new[]
        {
            "Native", "16:9", "16:10", "4:3", "21:9", "1:1", "9:16"
        };
    }

    public static class QualityPresets
    {
        public static readonly string[] All = new[] { "Low", "Medium", "High", "Ultra" };

        public static int GetCrf(string quality) => quality switch
        {
            "Ultra" => 16,
            "High" => 21,
            "Medium" => 26,
            "Low" => 32,
            _ => 21
        };

        public static int GetBitrate(string quality) => quality switch
        {
            "Ultra" => 15000,
            "High" => 8000,
            "Medium" => 4000,
            "Low" => 2000,
            _ => 8000
        };
    }
}
