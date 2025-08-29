namespace MediaJobs.Domain.Entities;
public sealed class MediaFile : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;   // Where file is stored
    public long FileSize { get; set; }                     // Bytes
    public string ContentType { get; set; } = string.Empty; // e.g. video/mp4
    public string? ThumbnailPath { get; set; }              // optional preview image
    public Guid? JobId { get; set; }                        // Link back to processing job
    public Job? Job { get; set; }                           // Navigation property
}
