using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IGradeLevelRepository
{
    Task<GradeLevel?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<GradeLevel>> ListAsync(GradeLevelFilter? filter = null, CancellationToken ct = default);
    Task<GradeLevel> AddAsync(GradeLevel entity, CancellationToken ct = default);
    Task UpdateAsync(GradeLevel entity, CancellationToken ct = default);
    Task DeleteAsync(GradeLevel entity, CancellationToken ct = default);
    Task<bool> ExistsByLevelNumberAsync(Guid gradeStageId, int levelNumber, CancellationToken ct = default);
    Task<IReadOnlyList<GradeLevel>> GetByStageAsync(Guid gradeStageId, CancellationToken ct = default);
}
