using MediaJobs.Domain.Enums;

namespace MediaJobs.Domain.Entities;

public sealed class Job : BaseEntity
{
    public Guid MediaFileId { get; set; }
    public MediaFile MediaFile { get; set; } = default!;

    public JobStatus Status { get; set; } = JobStatus.Pending;
    public string? ErrorMessage { get; set; }               // In case FFmpeg fails
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Output (e.g. generated GIF, compressed file, etc.)
    public string? OutputFilePath { get; set; }
}
