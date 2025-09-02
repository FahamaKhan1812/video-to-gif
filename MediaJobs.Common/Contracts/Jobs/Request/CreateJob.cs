namespace MediaJobs.Common.Contracts.Jobs.Request;

public sealed record CreateJobDto(
    Guid MediaFileId
);