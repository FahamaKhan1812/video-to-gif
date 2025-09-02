using MediaJobs.Common.Contracts.Jobs.Request;
using MediaJobs.Common.Contracts.MediaFile.Response;
using MediaJobs.Common.Enums;
using MediaJobs.Common.Models;
using MediaJobs.Domain.Entities;
using MediaJobs.Domain.IRepositories;
using MediaJobs.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace MediaJobs.Infrastructure.Repositories;

public sealed class MediaFileRepository(
    AppDbContext dbContext,
    IConfiguration configuration,
    IJobRepository jobRepository,
    IHostEnvironment hostEnvironment) : IMediaFileRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly IConfiguration _configuration = configuration;
    private readonly IHostEnvironment _hostEnvironment = hostEnvironment;

    private readonly IJobRepository _jobRepository = jobRepository;

    private const string _notFoundErrorMessage = "Media file not found";

    private const long _maxFileSize = 15 * 1024 * 1024; // 15 MB

    // Use absolute a path directly from config
    private readonly string _uploadPath = configuration["FileUpload:AbsolutePath"] ??
                                          Path.Combine(hostEnvironment.ContentRootPath, "wwwroot", "uploads", "videos");

    public async Task<OperationResult<IReadOnlyList<MediaFileDto>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<IReadOnlyList<MediaFileDto>>
        {
            Data = await _dbContext.MediaFiles
                .AsNoTracking()
                .Include(m => m.Job)
                .Select(x => new MediaFileDto(
                        x.Id,
                        x.FileName,
                        x.FilePath,
                        x.FileSize,
                        x.ContentType,
                        x.ThumbnailPath,
                        x.Job != null ? x.Job.Id : null
                    )
                )
                .ToListAsync(cancellationToken)
        };

        return result;
    }

    public async Task<OperationResult<MediaFileDto>?> GetByIdAsync(Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<MediaFileDto>();
        var mediaFileData = await FindJobByIdAsync(id, cancellationToken);
        if (mediaFileData == null)
        {
            result.AddError(ErrorCode.NotFound, _notFoundErrorMessage);
            return result;
        }

        result.Data = new MediaFileDto(
            mediaFileData.Id,
            mediaFileData.FileName,
            mediaFileData.PublicUrl,
            mediaFileData.FileSize,
            mediaFileData.ContentType,
            mediaFileData.ThumbnailPath,
            mediaFileData.JobId
        );

        return result;
    }

    public async Task<OperationResult<MediaFileDto>> AddAsync(IFormFile file,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult<MediaFileDto>();
        string? absolutePath = null;
        string? relativePath = null;

        // Step 1: Validate file size
        if (file.Length > _maxFileSize)
        {
            result.AddError(ErrorCode.ValidationError, $"File size exceeds 15 MB limit");
            return result;
        }

        // Step 2: Validate content type (videos only)
        var allowedContentTypes = new[] { "video/mp4", "video/avi", "video/mov", "video/wmv", "video/webm" };
        if (!allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
        {
            result.AddError(ErrorCode.ValidationError, $"Content type '{file.ContentType}' is not supported");
            return result;
        }

        // Step 3: Generate file path components
        var now = DateTime.UtcNow;
        var year = now.Year.ToString();
        var month = now.Month.ToString("D2");
        var extension = Path.GetExtension(file.FileName)?.TrimStart('.')?.ToLowerInvariant() ?? "unknown";

        var originalNameWithoutExtension = Path
            .GetFileNameWithoutExtension(file.FileName)
            .Replace(" ", "-")
            .Aggregate("", (acc, c) => acc + (Path.GetInvalidFileNameChars().Contains(c) ? '-' : c));

        // Limit name length for safety
        originalNameWithoutExtension = originalNameWithoutExtension.Length > 50
            ? originalNameWithoutExtension[..50]
            : originalNameWithoutExtension;

        // Step 4: Construct stored a file name
        var guid = Guid.NewGuid().ToString();
        var storedFileName = $"{guid}-{originalNameWithoutExtension}.{extension}";

        var configPath = configuration["FileUpload:Path"] ?? "uploads/videos";

        // relative path for storage in DB
        relativePath = Path.Combine(configPath, year, month, storedFileName)
            .Replace("\\", "/");

        // absolute path for saving to disk
        absolutePath = Path.Combine(_uploadPath, year, month, storedFileName);

        var configRelativePath = configuration["FileUpload:RelativePath"] ?? "uploads/videos";
        relativePath = Path.Combine(configRelativePath, year, month, storedFileName).Replace("\\", "/");

        // Public URL (frontend)
        var baseUrl = configuration["AppSettings:BaseUrl"]!.TrimEnd('/');
        var publicUrl = $"{baseUrl}/{relativePath}";

        // Step 5: Ensure a directory exists
        var directory = Path.GetDirectoryName(absolutePath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory!);

        // Step 6: Save a file to disk
        await using (var stream = new FileStream(absolutePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        // Step 7: Create and save MediaFile entity
        var entity = new MediaFile()
        {
            FileName = file.FileName,
            FilePath = relativePath, // ✅ only store relative a path in DB
            FileSize = file.Length,
            ContentType = file.ContentType,
            CreatedAt = DateTime.UtcNow
        };

        var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (transaction)
            {
                var savedEntity = await _dbContext.MediaFiles.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var job = await _jobRepository.AddAsync(new CreateJobDto(savedEntity.Entity.Id),
                    cancellationToken);

                result.Data = new MediaFileDto(
                    savedEntity.Entity.Id,
                    savedEntity.Entity.FileName,
                    publicUrl,
                    savedEntity.Entity.FileSize,
                    savedEntity.Entity.ContentType,
                    savedEntity.Entity.ThumbnailPath,
                    job.Data!.Id
                );

                await transaction.CommitAsync(cancellationToken);
                return result;
            }
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);

            // Cleanup file if DB failed
            if (!string.IsNullOrEmpty(absolutePath) && File.Exists(absolutePath))
            {
                try
                {
                    File.Delete(absolutePath);
                }
                catch
                {
                    /* ignore */
                }
            }

            result.AddError(ErrorCode.UnknownError, "An error occurred while saving the media file");
            return result;
        }
    }


    public async Task<OperationResult<MediaFileDto>> UpdateAsync(MediaFile mediaFile,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    private async Task<MediaFileDto?> FindJobByIdAsync(Guid mediaFileId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.MediaFiles
            .AsNoTracking()
            .Select(x =>
                new MediaFileDto(
                    x.Id,
                    x.FileName,
                    x.FilePath,
                    x.FileSize,
                    x.ContentType,
                    x.ThumbnailPath,
                    x.Job != null ? x.Job.Id : null)
            )
            .FirstOrDefaultAsync(x => x.Id == mediaFileId, cancellationToken);
    }
}