using Homework.Api.Entities;
using Homework.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homework.Api.Features.Users;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/users");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Users
                .Include(u => u.Tenant)
                .AsNoTracking()
                .Select(u => new UserResponseDto(
                    u.Id,
                    u.Email,
                    u.FullName,
                    new TenantSummaryDto(u.Tenant.Id, u.Tenant.Name),
                    u.CreatedAt,
                    u.UpdatedAt
                ))
                .ToListAsync());

        group.MapGet("/{id:guid}", async (AppDbContext db, Guid id) =>
            await db.Users.Include(u => u.Tenant).FirstOrDefaultAsync(x => x.Id == id) is { } u
                ? Results.Ok(new UserResponseDto(
                    u.Id,
                    u.Email,
                    u.FullName,
                    new TenantSummaryDto(u.Tenant.Id, u.Tenant.Name),
                    u.CreatedAt,
                    u.UpdatedAt))
                : Results.NotFound());

        group.MapPost("/", async (AppDbContext db, UserCreateDto dto) =>
        {
            if (await db.Users.AnyAsync(x => x.Email == dto.Email))
                return Results.Conflict("Email already exists");

            var tenant = await db.Tenants.FindAsync(dto.TenantId);
            if (tenant is null) return Results.BadRequest("Invalid TenantId");

            var u = new User
            {
                Email = dto.Email,
                FullName = dto.FullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                TenantId = tenant.Id
            };
            db.Users.Add(u);
            await db.SaveChangesAsync();
            var resp = new UserResponseDto(
                u.Id,
                u.Email,
                u.FullName,
                new TenantSummaryDto(tenant.Id, tenant.Name),
                u.CreatedAt,
                u.UpdatedAt);
            return Results.Created($"/users/{u.Id}", resp);
        });

        group.MapPut("/{id:guid}", async (AppDbContext db, Guid id, UserUpdateDto dto) =>
        {
            var u = await db.Users.FindAsync(id);
            if (u is null) return Results.NotFound();

            if (!string.IsNullOrWhiteSpace(dto.FullName)) u.FullName = dto.FullName;
            if (!string.IsNullOrWhiteSpace(dto.Password))
                u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            if (dto.TenantId is Guid tid)
            {
                if (!await db.Tenants.AnyAsync(t => t.Id == tid)) return Results.BadRequest("Invalid TenantId");
                u.TenantId = tid;
            }
            u.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            var resp = await db.Users.Include(x => x.Tenant).AsNoTracking().Where(x => x.Id == u.Id)
                .Select(x => new UserResponseDto(
                    x.Id,
                    x.Email,
                    x.FullName,
                    new TenantSummaryDto(x.Tenant.Id, x.Tenant.Name),
                    x.CreatedAt,
                    x.UpdatedAt)).FirstAsync();
            return Results.Ok(resp);
        });

        group.MapDelete("/{id:guid}", async (AppDbContext db, Guid id) =>
        {
            var u = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
            if (u is null) return Results.NotFound();
            if (u.DeletedAt is not null) return Results.NoContent();
            u.DeletedAt = DateTime.UtcNow;
            u.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        return routes;
    }
}
