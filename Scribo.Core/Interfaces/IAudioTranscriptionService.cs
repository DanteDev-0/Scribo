using Microsoft.AspNetCore.Http;

namespace Scribo.Core.Interfaces
{
    public interface IAudioTranscriptionService
    {
        Task<string> TranscribeAudioAsync(string audioFilePath, string? prompt = null, CancellationToken cancellationToken = default);
    }
}
