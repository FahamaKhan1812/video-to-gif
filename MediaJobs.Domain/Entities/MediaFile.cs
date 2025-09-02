namespace MediaJobs.Domain.Entities;
public class MediaFile : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }

    // one-to-one: each MediaFile has exactly one Job
    public virtual Job? Job { get; set; }
}