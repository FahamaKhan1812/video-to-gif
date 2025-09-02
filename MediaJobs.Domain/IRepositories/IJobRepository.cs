using MediaJobs.Common.Contracts.Jobs.Request;
using MediaJobs.Common.Contracts.Jobs.Response;
using MediaJobs.Common.Enums;
using MediaJobs.Common.Models;

namespace MediaJobs.Domain.IRepositories;

public interface IJobRepository
{
    Task<OperationResult<IReadOnlyList<JobDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<JobDto>?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<JobDto>> AddAsync(CreateJobDto job, CancellationToken cancellationToken = default);
    Task<OperationResult<JobDto>> UpdateAsync(Updatejob job, CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Domain-specific
    Task<OperationResult<IReadOnlyList<JobDto>>> GetPendingJobsAsync(CancellationToken cancellationToken = default);

    Task<OperationResult<JobDto>> UpdateJobStatusAsync(Guid jobId, JobStatus status,
        string? errorMessage = null,
        string? outputFilePath = null,
        CancellationToken cancellationToken = default);

    Task<JobDto?> TryReserveNextPendingJobAsync(CancellationToken cancellationToken = default);
}