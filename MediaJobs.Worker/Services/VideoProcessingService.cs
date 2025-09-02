using System.Diagnostics;
using MediaJobs.Common.Contracts.Jobs.Response;
using MediaJobs.Common.Enums;
using MediaJobs.Domain.IRepositories;
using MediaJobs.Worker.Interfaces;

namespace MediaJobs.Worker.Services;

public class VideoProcessingService(
    IJobRepository jobRepository,
    ILogger<VideoProcessingService> logger,
    IConfiguration configuration)
    : IVideoProcessingService
{
    private readonly IConfiguration _configuration = configuration;

    public async Task<JobDto?> TryReserveNextPendingJobAsync(CancellationToken cancellationToken = default)
    {
        // Tries to reserve a job (atomically update Pending -> Processing)
        var job = await jobRepository.TryReserveNextPendingJobAsync(cancellationToken);

        if (job == null)
        {
            logger.LogDebug("No pending job found for processing.");
        }
        else
        {
            logger.LogInformation("Reserved job {JobId} for processing.", job.Id);
        }

        return job;
    }

    public async Task ProcessJobAsync(JobDto job, CancellationToken cancellationToken = default)
    {
        try
        {
            await MarkJobStartedAsync(job.Id, cancellationToken);

            // Simulate actual processing (later we’ll integrate FFmpeg or similar)
            logger.LogInformation("Processing job {JobId} for MediaFile {MediaFileId}", job.Id, job.MediaFileId);

            // TODO: replace with real transcoding / processing
            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

            // Example: generate output a path (under uploads/processed)
            var outputFilePath = Path.Combine("uploads", "processed", $"{job.MediaFileId}.mp4");

            await MarkJobCompletedAsync(job.Id, outputFilePath, cancellationToken);

            logger.LogInformation("Job {JobId} completed successfully.", job.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing job {JobId}", job.Id);
            await MarkJobFailedAsync(job.Id, ex.Message, cancellationToken);
        }
    }

    public async Task MarkJobStartedAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        await jobRepository.UpdateJobStatusAsync(
            jobId,
            JobStatus.Processing,
            cancellationToken: cancellationToken
        );
        logger.LogInformation("Job {JobId} marked as started.", jobId);
    }

    public async Task MarkJobCompletedAsync(Guid jobId, string outputFilePath,
        CancellationToken cancellationToken = default)
    {
        await jobRepository.UpdateJobStatusAsync(
            jobId,
            JobStatus.Completed,
            null,
            outputFilePath,
            cancellationToken: cancellationToken
        );
        logger.LogInformation("Job {JobId} marked as completed. Output: {Output}", jobId, outputFilePath);
    }

    public async Task MarkJobFailedAsync(Guid jobId, string errorMessage, CancellationToken cancellationToken = default)
    {
        await jobRepository.UpdateJobStatusAsync(
            jobId,
            JobStatus.Failed,
            errorMessage,
            cancellationToken: cancellationToken
        );
        logger.LogWarning("Job {JobId} marked as failed. Error: {Error}", jobId, errorMessage);
    }

    public async Task<string> ConvertVideoToGifAsync(string inputPath, CancellationToken cancellationToken)
    {
        // Get the storage root from configuration
        var storageRoot =
            _configuration["Storage:RootPath"]!; // "D:\dev_fahama\development\WEB API Projects\MediaJobs\MediaJobs.Api"

        // Combine with the relative path from database
        var absoluteInputPath = Path.Combine(storageRoot, inputPath.Replace('/', Path.DirectorySeparatorChar));

        if (!File.Exists(absoluteInputPath))
            throw new FileNotFoundException($"Input video not found at: {absoluteInputPath}", absoluteInputPath);

        // Generate absolute output path for the GIF
        var absoluteOutputPath = Path.ChangeExtension(absoluteInputPath, ".gif");

        // Use absolute paths in FFmpeg command
        // Higher quality single-pass approach
        var ffmpegArgs =
            $"-y -i \"{absoluteInputPath}\" -vf \"fps=15,scale=640:-1:flags=lanczos,split[s0][s1];[s0]" +
            $"palettegen=max_colors=256:reserve_transparent=0[p];[s1][p]paletteuse=dither=bayer:bayer_scale=5\"" +
            $" \"{absoluteOutputPath}\"";
        
        var startInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = ffmpegArgs,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process();
        process.StartInfo = startInfo;
        process.Start();

        var stderr = await process.StandardError.ReadToEndAsync(cancellationToken);
        var stdout = await process.StandardOutput.ReadToEndAsync(cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"FFmpeg failed with exit code {process.ExitCode}\n{stderr}");
        }

        // Return relative path for database storage
        return Path.ChangeExtension(inputPath, ".gif");
    }
}