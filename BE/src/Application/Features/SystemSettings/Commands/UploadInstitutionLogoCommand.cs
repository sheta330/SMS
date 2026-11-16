using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SMS.Application.DTOs.Settings;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services;
using System.Text.Json;

namespace SMS.Application.Features.SystemSettings.Commands;

public record UploadInstitutionLogoCommand(Stream FileStream, string FileName, string ContentType, long FileSize) : IRequest<SystemSettingsDto>;

public class UploadInstitutionLogoCommandHandler : IRequestHandler<UploadInstitutionLogoCommand, SystemSettingsDto>
{
    private readonly ISystemSettingRepository _repo;
    private readonly ITenantContext _tenantContext;
    private readonly IFileStorageService _fileStorage;
    private readonly IDistributedCache _cache;

    public UploadInstitutionLogoCommandHandler(
        ISystemSettingRepository repo,
        ITenantContext tenantContext,
        IFileStorageService fileStorage,
        IDistributedCache cache)
    {
        _repo = repo;
        _tenantContext = tenantContext;
        _fileStorage = fileStorage;
        _cache = cache;
    }

    public async Task<SystemSettingsDto> Handle(UploadInstitutionLogoCommand request, CancellationToken ct)
    {
        var tenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("Tenant context is required.");

        var allowed = new[] { "image/png", "image/jpeg", "image/jpg", "image/webp" };
        if (!allowed.Contains(request.ContentType?.ToLowerInvariant()))
            throw new InvalidOperationException("Unsupported file type. Only PNG, JPG, and WEBP are allowed.");

        if (request.FileSize > 2 * 1024 * 1024)
            throw new InvalidOperationException("File size must not exceed 2MB.");

        var url = await _fileStorage.SaveAsync(request.FileStream, request.FileName, request.ContentType!, ct);

        var entity = await _repo.GetByTenantIdAsync(tenantId, ct);
        var isNew = entity == null;
        if (isNew)
        {
            entity = new SMS.Domain.Entities.Settings.SystemSetting { TenantId = tenantId };
        }
        entity!.LogoUrl = url;

        if (isNew)
            entity = await _repo.AddAsync(entity, ct);
        else
            await _repo.UpdateAsync(entity, ct);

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