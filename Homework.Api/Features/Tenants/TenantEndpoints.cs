using Homework.Api.Entities;
using Homework.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homework.Api.Features.Tenants;

public static class TenantEndpoints
{
    public static IEndpointRouteBuilder MapTenantEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/tenants");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Tenants
                .Include(t => t.Users)
                .AsNoTracking()
                .Select(t => new TenantResponseDto(
                    t.Id,
                    t.Name,
                    t.CreatedAt,
                    t.UpdatedAt,
                    t.Users.Select(u => new TenantUserItemDto(u.Id, u.Email, u.FullName)).ToList()
                ))
                .ToListAsync());

        group.MapPost("/", async (AppDbContext db, TenantCreateDto dto) =>
        {
            var t = new Tenant { Name = dto.Name };
            db.Tenants.Add(t);
            await db.SaveChangesAsync();
            var resp = new TenantResponseDto(
                t.Id,
                t.Name,
                t.CreatedAt,
                t.UpdatedAt,
                new List<TenantUserItemDto>());
            return Results.Created($"/tenants/{t.Id}", resp);
        });

        group.MapGet("/{id:guid}", async (AppDbContext db, Guid id) =>
            await db.Tenants.Include(x => x.Users).FirstOrDefaultAsync(x => x.Id == id) is { } t
                ? Results.Ok(new TenantResponseDto(
                    t.Id,
                    t.Name,
                    t.CreatedAt,
                    t.UpdatedAt,
                    t.Users.Select(u => new TenantUserItemDto(u.Id, u.Email, u.FullName)).ToList()))
                : Results.NotFound());

        return routes;
    }
}
