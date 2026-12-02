using Scribo.Core.Models;

namespace Scribo.Core.Interfaces
{
    public interface IAudioProcessorService
    {
        Task<PreparedAudioResult> PrepareAudioAsync(string originalFilePath, CancellationToken cancellationToken = default);
        void CleanupTempDirectory(string? tempDirectoryPath);
    }
}
