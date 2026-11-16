using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Domain.Entities.Settings;
using SMS.Infrastructure.Persistence;

namespace SMS.Infrastructure.Repositories.Settings;

public class SystemSettingRepository : ISystemSettingRepository
{
    private readonly AppDbContext _context;
    public SystemSettingRepository(AppDbContext context) => _context = context;

    public async Task<SystemSetting?> GetByTenantIdAsync(Guid tenantId, CancellationToken ct = default)
        => await _context.SystemSettings.FirstOrDefaultAsync(x => x.TenantId == tenantId, ct);

    public async Task<SystemSetting> AddAsync(SystemSetting entity, CancellationToken ct = default)
    {
        _context.SystemSettings.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(SystemSetting entity, CancellationToken ct = default)
    {
        _context.SystemSettings.Update(entity);
        await _context.SaveChangesAsync(ct);
    }
}