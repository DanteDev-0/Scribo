

namespace Scribo.Core.Interfaces
{
    public interface ILectureProcessingService
    {
        Task ProcessLectureAsync(int lectureId, CancellationToken cancellationToken);
    }
}
