using Microsoft.AspNetCore.Routing;
namespace Homework.Api.Features.Home;

public static class HomeEndpoints
{
    public static IEndpointRouteBuilder MapHomeEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", () => Results.Ok(new { ok = true, name = "MultiTenantApi" }));
        return routes;
    }
}
