using Scribo.Core.Interfaces;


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
                    var repositoryManager = scope.ServiceProvider.GetRequiredService<IRepositoryManager>();
                    var queuedMember = await repositoryManager.LectureRecord.GetSingleLectureRecordAsync(nextQueueMember, true);

                    if (queuedMember is null)
                        continue;

                    queuedMember.Status = Core.Models.LectureStatus.Processing;
                    await repositoryManager.SaveAsync();

                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
                        queuedMember.FormattedNotes = "test";
                        queuedMember.CompletedAt = DateTime.UtcNow;
                        queuedMember.Status = Core.Models.LectureStatus.Completed;
                        await repositoryManager.SaveAsync();

                    }
                    catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                    {
                        queuedMember.Status = Core.Models.LectureStatus.Failed;
                        queuedMember.ErrorMessage = exception.Message;
                        await repositoryManager.SaveAsync();
                    }
                        
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                
            }

        }
    }
 } 
