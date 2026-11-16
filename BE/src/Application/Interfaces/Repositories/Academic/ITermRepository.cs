using SMS.Application.DTOs.Academic;
using SMS.Domain.Entities.Academic;

namespace SMS.Application.Interfaces.Repositories.Academic;

public interface ITermRepository
{
    Task<Term?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Term>> ListAsync(TermFilter? filter = null, CancellationToken ct = default);
    Task<Term> AddAsync(Term entity, CancellationToken ct = default);
    Task UpdateAsync(Term entity, CancellationToken ct = default);
    Task DeleteAsync(Term entity, CancellationToken ct = default);
    Task<bool> IsCurrentExistsForYearAsync(Guid academicYearId, CancellationToken ct = default);
}
