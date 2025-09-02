using MediaJobs.Common.Enums;

namespace MediaJobs.Common.Contracts.Jobs.Request;

public sealed record Updatejob(
    Guid Id,
    JobStatus Status,
    string? ErrorMessage,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    string? OutputFilePath
);