using Scribo.Core.Interfaces;
using System.Threading.Channels;

namespace Scribo.Service
{
    public class LectureQueue : ILectureQueue
    {
        // kanal belirleme
        private readonly Channel<int> _queue = Channel.CreateUnbounded<int>();
        public ValueTask EnqueueAsync(int Id, CancellationToken cancellationToken = default) =>
            _queue.Writer.WriteAsync(Id, cancellationToken); // kuyruk girisi

        public ValueTask<int> DequeueAsync(CancellationToken cancellationToken) =>
            _queue.Reader.ReadAsync(cancellationToken); // kuyrugu isleyen method   

    }
}
