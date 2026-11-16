using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IParentRepository
{
    Task<Parent?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Parent?> GetByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<Parent>> ListAsync(Guid tenantId, ParentFilter? filter = null, CancellationToken ct = default);
    Task<Parent> AddAsync(Parent entity, CancellationToken ct = default);
    Task UpdateAsync(Parent entity, CancellationToken ct = default);
    Task DeleteAsync(Parent entity, CancellationToken ct = default);
    Task<bool> ExistsByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default);
}
