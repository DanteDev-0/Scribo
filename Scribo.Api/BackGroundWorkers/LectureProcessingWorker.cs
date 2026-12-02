using Scribo.Core.Interfaces;
using Scribo.Service;


namespace Scribo.Api.BackGroundWorkers
{
    public class LectureProcessingWorker(IServiceScopeFactory scopeFactory, ILectureQueue queue) : BackgroundService
    {
        private readonly ILectureQueue _queue = queue;
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                
                while (!stoppingToken.IsCancellationRequested)
                {
                    var nextQueueMember = await _queue.DequeueAsync(stoppingToken);

                    using var scope = _scopeFactory.CreateScope();
                    var lectureProcessor = scope.ServiceProvider.GetRequiredService<ILectureProcessingService>();

                    await lectureProcessor.ProcessLectureAsync(nextQueueMember,stoppingToken);

                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                
            }

        }
    }
 } 
