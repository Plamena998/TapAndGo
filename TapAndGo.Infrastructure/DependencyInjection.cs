using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TapAndGo.Application.Common.Interfaces;
using TapAndGo.Infrastructure.Email;
using TapAndGo.Infrastructure.Identity;
using TapAndGo.Infrastructure.Persistence;

namespace TapAndGo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TapAndGoDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddDataProtection();
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // pass
            options.Password.RequiredLength = 10;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;

            // lock
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.AllowedForNewUsers = true;

            // user
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<TapAndGoDbContext>()
        .AddDefaultTokenProviders();

        services.AddScoped<IEmailSender, LoggingEmailSender>();
        services.AddScoped<IIdentityService, IdentityService>();

        return services;
    }
}