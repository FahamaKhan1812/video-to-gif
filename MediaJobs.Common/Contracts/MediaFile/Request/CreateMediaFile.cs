namespace MediaJobs.Common.Contracts.MediaFile.Request;

public record CreateMediaFile(
    string FileName,
    long FileSize,
    string ContentType,
    Stream FileStream,
    string? ThumbnailPath = null);