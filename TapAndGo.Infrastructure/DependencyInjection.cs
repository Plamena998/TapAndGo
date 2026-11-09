using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TapAndGo.Infrastructure.Persistence;

namespace TapAndGo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TapAndGoDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}