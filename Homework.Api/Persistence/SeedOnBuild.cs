using Homework.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Homework.Api.Persistence;

public static class Seed
{
    public static async Task ApplyAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Tenants.AnyAsync())
        {
            var vb = new Tenant { Name = "VulcanoByte" };
            db.Tenants.Add(vb);

            var admin = new User
            {
                Email = "admin@vulcanobyte.com",
                FullName = "Admin VB",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin1234!"),
                Tenant = vb
            };
            db.Users.Add(admin);

            await db.SaveChangesAsync();
        }
    }
}