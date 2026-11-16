using MediatR;
using SMS.Application.DTOs.Settings;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services;

namespace SMS.Application.Features.SystemSettings.Queries;

public record GetOfficialHolidaysQuery(Guid AcademicYearId) : IRequest<IReadOnlyList<OfficialHolidayDto>>;

public class GetOfficialHolidaysQueryHandler : IRequestHandler<GetOfficialHolidaysQuery, IReadOnlyList<OfficialHolidayDto>>
{
    private readonly IOfficialHolidayRepository _repo;
    private readonly ITenantContext _tenantContext;

    public GetOfficialHolidaysQueryHandler(IOfficialHolidayRepository repo, ITenantContext tenantContext)
    {
        _repo = repo;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<OfficialHolidayDto>> Handle(GetOfficialHolidaysQuery request, CancellationToken ct)
    {
        var tenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("Tenant context is required.");
        var entities = await _repo.ListByAcademicYearAsync(tenantId, request.AcademicYearId, ct);
        return entities.Select(e => new OfficialHolidayDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            AcademicYearId = e.AcademicYearId,
            TitleAr = e.TitleAr,
            TitleEn = e.TitleEn,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            IsRecurringAnnually = e.IsRecurringAnnually
        }).ToList().AsReadOnly();
    }
}