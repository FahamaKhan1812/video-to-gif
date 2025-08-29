using MediaJobs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaJobs.Infrastructure.Configurations;
public class MediaFilesConfig : BaseEntityTypeConfiguration<MediaFile>
{
    protected override void ConfigureEntity(EntityTypeBuilder<MediaFile> builder)
    {
        builder.ToTable("MediaFiles");

        // Relationships
        builder.HasOne(m => m.Job)
               .WithOne(j => j.MediaFile)
               .HasForeignKey<MediaFile>(m => m.JobId)
               .OnDelete(DeleteBehavior.Cascade);

        // Properties
        builder.Property(m => m.FileName)
               .HasMaxLength(255)
               .IsRequired();

        builder.Property(m => m.FilePath)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(m => m.ContentType)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(m => m.ThumbnailPath)
               .HasMaxLength(500);
    }
}
