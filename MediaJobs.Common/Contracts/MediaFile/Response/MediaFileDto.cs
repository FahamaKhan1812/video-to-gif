namespace MediaJobs.Common.Contracts.MediaFile.Response;

public sealed record MediaFileDto(
    Guid Id,
    string FileName,
    string PublicUrl,
    long FileSize,
    string ContentType,
    string? ThumbnailPath,
    Guid? JobId
);