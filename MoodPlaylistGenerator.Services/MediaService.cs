using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace MoodPlaylistGenerator.Services
{
    public class MediaService
    {
        private readonly string _uploadsPath;
        private readonly string[] _allowedAudioExtensions = { ".mp3", ".wav", ".m4a", ".aac", ".ogg", ".flac" };
        private readonly string[] _allowedVideoExtensions = { ".mp4", ".avi", ".mov", ".mkv", ".webm", ".m4v" };
        private readonly long _maxFileSizeBytes = 100 * 1024 * 1024; // 100 MB

        public MediaService(IWebHostEnvironment environment)
        {
            _uploadsPath = Path.Combine(environment.WebRootPath, "uploads", "media");
            if (!Directory.Exists(_uploadsPath))
            {
                Directory.CreateDirectory(_uploadsPath);
            }
        }

        public bool IsValidMediaFile(IFormFile file, out string mediaType, out string errorMessage)
        {
            mediaType = "";
            errorMessage = "";

            if (file == null || file.Length == 0)
            {
                errorMessage = "No file selected.";
                return false;
            }

            if (file.Length > _maxFileSizeBytes)
            {
                errorMessage = $"File size must be less than {_maxFileSizeBytes / (1024 * 1024)} MB.";
                return false;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (_allowedAudioExtensions.Contains(extension))
            {
                mediaType = "audio";
                return true;
            }
            
            if (_allowedVideoExtensions.Contains(extension))
            {
                mediaType = "video";
                return true;
            }

            errorMessage = "Invalid file format. Supported formats: " +
                          string.Join(", ", _allowedAudioExtensions.Concat(_allowedVideoExtensions));
            return false;
        }

        public async Task<(bool success, string? filePath, string? fileName, string? errorMessage)> SaveMediaFileAsync(IFormFile file, int userId, int songId)
        {
            try
            {
                var fileName = GenerateUniqueFileName(file.FileName, userId, songId);
                var filePath = Path.Combine(_uploadsPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);

                var relativePath = Path.Combine("uploads", "media", fileName).Replace("\\", "/");
                return (true, relativePath, fileName, null);
            }
            catch (Exception ex)
            {
                return (false, null, null, $"Error saving file: {ex.Message}");
            }
        }

        public bool DeleteMediaFile(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return true;

            try
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool MediaFileExists(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));
            return File.Exists(fullPath);
        }

        private string GenerateUniqueFileName(string originalFileName, int userId, int songId)
        {
            var extension = Path.GetExtension(originalFileName);
            var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            
            // Sanitize filename
            var sanitizedName = string.Join("", nameWithoutExt.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'))
                .Take(50);
            
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            return $"{userId}_{songId}_{timestamp}_{sanitizedName}{extension}";
        }

        public string GetContentType(string mediaType, string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            return mediaType switch
            {
                "audio" => extension switch
                {
                    ".mp3" => "audio/mpeg",
                    ".wav" => "audio/wav",
                    ".m4a" => "audio/mp4",
                    ".aac" => "audio/aac",
                    ".ogg" => "audio/ogg",
                    ".flac" => "audio/flac",
                    _ => "audio/mpeg"
                },
                "video" => extension switch
                {
                    ".mp4" => "video/mp4",
                    ".avi" => "video/avi",
                    ".mov" => "video/quicktime",
                    ".mkv" => "video/x-matroska",
                    ".webm" => "video/webm",
                    ".m4v" => "video/mp4",
                    _ => "video/mp4"
                },
                _ => "application/octet-stream"
            };
        }

        public List<string> GetSupportedFormats()
        {
            return new List<string>
            {
                "Audio: " + string.Join(", ", _allowedAudioExtensions),
                "Video: " + string.Join(", ", _allowedVideoExtensions)
            };
        }
    }
}