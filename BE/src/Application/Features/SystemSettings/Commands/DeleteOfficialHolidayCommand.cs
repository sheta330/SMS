using MediatR;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services;

namespace SMS.Application.Features.SystemSettings.Commands;

public record DeleteOfficialHolidayCommand(Guid Id) : IRequest;

public class DeleteOfficialHolidayCommandHandler : IRequestHandler<DeleteOfficialHolidayCommand>
{
    private readonly IOfficialHolidayRepository _repo;
    private readonly ITenantContext _tenantContext;

    public DeleteOfficialHolidayCommandHandler(IOfficialHolidayRepository repo, ITenantContext tenantContext)
    {
        _repo = repo;
        _tenantContext = tenantContext;
    }

    public async Task Handle(DeleteOfficialHolidayCommand request, CancellationToken ct)
    {
        var tenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("Tenant context is required.");
        var entity = await _repo.GetByIdAsync(request.Id, tenantId, ct);
        if (entity == null) throw new InvalidOperationException("Holiday not found.");
        await _repo.DeleteAsync(entity, ct);
    }
}