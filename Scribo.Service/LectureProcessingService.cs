using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Logging;
using Scribo.Core.Interfaces;
using Scribo.Core.Models;
using System.Text;


namespace Scribo.Service
{
    public class LectureProcessingService(IRepositoryManager repositoryManager, 
        IAudioTranscriptionService audioTranscriptionService, ITextSummarizationService textSummarizationService,
        IFileStorageService fileStorageService,IAudioProcessorService audioProcessorService,ILogger<LectureProcessingService> logger) : ILectureProcessingService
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
                await _repositoryManager.SaveAsync();

                if (string.IsNullOrWhiteSpace(record.RawTranscript))
                {
                    var filePath = record.AudioPath ?? throw new Exception("Dosya yolu bulunamadi.");
                    PreparedAudioResult? preparedAudio = null;
                    StringBuilder stringBuilder = new StringBuilder();

                    try
                    {
                        preparedAudio = await _audioProcessorService.PrepareAudioAsync(filePath, cancellationToken);
                        var currentPrompt = $"{record.CourseName} - {record.Subject}";

                        foreach (var audio in preparedAudio.FilePaths)
                        {
                            var whisper = await _audioTranscriptionService.TranscribeAudioAsync(audio, currentPrompt, cancellationToken);
                            if (!string.IsNullOrWhiteSpace(whisper))
                            {
                                currentPrompt = whisper.Length > 200 ? whisper[^200..] : whisper;
                                stringBuilder.AppendLine(whisper);
                            }   
                        }
                    }
                    finally { _audioProcessorService.CleanupTempDirectory(preparedAudio?.TempDirectoryPath); }
                    
                        var fullTranscript = stringBuilder.ToString().Trim();
                        
                        if(string.IsNullOrWhiteSpace(fullTranscript))
                            throw new Exception("Whisper bos transkript dondu.");
                        
                        record.RawTranscript = fullTranscript;
                        await _repositoryManager.SaveAsync();

                    await _fileStorageService.RemoveFileAsync(filePath);

                }

                var summarizer = await _textSummarization.SummarizeLectureAsync(record.RawTranscript, record.CourseName,record.Subject, cancellationToken);


                if (string.IsNullOrWhiteSpace(summarizer))
                    throw new Exception("bos kayit");
                
                record.FormattedNotes = summarizer;
                record.CompletedAt = DateTime.UtcNow;
                record.Status = LectureStatus.Completed;
                await _repositoryManager.SaveAsync();
                

            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                record.Status = LectureStatus.Failed;
                record.ErrorMessage = exception.Message;
                _logger.LogError(exception, "Ders kaydi islenirken hata olustu. RecordId: {Id}", Id);
                await _repositoryManager.SaveAsync();
            }
            
        }
    }
}
