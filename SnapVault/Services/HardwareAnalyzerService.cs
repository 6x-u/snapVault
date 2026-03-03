using System.Management;
using SnapVault.Core.Models;

namespace SnapVault.Services
{
    public class HardwareAnalyzerService
    {
        public HardwareProfile Analyze()
        {
            var profile = new HardwareProfile();
            try
            {
                profile.CpuName = GetWmiValue("Win32_Processor", "Name");
                profile.GpuName = GetWmiValue("Win32_VideoController", "Name");
                string ramStr = GetWmiValue("Win32_ComputerSystem", "TotalPhysicalMemory");
                if (long.TryParse(ramStr, out long ramBytes))
                    profile.RamMb = (int)(ramBytes / 1024 / 1024);

                string gpuUpper = profile.GpuName.ToUpperInvariant();
                profile.SupportsNvenc = gpuUpper.Contains("NVIDIA") || gpuUpper.Contains("GEFORCE") || gpuUpper.Contains("RTX") || gpuUpper.Contains("GTX");
                profile.SupportsAmf = gpuUpper.Contains("AMD") || gpuUpper.Contains("RADEON") || gpuUpper.Contains("RX ");
                profile.SupportsQsv = profile.CpuName.ToUpperInvariant().Contains("INTEL");

                profile.RecommendedVideoCodec = profile.SupportsNvenc ? "h264_nvenc"
                    : profile.SupportsAmf ? "h264_amf"
                    : profile.SupportsQsv ? "h264_qsv"
                    : "libx264";

                profile.RecommendedFps = profile.RamMb >= 16384 ? 60 : 30;
                profile.RecommendedQuality = profile.RamMb >= 32768 ? "Ultra"
                    : profile.RamMb >= 16384 ? "High"
                    : profile.RamMb >= 8192 ? "Medium"
                    : "Low";
            }
            catch { }
            return profile;
        }

        private static string GetWmiValue(string className, string property)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher($"SELECT {property} FROM {className}");
                foreach (ManagementObject obj in searcher.Get())
                    return obj[property]?.ToString() ?? string.Empty;
            }
            catch { }
            return string.Empty;
        }
    }
}
