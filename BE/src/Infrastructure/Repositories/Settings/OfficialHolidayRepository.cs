using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Domain.Entities.Settings;
using SMS.Infrastructure.Persistence;

namespace SMS.Infrastructure.Repositories.Settings;

public class OfficialHolidayRepository : IOfficialHolidayRepository
{
    private readonly AppDbContext _context;
    public OfficialHolidayRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<OfficialHoliday>> ListByAcademicYearAsync(Guid tenantId, Guid academicYearId, CancellationToken ct = default)
        => (await _context.OfficialHolidays
            .Where(x => x.TenantId == tenantId && x.AcademicYearId == academicYearId)
            .OrderBy(x => x.StartDate)
            .ToListAsync(ct)).AsReadOnly();

    public async Task<OfficialHoliday?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
        => await _context.OfficialHolidays.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, ct);

    public async Task<OfficialHoliday> AddAsync(OfficialHoliday entity, CancellationToken ct = default)
    {
        _context.OfficialHolidays.Add(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task DeleteAsync(OfficialHoliday entity, CancellationToken ct = default)
    {
        _context.OfficialHolidays.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public Task<bool> HasOverlappingRangeAsync(Guid tenantId, Guid academicYearId, DateOnly startDate, DateOnly endDate, Guid? excludeId = null, CancellationToken ct = default)
        => _context.OfficialHolidays.AnyAsync(x =>
            x.TenantId == tenantId &&
            x.AcademicYearId == academicYearId &&
            (excludeId == null || x.Id != excludeId.Value) &&
            x.StartDate <= endDate && x.EndDate >= startDate, ct);
}