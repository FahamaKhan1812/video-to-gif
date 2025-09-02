using MediaJobs.Common.Contracts.Jobs.Response;

namespace MediaJobs.Worker.Interfaces;

public interface IVideoProcessingService
{
    /// <summary>
    /// Attempts to reserve the next pending job for processing.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>A reserved JobDto or null if no pending jobs exist.</returns>
    Task<JobDto?> TryReserveNextPendingJobAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the processing for a given job.
    /// This could involve transcoding, generating thumbnails, etc.
    /// </summary>
    /// <param name="job">The job to process.</param>
    /// <param name="cancellationToken"></param>
    Task ProcessJobAsync(JobDto job, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a job as started in the database.
    /// </summary>
    Task MarkJobStartedAsync(Guid jobId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a job as successfully completed.
    /// </summary>
    Task MarkJobCompletedAsync(Guid jobId, string outputFilePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a job as failed with an error message.
    /// </summary>
    Task MarkJobFailedAsync(Guid jobId, string errorMessage, CancellationToken cancellationToken = default);
    
    Task<string> ConvertVideoToGifAsync(string inputPath, CancellationToken cancellationToken);

}