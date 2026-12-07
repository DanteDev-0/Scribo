using Microsoft.Extensions.Logging;
using Scribo.Core.Interfaces;

namespace Scribo.Api.BackGroundWorkers
{
    public class LectureProcessingWorker(
        IServiceScopeFactory scopeFactory,
        ILectureQueue queue,
        ILogger<LectureProcessingWorker> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var nextQueueMember = await queue.DequeueAsync(stoppingToken);

                    using var scope = scopeFactory.CreateScope();
                    var lectureProcessor = scope.ServiceProvider.GetRequiredService<ILectureProcessingService>();

                    await lectureProcessor.ProcessLectureAsync(nextQueueMember, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Ders işlenirken beklenmeyen hata oluştu; worker çalışmaya devam ediyor.");
                }
            }
        }
    }
}