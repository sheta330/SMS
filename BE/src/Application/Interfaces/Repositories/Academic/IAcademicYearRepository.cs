using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IAcademicYearRepository
{
    Task<AcademicYear?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<AcademicYear?> GetCurrentAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AcademicYear>> ListAsync(AcademicYearFilter? filter = null, CancellationToken ct = default);
    Task<AcademicYear> AddAsync(AcademicYear entity, CancellationToken ct = default);
    Task UpdateAsync(AcademicYear entity, CancellationToken ct = default);
    Task DeleteAsync(AcademicYear entity, CancellationToken ct = default);
    Task<bool> ExistsAsync(string yearName, CancellationToken ct = default);
    Task<bool> IsCurrentExistsAsync(CancellationToken ct = default);
}
