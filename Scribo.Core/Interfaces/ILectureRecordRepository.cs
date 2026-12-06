using Scribo.Core.Dtos;
using Scribo.Core.Models;

namespace Scribo.Core.Interfaces
{
    public interface ILectureRecordRepository : IReadRepository<LectureRecord>, ICreateRepository<LectureRecord> , IUpdateRepository<LectureRecord>
    {
        Task<LectureRecord?> GetSingleLectureRecordAsync(int id, bool trackChanges);
        Task<IEnumerable<LectureRecord>> GetLectureRecordsByCourseAsync(string? courseName, DateTime? date, bool trackChanges);
        Task<IEnumerable<CourseSummaryDto>> GetCourseSummariesAsync();
        Task<IEnumerable<CourseSubjectDto>> GetActiveCourseSubjectsAsync();
    }
}
