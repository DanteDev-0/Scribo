using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Scribo.Core.Interfaces;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.IO.Compression;

namespace Scribo.Service
{
    public class LocalFileStorageService(IConfiguration configuration) : IFileStorageService
    {
        private readonly IConfiguration _configuration = configuration;
        private static readonly FrozenSet<string> _allowedExtensions = new[] 
            { ".m4a", ".mp3", ".wav", ".aac", ".ogg", ".webm" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

        public Task RemoveFileAsync(string filePath)
        {
            if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }

        public async Task<string> SaveFileAsync(IFormFile formFile, CancellationToken cancellationToken = default)
        {
            var newFileName = Guid.NewGuid().ToString();

            if (formFile is null || formFile.Length == 0)
                throw new Exception("gecerli bir ses dosyasi girin");
            
            var fileExtension = Path.GetExtension(formFile.FileName).ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(fileExtension) || !_allowedExtensions.Contains(fileExtension))
                throw new ArgumentException($"Desteklenmeyen dosya uzantısı: {fileExtension}");

            string uploadPath = _configuration["FileSettings:UploadPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Audio");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, $"{newFileName}{fileExtension}");
            try
            {
                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await formFile.CopyToAsync(stream, cancellationToken);
                }
            }
            catch
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }


            return filePath;
        }
    }
}
