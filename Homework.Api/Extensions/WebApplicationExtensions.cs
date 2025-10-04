using Homework.Api.Persistence;

namespace Homework.Api.Extensions;

public static class WebApplicationExtensions
{
    public static async Task UseDatabaseMigrationsAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await Seed.ApplyAsync(db);
    }
}
