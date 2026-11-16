using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IParentStudentLinkRepository
{
    Task<ParentStudentLink?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<ParentStudentLink>> ListByParentAsync(Guid parentId, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<ParentStudentLink>> ListByStudentAsync(Guid studentId, Guid tenantId, CancellationToken ct = default);
    Task<ParentStudentLink> AddAsync(ParentStudentLink entity, CancellationToken ct = default);
    Task DeleteAsync(ParentStudentLink entity, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid parentId, Guid studentId, Guid tenantId, CancellationToken ct = default);
}
