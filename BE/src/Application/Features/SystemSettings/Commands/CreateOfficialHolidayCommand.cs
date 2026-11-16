using FluentValidation;
using MediatR;
using SMS.Application.DTOs.Settings;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services;
using SMS.Domain.Entities.Settings;

namespace SMS.Application.Features.SystemSettings.Commands;

public record CreateOfficialHolidayCommand(CreateOfficialHolidayRequest Request) : IRequest<OfficialHolidayDto>;

public class CreateOfficialHolidayValidator : AbstractValidator<CreateOfficialHolidayCommand>
{
    public CreateOfficialHolidayValidator()
    {
        RuleFor(x => x.Request.TitleAr).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Request.TitleEn).MaximumLength(150);
        RuleFor(x => x.Request.EndDate).GreaterThanOrEqualTo(x => x.Request.StartDate)
            .WithMessage("End date must be on or after start date.");
    }
}

public class CreateOfficialHolidayCommandHandler : IRequestHandler<CreateOfficialHolidayCommand, OfficialHolidayDto>
{
    private readonly IOfficialHolidayRepository _repo;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateOfficialHolidayCommand> _validator;

    public CreateOfficialHolidayCommandHandler(
        IOfficialHolidayRepository repo,
        ITenantContext tenantContext,
        IValidator<CreateOfficialHolidayCommand> validator)
    {
        _repo = repo;
        _tenantContext = tenantContext;
        _validator = validator;
    }

    public async Task<OfficialHolidayDto> Handle(CreateOfficialHolidayCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var tenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("Tenant context is required.");

        var r = request.Request;
        var overlaps = await _repo.HasOverlappingRangeAsync(tenantId, r.AcademicYearId, r.StartDate, r.EndDate, null, ct);
        if (overlaps)
            throw new InvalidOperationException("Holiday range overlaps an existing holiday for this academic year.");

        var entity = new OfficialHoliday
        {
            TenantId = tenantId,
            AcademicYearId = r.AcademicYearId,
            TitleAr = r.TitleAr,
            TitleEn = r.TitleEn,
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            IsRecurringAnnually = r.IsRecurringAnnually
        };

        var created = await _repo.AddAsync(entity, ct);

        return new OfficialHolidayDto
        {
            Id = created.Id,
            TenantId = created.TenantId,
            AcademicYearId = created.AcademicYearId,
            TitleAr = created.TitleAr,
            TitleEn = created.TitleEn,
            StartDate = created.StartDate,
            EndDate = created.EndDate,
            IsRecurringAnnually = created.IsRecurringAnnually
        };
    }
}