namespace Homework.Api.Features.Users;

public record UserCreateDto(string Email, string Password, string FullName, Guid TenantId);
public record UserUpdateDto(string? Password, string? FullName, Guid? TenantId);

public record TenantSummaryDto(Guid Id, string Name);
public record UserResponseDto(Guid Id, string Email, string FullName, TenantSummaryDto Tenant, DateTime CreatedAt, DateTime UpdatedAt);
