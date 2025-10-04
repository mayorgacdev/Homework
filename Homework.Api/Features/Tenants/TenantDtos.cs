namespace Homework.Api.Features.Tenants;

public record TenantCreateDto(string Name);

public record TenantUserItemDto(Guid Id, string Email, string FullName);
public record TenantResponseDto(
    Guid Id,
    string Name,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<TenantUserItemDto> Users);
