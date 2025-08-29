using MediaJobs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaJobs.Infrastructure.Configurations;
public class JobsConfig : BaseEntityTypeConfiguration<Job>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs");

        // Relationships
        builder.HasOne(j => j.MediaFile)
               .WithOne(m => m.Job)
               .HasForeignKey<Job>(j => j.MediaFileId)
               .OnDelete(DeleteBehavior.Cascade);

        // Enum mapping
        builder.Property(j => j.Status)
               .HasConversion<int>() // store as int
               .IsRequired();

        // Properties
        builder.Property(j => j.ErrorMessage)
               .HasMaxLength(500);

        builder.Property(j => j.OutputFilePath)
               .HasMaxLength(500);
    }
}
