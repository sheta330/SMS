using SMS.Domain.Entities.Settings;

namespace SMS.Application.Interfaces.Repositories.Settings;

public interface IOfficialHolidayRepository
{
    Task<IReadOnlyList<OfficialHoliday>> ListByAcademicYearAsync(Guid tenantId, Guid academicYearId, CancellationToken ct = default);
    Task<OfficialHoliday?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<OfficialHoliday> AddAsync(OfficialHoliday entity, CancellationToken ct = default);
    Task DeleteAsync(OfficialHoliday entity, CancellationToken ct = default);
    Task<bool> HasOverlappingRangeAsync(Guid tenantId, Guid academicYearId, DateOnly startDate, DateOnly endDate, Guid? excludeId = null, CancellationToken ct = default);
}