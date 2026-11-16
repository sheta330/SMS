namespace SMS.Application.Interfaces.Services;

public interface ITenantContext
{
    Guid? TenantId { get; }
    string? Role { get; }
    void Set(Guid tenantId, string role);
}

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    Guid? TenantId { get; }
    string? Role { get; }
}
