using Microsoft.Extensions.Logging;
using Scribo.Core.Interfaces;
using Scribo.Core.Models;
using System.Text;

namespace Scribo.Service
{
    public class LectureProcessingService(
        IRepositoryManager repositoryManager,
        IAudioTranscriptionService audioTranscriptionService,
        ITextSummarizationService textSummarizationService,
        IFileStorageService fileStorageService,
        IAudioProcessorService audioProcessorService,
        ILogger<LectureProcessingService> logger) : ILectureProcessingService
    {
        private readonly IRepositoryManager _repositoryManager = repositoryManager;
        private readonly IAudioTranscriptionService _audioTranscriptionService = audioTranscriptionService;
        private readonly ITextSummarizationService _textSummarization = textSummarizationService;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly IAudioProcessorService _audioProcessorService = audioProcessorService;
        private readonly ILogger<LectureProcessingService> _logger = logger;

        public async Task ProcessLectureAsync(int Id, CancellationToken cancellationToken)
        {
            var record = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(Id, true);
            if (record is null)
                return;

            try
            {
                record.Status = LectureStatus.Processing;
                record.ErrorMessage = null;
                record.Progress = 10;
                record.ProgressMessage = "Ses dosyası hazırlanıyor...";
                await _repositoryManager.SaveAsync();

                if (string.IsNullOrWhiteSpace(record.RawTranscript))
                {
                    var filePath = record.AudioPath ?? throw new Exception("Dosya yolu bulunamadi.");
                    PreparedAudioResult? preparedAudio = null;
                    var stringBuilder = new StringBuilder();

                    try
                    {
                        preparedAudio = await _audioProcessorService.PrepareAudioAsync(filePath, cancellationToken);
                        var filePaths = preparedAudio.FilePaths.ToList();
                        var totalChunks = Math.Max(1, filePaths.Count);
                        var whisperPrompt = $"Üniversite dersi: {record.CourseName}. Konu: {record.Subject}.";

                        for (int i = 0; i < filePaths.Count; i++)
                        {
                            record.ProgressMessage = totalChunks > 1
                                ? $"Ses metne dönüştürülüyor ({i + 1}/{totalChunks})..."
                                : "Ses metne dönüştürülüyor...";
                            await _repositoryManager.SaveAsync();

                            var whisper = await _audioTranscriptionService.TranscribeAudioAsync(
                                filePaths[i], whisperPrompt, cancellationToken);

                            if (!string.IsNullOrWhiteSpace(whisper))
                                stringBuilder.AppendLine(whisper);

                            // 15% -> 70% arası chunk bazlı ilerleme
                            record.Progress = 15 + (int)Math.Round(((i + 1) / (double)totalChunks) * 55);
                            await _repositoryManager.SaveAsync();
                        }
                    }
                    finally
                    {
                        _audioProcessorService.CleanupTempDirectory(preparedAudio?.TempDirectoryPath);
                    }

                    var fullTranscript = stringBuilder.ToString().Trim();
                    if (string.IsNullOrWhiteSpace(fullTranscript))
                        throw new Exception("Whisper boş transkript döndü.");

                    record.RawTranscript = fullTranscript;
                    await _repositoryManager.SaveAsync();

                    try
                    {
                        await _fileStorageService.RemoveFileAsync(filePath);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Orijinal ses dosyası silinemedi, işleme devam ediliyor: {FilePath}", filePath);
                    }
                }

                record.Progress = 75;
                record.ProgressMessage = "Ders notu ve özet hazırlanıyor...";
                await _repositoryManager.SaveAsync();

                var summarizer = await _textSummarization.SummarizeLectureAsync(
                    record.RawTranscript, record.CourseName, record.Subject, cancellationToken);

                if (string.IsNullOrWhiteSpace(summarizer))
                    throw new Exception("Özet oluşturulamadı.");

                record.FormattedNotes = summarizer;
                record.CompletedAt = DateTime.UtcNow;
                record.Status = LectureStatus.Completed;
                record.Progress = 100;
                record.ProgressMessage = null;
                record.ErrorMessage = null;
                await _repositoryManager.SaveAsync();
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                record.Status = LectureStatus.Failed;
                record.ErrorMessage = "Ders notu hazırlanırken bir hata oluştu. Lütfen tekrar deneyin.";
                record.ProgressMessage = null;
                _logger.LogError(exception, "Ders kaydi islenirken hata olustu. RecordId: {Id}", Id);
                await _repositoryManager.SaveAsync();
            }
        }
    }
}