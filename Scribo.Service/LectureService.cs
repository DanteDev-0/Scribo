using AutoMapper;
using Scribo.Core.Dtos;
using Scribo.Core.Interfaces;
using Scribo.Core.Models;
using Scribo.Service.Utils;


namespace Scribo.Service
{
    public class LectureService(IRepositoryManager repositoryManager,IMapper mapper,
        IFileStorageService fileStorageService, ILectureQueue lectureQueue) : ILectureService
    {
        private readonly IRepositoryManager _repositoryManager = repositoryManager;
        private readonly IMapper _mapper = mapper;
        
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly ILectureQueue _lectureQueue = lectureQueue;

        public async Task<LectureRecordDto> CreateLectureRecordAsync(LectureRecordForCreationDto recordDto, CancellationToken cancellationToken = default)
        {
            var savedFilePath = await _fileStorageService.SaveFileAsync(recordDto.AudioFile, cancellationToken);

            try {

                var newEntity = new LectureRecord
                {
                    CourseName = recordDto.CourseName,
                    Subject = recordDto.Subject,
                    AudioPath = savedFilePath,
                    Status = LectureStatus.Queued,
                    CreatedAt = DateTime.UtcNow,
                    DurationSeconds = recordDto.DurationSeconds
                };

                _repositoryManager.LectureRecord.Create(newEntity);
                await _repositoryManager.SaveAsync();
                await _lectureQueue.EnqueueAsync(newEntity.Id);

                return _mapper.Map<LectureRecordDto>(newEntity);


            } catch {
                if (!string.IsNullOrWhiteSpace(savedFilePath))
                    await _fileStorageService.RemoveFileAsync(savedFilePath);

                throw;

            }        
        }
        public async Task<IEnumerable<LectureRecordDto>> GetAllLectureRecordsByCourseNameAsync(string? courseName, DateTime? date, bool trackChanges)
        {
            var records = await _repositoryManager.LectureRecord.GetLectureRecordsByCourseAsync(courseName, date, trackChanges);
            return _mapper.Map<IEnumerable<LectureRecordDto>>(records);
        }
        public async Task<LectureRecordDto> GetSingleLectureRecordAsync(int id, bool trackChanges)
        {
            var records = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(id, trackChanges) ?? throw new Exception("Kayit bulunamadi");
            return _mapper.Map<LectureRecordDto>(records);

        }
        public async Task SoftDeleteByIdAsync(int id) 
        {
            var softDeletedRecord = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(id, true) ?? throw new KeyNotFoundException("kayit bulunamadi");
            softDeletedRecord.IsDeleted = true;
            
            if (!string.IsNullOrWhiteSpace(softDeletedRecord.AudioPath))
            {
                await _fileStorageService.RemoveFileAsync(softDeletedRecord.AudioPath);
                softDeletedRecord.AudioPath = null;
            }

            await _repositoryManager.SaveAsync();
            
        }
        public async Task<IEnumerable<CourseSummaryDto>> GetCourseSummariesAsync()
        {
            return await _repositoryManager.LectureRecord.GetCourseSummariesAsync();
        }
        public async Task RetryLectureAsync(int id)
        {
            var retryRecord = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(id, true) ?? throw new KeyNotFoundException("kayit bulunamadi");
            if (retryRecord.Status != LectureStatus.Failed)
                return;

            retryRecord.Status = LectureStatus.Queued;
            retryRecord.Progress = 0;
            retryRecord.ProgressMessage = "Sırada bekliyor...";
            retryRecord.ErrorMessage = null;
            
            await _repositoryManager.SaveAsync();

            await _lectureQueue.EnqueueAsync(retryRecord.Id);
        }
        public async Task<bool> IsDuplicateSubjectAsync(string courseName, string subject)
        {
            var targetCourse = courseName.NormalizeForCompare();
            var targetSubject = subject.NormalizeForCompare();

            if (string.IsNullOrEmpty(targetCourse) || string.IsNullOrEmpty(targetSubject))
                return false;

            var existingPairs = await _repositoryManager.LectureRecord.GetActiveCourseSubjectsAsync();

            return existingPairs.Any(x =>
                x.CourseName.NormalizeForCompare() == targetCourse &&
                x.Subject.NormalizeForCompare() == targetSubject);
        }
        public async Task ResummarizeLectureAsync(int id, CancellationToken cancellationToken = default)
        {
            var record = await _repositoryManager.LectureRecord.GetSingleLectureRecordAsync(id, false);
            if (record is null)
                throw new KeyNotFoundException("Kayıt bulunamadı.");

            if (string.IsNullOrWhiteSpace(record.RawTranscript))
                throw new InvalidOperationException("Ham transkript bulunamadığı için yeniden özetlenemez.");

            await _lectureQueue.EnqueueAsync(id, cancellationToken);
        }
    }
}
