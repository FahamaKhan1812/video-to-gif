namespace MediaJobs.Common.Contracts.Jobs.Response;

public sealed record JobDto(
    Guid Id,
    Guid MediaFileId,
    string Status,
    string? ErrorMessage,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    string? OutputFilePath,
    string? FilePath = null
);