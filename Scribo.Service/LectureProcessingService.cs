using Scribo.Core.Interfaces;
using Scribo.Core.Models;


namespace Scribo.Service
{
    public class LectureProcessingService(IRepositoryManager repositoryManager, 
        IAudioTranscriptionService audioTranscriptionService, ITextSummarizationService textSummarizationService,
        IFileStorageService fileStorageService) : ILectureProcessingService
    {
        private readonly IRepositoryManager _repositoryManager = repositoryManager;
        private readonly IAudioTranscriptionService _audioTranscriptionService = audioTranscriptionService;
        private readonly ITextSummarizationService _textSummarization = textSummarizationService;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        public async Task ProcessLectureAsync(int Id, CancellationToken cancellationToken)
        {
            var record = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(Id, true);
                
            if(record is null)
               return;
            
            var prompt = $"{record.CourseName} - {record.Subject}";
            
            try
            {
                record.Status = LectureStatus.Processing;
                await _repositoryManager.SaveAsync();

                if (string.IsNullOrWhiteSpace(record.RawTranscript))
                {
                    var filePath = record.AudioPath ?? throw new Exception("Dosya yolu bulunamadi.");
                    

                    var whisper = await _audioTranscriptionService.TranscribeAudioAsync(filePath, prompt, cancellationToken);
                    if (string.IsNullOrWhiteSpace(whisper))
                        throw new Exception("Whisper bos transkript dondu.");

                    record.RawTranscript = whisper;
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
                await _repositoryManager.SaveAsync();
            }
            
        }
    }
}
