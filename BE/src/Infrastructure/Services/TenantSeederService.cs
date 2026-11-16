using Microsoft.Extensions.Logging;
using SMS.Application.Interfaces.Services.Auth;

namespace SMS.Infrastructure.Services;

public class TenantSeederService : ITenantSeederService
{
    private readonly ILogger<TenantSeederService> _logger;

    public TenantSeederService(ILogger<TenantSeederService> logger)
    {
        _logger = logger;
    }

    public async Task SeedDefaultPermissionsAsync(Guid tenantId, CancellationToken ct = default)
    {
        // Seed default modules, pages, and Admin role privileges for the new tenant.
        // This is the enum-driven, insert-only seeding pattern adapted from NearLearn.
        // Modules/Pages/Privileges domain entities will be added in a subsequent module;
        // this service is structured to accept them once available.

        _logger.LogInformation("Seeding default permissions for tenant {TenantId}.", tenantId);

        // Default system module/page/privilege codes that every tenant gets:
        //   Module: SYSTEM
        //   Pages: DASHBOARD_VIEW, USERS, ROLES, TENANTS
        //   Privileges: VIEW, CREATE, EDIT, DELETE, EXPORT
        // When the Sec* entities exist, insert missing rows per tenant with explicit tenantId.
        // New tenants receive zero RolePagePrivilege grants by default; the Admin role
        // grants are managed separately via the admin CRUD flow.

        await Task.CompletedTask;
    }
}
