using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IStudentDocumentRepository
{
    Task<StudentDocument?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<StudentDocument>> ListByStudentAsync(Guid studentId, Guid tenantId, CancellationToken ct = default);
    Task<StudentDocument> AddAsync(StudentDocument entity, CancellationToken ct = default);
    Task DeleteAsync(StudentDocument entity, CancellationToken ct = default);
}
