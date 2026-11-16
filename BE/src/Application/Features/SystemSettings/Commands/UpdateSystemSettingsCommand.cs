using FluentValidation;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SMS.Application.DTOs.Settings;
using SMS.Application.Interfaces.Repositories.Academic;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services;
using SMS.Domain.Entities.Settings;
using System.Text.Json;

namespace SMS.Application.Features.SystemSettings.Commands;

public record UpdateSystemSettingsCommand(UpdateSystemSettingsRequest Request) : IRequest<SystemSettingsDto>;

public class UpdateSystemSettingsValidator : AbstractValidator<UpdateSystemSettingsCommand>
{
    public UpdateSystemSettingsValidator()
    {
        RuleFor(x => x.Request.InstitutionNameAr)
            .NotEmpty().WithMessage("Institution name (Arabic) is required.")
            .MaximumLength(200);
        RuleFor(x => x.Request.InstitutionNameEn).MaximumLength(200);
        RuleFor(x => x.Request.OfficialEmail).MaximumLength(150);
        RuleFor(x => x.Request.PhoneNumber).MaximumLength(30);
        RuleFor(x => x.Request.Address).MaximumLength(500);
        RuleFor(x => x.Request.TaxRegistrationNumber).MaximumLength(50);
        RuleFor(x => x.Request.DefaultLanguage).Must(v => v == "ar" || v == "en").WithMessage("Default language must be 'ar' or 'en'.");
        RuleFor(x => x.Request.TimeZoneId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.CurrencyCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Request.TaxPercentage).InclusiveBetween(0, 100);
        RuleFor(x => x.Request.MinPasswordLength).InclusiveBetween(4, 32);
    }
}

public class UpdateSystemSettingsCommandHandler : IRequestHandler<UpdateSystemSettingsCommand, SystemSettingsDto>
{
    private readonly ISystemSettingRepository _repo;
    private readonly ITenantContext _tenantContext;
    private readonly IAcademicYearRepository _academicYearRepo;
    private readonly ITermRepository _termRepo;
    private readonly IDistributedCache _cache;
    private readonly IValidator<UpdateSystemSettingsCommand> _validator;

    public UpdateSystemSettingsCommandHandler(
        ISystemSettingRepository repo,
        ITenantContext tenantContext,
        IAcademicYearRepository academicYearRepo,
        ITermRepository termRepo,
        IDistributedCache cache,
        IValidator<UpdateSystemSettingsCommand> validator)
    {
        _repo = repo;
        _tenantContext = tenantContext;
        _academicYearRepo = academicYearRepo;
        _termRepo = termRepo;
        _cache = cache;
        _validator = validator;
    }

    public async Task<SystemSettingsDto> Handle(UpdateSystemSettingsCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var tenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("Tenant context is required.");

        if (request.Request.ActiveAcademicYearId.HasValue)
        {
            var ay = await _academicYearRepo.GetByIdAsync(request.Request.ActiveAcademicYearId.Value, ct);
            if (ay == null) throw new InvalidOperationException("Active academic year not found.");
        }
        if (request.Request.ActiveSemesterId.HasValue)
        {
            var term = await _termRepo.GetByIdAsync(request.Request.ActiveSemesterId.Value, ct);
            if (term == null) throw new InvalidOperationException("Active semester not found.");
            if (request.Request.ActiveAcademicYearId.HasValue && term.AcademicYearId != request.Request.ActiveAcademicYearId.Value)
                throw new InvalidOperationException("Active semester does not belong to the selected academic year.");
        }

        var entity = await _repo.GetByTenantIdAsync(tenantId, ct);
        var isNew = entity == null;
        if (isNew)
        {
            entity = new SystemSetting { TenantId = tenantId };
        }

        var r = request.Request;
        entity!.InstitutionNameAr = r.InstitutionNameAr;
        entity.InstitutionNameEn = r.InstitutionNameEn;
        entity.OfficialEmail = r.OfficialEmail;
        entity.PhoneNumber = r.PhoneNumber;
        entity.Address = r.Address;
        entity.TaxRegistrationNumber = r.TaxRegistrationNumber;
        entity.ActiveAcademicYearId = r.ActiveAcademicYearId;
        entity.ActiveSemesterId = r.ActiveSemesterId;
        entity.DefaultLanguage = r.DefaultLanguage;
        entity.TimeZoneId = r.TimeZoneId;
        entity.WeekendDays = r.WeekendDays;
        entity.CurrencyCode = r.CurrencyCode;
        entity.TaxPercentage = r.TaxPercentage;
        entity.EnableOnlinePayments = r.EnableOnlinePayments;
        entity.EnableSmsNotifications = r.EnableSmsNotifications;
        entity.EnableEmailNotifications = r.EnableEmailNotifications;
        entity.MinPasswordLength = r.MinPasswordLength;
        entity.AutoBackupEnabled = r.AutoBackupEnabled;
        if (!string.IsNullOrWhiteSpace(r.ExtendedPreferencesJson))
            entity.ExtendedPreferencesJson = r.ExtendedPreferencesJson;

        if (isNew)
        {
            entity = await _repo.AddAsync(entity, ct);
        }
        else
        {
            await _repo.UpdateAsync(entity, ct);
        }

        var cacheKey = $"sms:tenant:{tenantId}:system-settings";
        await _cache.RemoveAsync(cacheKey, ct);

        return new SystemSettingsDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            InstitutionNameAr = entity.InstitutionNameAr,
            InstitutionNameEn = entity.InstitutionNameEn,
            LogoUrl = entity.LogoUrl,
            OfficialEmail = entity.OfficialEmail,
            PhoneNumber = entity.PhoneNumber,
            Address = entity.Address,
            TaxRegistrationNumber = entity.TaxRegistrationNumber,
            ActiveAcademicYearId = entity.ActiveAcademicYearId,
            ActiveSemesterId = entity.ActiveSemesterId,
            DefaultLanguage = entity.DefaultLanguage,
            TimeZoneId = entity.TimeZoneId,
            WeekendDays = entity.WeekendDays,
            CurrencyCode = entity.CurrencyCode,
            TaxPercentage = entity.TaxPercentage,
            EnableOnlinePayments = entity.EnableOnlinePayments,
            EnableSmsNotifications = entity.EnableSmsNotifications,
            EnableEmailNotifications = entity.EnableEmailNotifications,
            MinPasswordLength = entity.MinPasswordLength,
            AutoBackupEnabled = entity.AutoBackupEnabled,
            ExtendedPreferencesJson = entity.ExtendedPreferencesJson
        };
    }
}