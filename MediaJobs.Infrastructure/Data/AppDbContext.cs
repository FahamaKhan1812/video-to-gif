using MediaJobs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaJobs.Infrastructure.Data;
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Job> Jobs { get; set; }
    public DbSet<MediaFile> MediaFiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Apply all IEntityTypeConfiguration configurations automatically
        ApplyConfigurationsFromAssembly(modelBuilder);
    }

    private static void ApplyConfigurationsFromAssembly(ModelBuilder builder)
    {
        // Get all types in the current assembly that implement IEntityTypeConfiguration<>
        var entityTypes = typeof(AppDbContext).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)))
            .ToList();

        // Apply each configuration to the ModelBuilder
        foreach (var configuration in entityTypes.Select(Activator.CreateInstance))
        {
            builder.ApplyConfiguration((dynamic)configuration!);
        }
    }
}
