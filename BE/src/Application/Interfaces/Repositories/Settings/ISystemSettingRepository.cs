using SMS.Domain.Entities.Settings;

namespace SMS.Application.Interfaces.Repositories.Settings;

public interface ISystemSettingRepository
{
    Task<SystemSetting?> GetByTenantIdAsync(Guid tenantId, CancellationToken ct = default);
    Task<SystemSetting> AddAsync(SystemSetting entity, CancellationToken ct = default);
    Task UpdateAsync(SystemSetting entity, CancellationToken ct = default);
}