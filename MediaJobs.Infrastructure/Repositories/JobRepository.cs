using MediaJobs.Common.Contracts.Jobs.Request;
using MediaJobs.Common.Contracts.Jobs.Response;
using MediaJobs.Common.Enums;
using MediaJobs.Common.Models;
using MediaJobs.Domain.Entities;
using MediaJobs.Domain.IRepositories;
using MediaJobs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MediaJobs.Infrastructure.Repositories;

public sealed class JobRepository(AppDbContext dbContext) : IJobRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private const string _notFoundErrorMessage = "Job not found";

    public async Task<OperationResult<IReadOnlyList<JobDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<IReadOnlyList<JobDto>>
        {
            Data = await _dbContext.Jobs
                .AsNoTracking()
                .Select(x => new JobDto(
                    x.Id,
                    x.MediaFileId,
                    x.Status.ToString(),
                    x.ErrorMessage,
                    x.StartedAt,
                    x.CompletedAt,
                    x.OutputFilePath,
                    null
                ))
                .ToListAsync(cancellationToken)
        };

        return result;
    }

    public async Task<OperationResult<JobDto>?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<JobDto>();
        var jobData = await FindJobByIdAsync(id, cancellationToken);
        if (jobData == null)
        {
            result.AddError(ErrorCode.NotFound, _notFoundErrorMessage);
            return result;
        }

        result.Data = new JobDto(
            jobData.Id,
            jobData.MediaFileId,
            jobData.Status.ToString(),
            jobData.ErrorMessage,
            jobData.StartedAt,
            jobData.CompletedAt,
            jobData.OutputFilePath
        );

        return result;
    }

    public async Task<OperationResult<JobDto>> AddAsync(CreateJobDto job, CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<JobDto>();
        var entity = new Job
        {
            MediaFileId = job.MediaFileId,
            Status = JobStatus.Pending,
            CreatedAt = DateTime.UtcNow,
        };

        _dbContext.Jobs.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        result.Data = new JobDto(
            entity.Id,
            entity.MediaFileId,
            entity.Status.ToString(),
            entity.ErrorMessage,
            entity.StartedAt,
            entity.CompletedAt,
            entity.OutputFilePath
        );

        return result;
    }

    public async Task<OperationResult<JobDto>> UpdateAsync(Updatejob job, CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<JobDto>();
        var entity = await FindJobByIdAsync(job.Id, cancellationToken);
        if (entity == null)
        {
            result.AddError(ErrorCode.NotFound, _notFoundErrorMessage);
            return result;
        }

        entity.Status = job.Status;
        entity.ErrorMessage = job.ErrorMessage;
        entity.OutputFilePath = job.OutputFilePath;
        entity.StartedAt = job.StartedAt;
        entity.CompletedAt = job.CompletedAt;
        entity.UpdatedAt = DateTime.UtcNow;

        _dbContext.Jobs.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        result.Data = new JobDto(
            entity.Id,
            entity.MediaFileId,
            entity.Status.ToString(),
            entity.ErrorMessage,
            entity.StartedAt,
            entity.CompletedAt,
            entity.OutputFilePath
        );

        return result;
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<bool>();

        var entity = await FindJobByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            result.AddError(ErrorCode.NotFound, _notFoundErrorMessage);
            return result;
        }

        _dbContext.Jobs.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        result.Data = true;

        return result;
    }

    public async Task<OperationResult<IReadOnlyList<JobDto>>> GetPendingJobsAsync(
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<IReadOnlyList<JobDto>>
        {
            Data = await _dbContext.Jobs
                .AsNoTracking()
                .Where(x => x.Status == JobStatus.Pending)
                .Select(x => new JobDto(
                    x.Id,
                    x.MediaFileId,
                    x.Status.ToString(),
                    x.ErrorMessage,
                    x.StartedAt,
                    x.CompletedAt,
                    x.OutputFilePath,
                    null
                ))
                .ToListAsync(cancellationToken)
        };

        return result;
    }

    public async Task<OperationResult<JobDto>> UpdateJobStatusAsync(
        Guid jobId,
        JobStatus status,
        string? errorMessage = null,
        string? outputFilePath = null,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<JobDto>();
        var entity = await _dbContext.Jobs
            .FirstOrDefaultAsync(j => j.Id == jobId, cancellationToken);
        if (entity == null)
        {
            result.AddError(ErrorCode.NotFound, _notFoundErrorMessage);
            return result;
        }

        entity.Status = status;
        entity.ErrorMessage = errorMessage;
        entity.UpdatedAt = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(outputFilePath))
            entity.OutputFilePath = outputFilePath;

        switch (status)
        {
            case JobStatus.Processing:
                entity.StartedAt = DateTime.UtcNow;
                break;
            case JobStatus.Completed or JobStatus.Failed:
                entity.CompletedAt = DateTime.UtcNow;
                break;
        }

        _dbContext.Jobs.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        result.Data = new JobDto(
            entity.Id,
            entity.MediaFileId,
            entity.Status.ToString(),
            entity.ErrorMessage,
            entity.StartedAt,
            entity.CompletedAt,
            entity.OutputFilePath
        );

        return result;
    }

    public async Task<JobDto?> TryReserveNextPendingJobAsync(CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        // 1. Pick the next pending job (status = 0 = Pending)
        var job = await _dbContext.Jobs
            .FromSqlInterpolated($@"
                SELECT * FROM ""Jobs""
                WHERE ""Status"" = 0
                ORDER BY ""CreatedAt""
                LIMIT 1
                FOR UPDATE SKIP LOCKED")
            .FirstOrDefaultAsync(cancellationToken);

        if (job == null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        await _dbContext.Entry(job)
            .Reference(j => j.MediaFile)
            .LoadAsync(cancellationToken);

        // 2. Update it to Processing
        job.Status = JobStatus.Processing;
        job.StartedAt = DateTime.UtcNow;

        var mappedJobData = new JobDto(
            job.Id,
            job.MediaFileId,
            job.Status.ToString(),
            job.ErrorMessage,
            job.StartedAt,
            job.CompletedAt,
            job.OutputFilePath,
            job.MediaFile!.FilePath);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return mappedJobData;
    }

    private async Task<Job?> FindJobByIdAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Jobs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == jobId, cancellationToken);
    }
}