using Scribo.Core.Interfaces;
using Scribo.Core.Models;
using System.Diagnostics;

namespace Scribo.Service
{
    public class AudioProcessorService : IAudioProcessorService
    {
        private const int SegmentSeconds = 900; // 15 dakikalık parçalar (~5.4 MB @ 48k)

        public void CleanupTempDirectory(string? tempDirectoryPath)
        {
            if (!string.IsNullOrWhiteSpace(tempDirectoryPath) && Directory.Exists(tempDirectoryPath))
                Directory.Delete(tempDirectoryPath, recursive: true);
        }

        public async Task<PreparedAudioResult> PrepareAudioAsync(
            string originalFilePath,
            CancellationToken cancellationToken = default)
        {
            if (!File.Exists(originalFilePath))
                throw new FileNotFoundException("Ses dosyası bulunamadı.", originalFilePath);

            var tempDir = Path.Combine(Path.GetTempPath(), $"scribo_{Guid.NewGuid()}");
            Directory.CreateDirectory(tempDir);

            try
            {
                var chunkPattern = Path.Combine(tempDir, "chunk_%03d.mp3");

                // Tek geçişte: 16kHz mono + gürültü/ses dengeleme + 15 dk segmentasyon
                await RunFfmpegAsync(
                    [
                        "-i", originalFilePath,
                        "-vn",
                        "-ac", "1",
                        "-ar", "16000",
                        "-af", "highpass=f=120,lowpass=f=6000,dynaudnorm=f=150:g=15:m=8",
                        "-c:a", "libmp3lame",
                        "-b:a", "48k",
                        "-f", "segment",
                        "-segment_time", SegmentSeconds.ToString(),
                        "-reset_timestamps", "1",
                        "-y", chunkPattern
                    ],
                    cancellationToken);

                var chunks = Directory.GetFiles(tempDir, "chunk_*.mp3")
                    .Where(f => new FileInfo(f).Length > 0)
                    .OrderBy(f => f, StringComparer.Ordinal)
                    .ToList();

                if (chunks.Count == 0)
                    throw new Exception("FFmpeg işleme sonrası çıktı dosyası üretmedi.");

                return new PreparedAudioResult(chunks, tempDir);
            }
            catch
            {
                CleanupTempDirectory(tempDir);
                throw;
            }
        }

        private static async Task RunFfmpegAsync(string[] arguments, CancellationToken cancellationToken)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                UseShellExecute = false,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            foreach (var arg in arguments)
                startInfo.ArgumentList.Add(arg);

            using var process = new Process { StartInfo = startInfo };

            if (!process.Start())
                throw new InvalidOperationException("FFmpeg süreci başlatılamadı.");

            var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

            try
            {
                await process.WaitForExitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
                throw;
            }

            var errorOutput = await errorTask;

            if (process.ExitCode != 0)
                throw new Exception($"FFmpeg hatası (ExitCode {process.ExitCode}): {errorOutput}");
        }
    }
}