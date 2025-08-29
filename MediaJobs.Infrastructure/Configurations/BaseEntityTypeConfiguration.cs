using MediaJobs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaJobs.Infrastructure.Configurations;

public abstract class BaseEntityTypeConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        // Configure primary key
        builder.HasKey(e => e.Id);

        // Configure audit fields
        builder.Property(e => e.CreatedAt)
            .IsRequired();

        // Add global query filter for soft delete
        builder.HasQueryFilter(e => !e.IsDeleted);

        // Add indexes for commonly queried fields
        builder.HasIndex(e => e.CreatedAt);
        builder
            .HasIndex(e => e.IsDeleted);

        // Call ConfigureEntity to allow derived classes to add their own configuration
        ConfigureEntity(builder);
    }

    // Abstract method that derived configurations must implement
    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
}