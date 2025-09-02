using MediaJobs.Domain.IRepositories;
using MediaJobs.Infrastructure.Extensions;
using MediaJobs.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediaJobs.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.ConfigureDatabase(configuration);


        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IMediaFileRepository, MediaFileRepository>();
    }
}