using System.Drawing;
using MVC02.Services.Interfaces;

namespace MVC02.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<IAttachmentService> _logger;

        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtenstions = [".png", ".jpg", ".jpeg"];


        public AttachmentService(IWebHostEnvironment env, ILogger<AttachmentService> logger)
        {
            _env = env;
         _logger = logger;

        }

        public async Task<string?> UploadAsync(Stream fileStream, string folderName, string fileName, CancellationToken ct = default)
        {
            //stream validation
            if (fileStream is null || !fileStream.CanRead) return null!;

            if (fileStream.Length == 0) return null!;

            if(fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"Reject File Uploud => File Size Exceeding Max Capacity {fileStream.Length} bytes");
                return null!;
            }

            //extension validation

            if (string.IsNullOrEmpty(fileName)) return null;

            var extension = Path.GetExtension(Path.GetFileName(fileName)).ToLowerInvariant();

            if(string.IsNullOrEmpty(extension) || !AllowedExtenstions.Contains(extension))
            {
                _logger.LogWarning($"Reject Uplouding => File Extension is Not Allowed {extension}");
                return null!;
            }

            // prepara Uplouded folder 

            var uploudFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(folderName);

            //filename be unique

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            //generate fullpath
            var fullPath = Path.Combine(uploudFolder, uniqueFileName);


            //uploud file on server

            try {
                await using var serverStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

                await fileStream.CopyToAsync(serverStream);

                return uniqueFileName;
            }
            catch (Exception)
            {
                _logger.LogError($"Failed Uploud File => {fileName}");
                return null;

            }





        }

        public bool Delete(string folderName, string fileName)
        {
            if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(fileName)) return false;

           

            try
            {
                var folderPath = Path.Combine(_env.ContentRootPath, folderName);
                var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex){
                _logger.LogError(ex, $"Failed to delete file => {fileName}");
                return false;
            
            }
        }

        public (Stream FileStream, string ContentType)? GetFile(string folderName, string fileName)
        {
            if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(fileName)) return null;

                var folderPath = Path.Combine(_env.ContentRootPath, folderName);
                var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return null;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                "png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read,FileShare.Read);

            return (stream, contentType);


            }
    }
}
