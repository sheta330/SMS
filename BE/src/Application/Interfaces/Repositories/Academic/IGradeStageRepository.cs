using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IGradeStageRepository
{
    Task<GradeStage?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<GradeStage>> ListAsync(CancellationToken ct = default);
    Task<GradeStage> AddAsync(GradeStage entity, CancellationToken ct = default);
    Task UpdateAsync(GradeStage entity, CancellationToken ct = default);
    Task DeleteAsync(GradeStage entity, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string stageCode, CancellationToken ct = default);
    Task<bool> ExistsByNameArAsync(string nameAr, CancellationToken ct = default);
}
