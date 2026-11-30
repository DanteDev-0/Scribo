
using Microsoft.AspNetCore.Http;

namespace Scribo.Core.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile formFile, CancellationToken cancellationToken = default);
        Task RemoveFileAsync(string filePath);
    }
}
