using Homework.Api.Extensions;
using Homework.Api.Features.Home;
using Homework.Api.Features.Tenants;
using Homework.Api.Features.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAppPersistence(builder.Configuration)
    .AddApiServices();

var app = builder.Build();

await app.UseDatabaseMigrationsAndSeedAsync();

app.MapOpenApi();

app.MapHomeEndpoints();
app.MapTenantEndpoints();
app.MapUserEndpoints();

app.Run();
