using MediaJobs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaJobs.Infrastructure.Configurations;
public class JobsConfig : BaseEntityTypeConfiguration<Job>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs");
      
        // Enum mapping
        builder.Property(j => j.Status)
               .HasConversion<int>() // store as int
               .IsRequired();

        // Properties
        builder.Property(j => j.ErrorMessage)
               .HasMaxLength(500);

        builder.Property(j => j.OutputFilePath)
               .HasMaxLength(500);
        
        builder.HasIndex(j => j.MediaFileId);
    }
}
