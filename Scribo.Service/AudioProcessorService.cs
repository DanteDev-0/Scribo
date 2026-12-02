using Scribo.Core.Interfaces;
using Scribo.Core.Models;
using System.Diagnostics;

namespace Scribo.Service
{
    public class AudioProcessorService : IAudioProcessorService
    {
        private const long MaxFileSizeBytes = 24 * 1024 * 1024;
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

            if (new FileInfo(originalFilePath).Length <= MaxFileSizeBytes)
                return new PreparedAudioResult([originalFilePath], null);

            var tempDir = Path.Combine(Path.GetTempPath(), $"scribo_{Guid.NewGuid()}");
            Directory.CreateDirectory(tempDir);

            try
            {
                
                var compressedPath = Path.Combine(tempDir, "compressed.mp3");
                await RunFfmpegAsync(
                    ["-i", originalFilePath, "-vn", "-ac", "1", "-ar", "16000", "-b:a", "32k", "-y", compressedPath],
                    cancellationToken);

                if (new FileInfo(compressedPath).Length <= MaxFileSizeBytes)
                    return new PreparedAudioResult([compressedPath], tempDir);

                
                var chunkPattern = Path.Combine(tempDir, "chunk_%03d.mp3");
                await RunFfmpegAsync(
                    ["-i", compressedPath, "-f", "segment", "-segment_time", "1200", "-c", "copy", "-y", chunkPattern],
                    cancellationToken);

                var chunks = Directory.GetFiles(tempDir, "chunk_*.mp3")
                    .OrderBy(f => f)
                    .ToList();

                if (chunks.Count == 0)
                    throw new Exception("FFmpeg parçalama sonrası çıktı dosyası üretmedi.");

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


