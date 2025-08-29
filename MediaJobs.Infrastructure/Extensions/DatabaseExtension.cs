using MediaJobs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediaJobs.Infrastructure.Extensions;

public static class DatabaseExtension
{
    public static void ConfigureDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        // Register the main application DbContext
        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("PostgresDbConnection"));
        });

        // Configure Identity
        //services.AddIdentity<AppUser, IdentityRole<Guid>>(opt =>
        //{
        //    opt.Password.RequireDigit = false;
        //    opt.Password.RequiredLength = 3;
        //    opt.Password.RequireNonAlphanumeric = false;
        //    opt.Password.RequireUppercase = false;
        //    opt.Password.RequireLowercase = false;

        //    opt.Lockout.AllowedForNewUsers = true;
        //    opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
        //    opt.Lockout.MaxFailedAccessAttempts = 2;
        //})
        //    .AddEntityFrameworkStores<AppDbContext>()
        //    .AddSignInManager<SignInManager<AppUser>>()
        //    .AddDefaultTokenProviders();

        //services.AddAuthentication();
    }
}
