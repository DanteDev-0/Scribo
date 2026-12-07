using OpenAI;
using OpenAI.Audio;
using Scribo.Core.Interfaces;
using Scribo.Service.Utils;

namespace Scribo.Service
{
    public class WhisperTranscriptionService(OpenAIClient openAIClient) : IAudioTranscriptionService
    {
        private readonly AudioClient _audioClient = openAIClient.GetAudioClient("whisper-1");

        public async Task<string> TranscribeAudioAsync(
            string audioFilePath,
            string? prompt = null,
            CancellationToken cancellationToken = default)
        {
            var options = new AudioTranscriptionOptions
            {
                Language = "tr",
                Temperature = 0f
            };

            if (!string.IsNullOrWhiteSpace(prompt))
            {
                options.Prompt = prompt;
            }

            using var stream = File.OpenRead(audioFilePath);

            var result = await _audioClient.TranscribeAudioAsync(
                stream,
                Path.GetFileName(audioFilePath),
                options,
                cancellationToken);

            var rawText = result.Value.Text?.Trim() ?? string.Empty;
            return TranscriptCleaner.Clean(rawText);
        }
    }
}