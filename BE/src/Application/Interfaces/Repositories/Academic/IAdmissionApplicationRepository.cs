using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface IAdmissionApplicationRepository
{
    Task<AdmissionApplication?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<AdmissionApplication>> ListAsync(Guid tenantId, AdmissionApplicationFilter? filter = null, CancellationToken ct = default);
    Task<AdmissionApplication> AddAsync(AdmissionApplication entity, CancellationToken ct = default);
    Task UpdateAsync(AdmissionApplication entity, CancellationToken ct = default);
    Task DeleteAsync(AdmissionApplication entity, CancellationToken ct = default);
    Task<bool> ExistsByStudentNationalIdAsync(string studentNationalId, Guid tenantId, CancellationToken ct = default);
}
