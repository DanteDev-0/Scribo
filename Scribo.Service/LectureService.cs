using AutoMapper;
using Scribo.Core.Dtos;
using Scribo.Core.Interfaces;
using Scribo.Core.Models;

namespace Scribo.Service
{
    public class LectureService(IRepositoryManager repositoryManager,IMapper mapper, 
        IAudioTranscriptionService transcriptionService, ITextSummarizationService summarizationService) : ILectureService
    {
        private readonly IRepositoryManager _repositoryManager = repositoryManager;
        private readonly IMapper _mapper = mapper;
        private readonly IAudioTranscriptionService _transcriptionService = transcriptionService;
        private readonly ITextSummarizationService _summarizationService = summarizationService;

        public async Task<LectureRecordDto> CreateLectureRecordAsync(LectureRecordForCreationDto recordDto)
        {
            await Task.Delay(5000);
            //var rawTranscript = await _transcriptionService.TranscribeAudioAsync(recordDto.AudioFile);

            //var formattedNotes = await _summarizationService.SummarizeLectureAsync(
            //    rawTranscript,
            //    recordDto.CourseName,
            //    recordDto.Subject);
            var fileSizeKb = Math.Round(recordDto.AudioFile.Length / 1024.0, 2);

            var formattedNotes = $"""
        ## Test Özeti (Mock Veri)
        Ses dosyası backend'e sorunsuz ulaştı ve OpenAI çağrısı atlanarak bu sahte not üretildi.

        - **Ders:** {recordDto.CourseName}
        - **Süre:** **{recordDto.DurationSeconds} saniye**
        - **Dosya Adı:** `{recordDto.AudioFile.FileName}`
        - **Dosya Boyutu:** **{fileSizeKb} KB**
        - **Kayıt Zamanı (UTC):** {DateTime.UtcNow:dd.MM.yyyy HH:mm}
        """;

            var entity = _mapper.Map<LectureRecord>(recordDto);
            entity.FormattedNotes = formattedNotes;

            _repositoryManager.LectureRecord.Create(entity);
            await _repositoryManager.SaveAsync(); 

            return _mapper.Map<LectureRecordDto>(entity);
        }

        public async Task<IEnumerable<LectureRecordDto>> GetAllLectureRecordsByCourseNameAsync(string courseName, DateTime? date, bool trackChanges)
        {
            var records = await _repositoryManager.LectureRecord.GetLectureRecordsByCourseAsync(courseName, date, trackChanges);
            return _mapper.Map<IEnumerable<LectureRecordDto>>(records);
        }

        public async Task<LectureRecordDto> GetSingleLectureRecordAsync(int id, bool trackChanges)
        {
            var records = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(id, trackChanges) ?? throw new Exception("Kayit bulunamadi");
            return _mapper.Map<LectureRecordDto>(records);

        }

    }
}
