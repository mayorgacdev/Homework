using Homework.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homework.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppPersistence(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Default")!;
        services.AddDbContext<AppDbContext>(opt =>
        {
            if (connectionString.Contains("Host="))
                opt.UseNpgsql(connectionString);
            else
                opt.UseSqlite(connectionString);
        });
        return services;
    }

    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddOpenApi();
        return services;
    }
}
