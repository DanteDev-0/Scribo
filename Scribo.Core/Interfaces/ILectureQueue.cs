

namespace Scribo.Core.Interfaces
{
    public interface ILectureQueue
    {
        ValueTask EnqueueAsync(int Id, CancellationToken cancellationToken = default);

        ValueTask<int> DequeueAsync(CancellationToken cancellationToken);
    }
}
