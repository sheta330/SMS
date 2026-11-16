using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Student?> GetByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<Student>> ListAsync(Guid tenantId, StudentFilter? filter = null, CancellationToken ct = default);
    Task<Student> AddAsync(Student entity, CancellationToken ct = default);
    Task UpdateAsync(Student entity, CancellationToken ct = default);
    Task DeleteAsync(Student entity, CancellationToken ct = default);
    Task<bool> ExistsByNationalIdAsync(string nationalId, Guid tenantId, CancellationToken ct = default);
}
