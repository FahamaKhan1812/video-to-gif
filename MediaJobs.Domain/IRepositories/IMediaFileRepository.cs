using MediaJobs.Common.Contracts.MediaFile.Request;
using MediaJobs.Common.Contracts.MediaFile.Response;
using MediaJobs.Common.Models;
using MediaJobs.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace MediaJobs.Domain.IRepositories;

public interface IMediaFileRepository
{
    Task<OperationResult<IReadOnlyList<MediaFileDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<MediaFileDto>?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<MediaFileDto>> AddAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task<OperationResult<MediaFileDto>> UpdateAsync(MediaFile mediaFile, CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // (optional, add later if needed)
    // Task<OperationResult<MediaFile>?> GetByPathAsync(string filePath, CancellationToken cancellationToken = default);
    // Task<OperationResult<MediaFile>?> GetWithJobsAsync(Guid id, CancellationToken cancellationToken = default);
}