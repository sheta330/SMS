using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IClassSectionRepository
{
    Task<ClassSection?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<ClassSection>> ListAsync(Guid tenantId, ClassSectionFilter? filter = null, CancellationToken ct = default);
    Task<ClassSection> AddAsync(ClassSection entity, CancellationToken ct = default);
    Task UpdateAsync(ClassSection entity, CancellationToken ct = default);
    Task DeleteAsync(ClassSection entity, CancellationToken ct = default);
    Task<bool> ExistsByNameAndYearAsync(Guid tenantId, string name, Guid gradeLevelId, Guid academicYearId, CancellationToken ct = default);
}
