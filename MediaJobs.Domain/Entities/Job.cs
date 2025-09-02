using MediaJobs.Common.Enums;

namespace MediaJobs.Domain.Entities;

public class Job : BaseEntity
{

    public JobStatus Status { get; set; } = JobStatus.Pending;
    public string? ErrorMessage { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? OutputFilePath { get; set; }
 
    // one-to-one: Job depends on MediaFile
    public Guid MediaFileId { get; set; }
    public virtual MediaFile? MediaFile { get; set; } = null;
}
