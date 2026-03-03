using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace SnapVault.Services
{
    public class ImageUploadService
    {
        private readonly SettingsService _settings;
        private readonly HttpClient _http;

        public ImageUploadService(SettingsService settings)
        {
            _settings = settings;
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(300) };
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("SnapVault/1.0");
        }

        public async Task<string?> UploadBitmapAsync(Bitmap image)
        {
            string temp = Path.Combine(Path.GetTempPath(), $"sv_{Guid.NewGuid()}.png");
            try
            {
                image.Save(temp, System.Drawing.Imaging.ImageFormat.Png);
                return await UploadFileAsync(temp);
            }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            }
        }

        public async Task<string?> UploadFileAsync(string filePath)
        {
            string? url = await UploadToCatbox(filePath);
            if (!string.IsNullOrEmpty(url)) return url;

            url = await UploadToLitterbox(filePath);
            if (!string.IsNullOrEmpty(url)) return url;

            url = await UploadToImgBB(filePath);
            if (!string.IsNullOrEmpty(url)) return url;

            return null;
        }

        private async Task<string?> UploadToCatbox(string filePath)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent("fileupload"), "reqtype");
                var fileBytes = await File.ReadAllBytesAsync(filePath);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(filePath));
                content.Add(fileContent, "fileToUpload", Path.GetFileName(filePath));

                var response = await _http.PostAsync("https://catbox.moe/user/api.php", content);
                if (!response.IsSuccessStatusCode) return null;

                string result = (await response.Content.ReadAsStringAsync()).Trim();
                if (result.StartsWith("https://")) return result;
                return null;
            }
            catch { return null; }
        }

        private async Task<string?> UploadToLitterbox(string filePath)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent("fileupload"), "reqtype");
                content.Add(new StringContent("72h"), "time");
                var fileBytes = await File.ReadAllBytesAsync(filePath);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(filePath));
                content.Add(fileContent, "fileToUpload", Path.GetFileName(filePath));

                var response = await _http.PostAsync("https://litterbox.catbox.moe/resources/internals/api.php", content);
                if (!response.IsSuccessStatusCode) return null;

                string result = (await response.Content.ReadAsStringAsync()).Trim();
                if (result.StartsWith("https://")) return result;
                return null;
            }
            catch { return null; }
        }

        private async Task<string?> UploadToImgBB(string filePath)
        {
            try
            {
                string apiKey = _settings.Settings.ImgBBApiKey;
                if (string.IsNullOrWhiteSpace(apiKey)) return null;
                string ext = Path.GetExtension(filePath).ToLower();
                if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".gif" && ext != ".bmp") return null;

                byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
                string base64 = Convert.ToBase64String(fileBytes);

                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(apiKey), "key");
                content.Add(new StringContent(base64), "image");

                var response = await _http.PostAsync("https://api.imgbb.com/1/upload", content);
                if (!response.IsSuccessStatusCode) return null;

                string json = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(json);
                return obj["data"]?["url"]?.ToString();
            }
            catch { return null; }
        }

        private static string GetMimeType(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            return ext switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".mp4" => "video/mp4",
                ".mkv" => "video/x-matroska",
                ".avi" => "video/x-msvideo",
                ".webm" => "video/webm",
                _ => "application/octet-stream"
            };
        }
    }
}
