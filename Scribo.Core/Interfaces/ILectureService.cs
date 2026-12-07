using Scribo.Core.Dtos;

namespace Scribo.Core.Interfaces
{
    public interface ILectureService
    {
        Task<LectureRecordDto> GetSingleLectureRecordAsync(int id,bool trackChanges);
        Task<IEnumerable<LectureRecordDto>> GetAllLectureRecordsByCourseNameAsync(string? courseName,DateTime? date,bool trackChanges);
        Task<LectureRecordDto> CreateLectureRecordAsync(LectureRecordForCreationDto recordDto, CancellationToken cancellationToken = default);
        Task SoftDeleteByIdAsync(int id);
        Task<IEnumerable<CourseSummaryDto>> GetCourseSummariesAsync();
        Task RetryLectureAsync(int id);
        Task<bool> IsDuplicateSubjectAsync(string courseName, string subject);
        Task ResummarizeLectureAsync(int id, CancellationToken cancellationToken = default);
    }
}
