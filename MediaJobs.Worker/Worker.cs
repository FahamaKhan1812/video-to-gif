using MediaJobs.Worker.Interfaces;

namespace MediaJobs.Worker
{
    public class Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory
    ) : BackgroundService
    {
        private readonly ILogger<Worker> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = scopeFactory.CreateScope();
                var videoService = scope.ServiceProvider.GetRequiredService<IVideoProcessingService>();

                var job = await videoService.TryReserveNextPendingJobAsync(stoppingToken);
                if (job is not null)
                {
                    // input video absolute path
                    var inputPath = job.FilePath!;
                    await videoService.MarkJobStartedAsync(job.Id, stoppingToken);
                    // Convert video → GIF
                    var gifPath = await videoService.ConvertVideoToGifAsync(inputPath, stoppingToken);
                    await videoService.MarkJobCompletedAsync(job.Id, gifPath, stoppingToken);
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                }
            }
        }
    }
}