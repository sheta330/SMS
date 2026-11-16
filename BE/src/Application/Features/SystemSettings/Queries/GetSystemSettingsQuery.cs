using MediatR;
using SMS.Application.DTOs.Settings;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services;
using SMS.Domain.Entities.Settings;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace SMS.Application.Features.SystemSettings.Queries;

public record GetSystemSettingsQuery() : IRequest<SystemSettingsDto>;

public class GetSystemSettingsQueryHandler : IRequestHandler<GetSystemSettingsQuery, SystemSettingsDto>
{
    private readonly ISystemSettingRepository _repo;
    private readonly ITenantContext _tenantContext;
    private readonly IDistributedCache _cache;

    public GetSystemSettingsQueryHandler(ISystemSettingRepository repo, ITenantContext tenantContext, IDistributedCache cache)
    {
        _repo = repo;
        _tenantContext = tenantContext;
        _cache = cache;
    }

    public async Task<SystemSettingsDto> Handle(GetSystemSettingsQuery request, CancellationToken ct)
    {
        var tenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("Tenant context is required.");
        var cacheKey = $"sms:tenant:{tenantId}:system-settings";
        var cached = await _cache.GetStringAsync(cacheKey, ct);
        if (!string.IsNullOrWhiteSpace(cached))
        {
            var dto = JsonSerializer.Deserialize<SystemSettingsDto>(cached);
            if (dto != null) return dto;
        }

        var entity = await _repo.GetByTenantIdAsync(tenantId, ct);
        if (entity == null)
        {
            entity = new SystemSetting { TenantId = tenantId };
            entity = await _repo.AddAsync(entity, ct);
        }

        var result = Map(entity);
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
        }, ct);
        return result;
    }

    private static SystemSettingsDto Map(SystemSetting e) => new()
    {
        Id = e.Id,
        TenantId = e.TenantId,
        InstitutionNameAr = e.InstitutionNameAr,
        InstitutionNameEn = e.InstitutionNameEn,
        LogoUrl = e.LogoUrl,
        OfficialEmail = e.OfficialEmail,
        PhoneNumber = e.PhoneNumber,
        Address = e.Address,
        TaxRegistrationNumber = e.TaxRegistrationNumber,
        ActiveAcademicYearId = e.ActiveAcademicYearId,
        ActiveSemesterId = e.ActiveSemesterId,
        DefaultLanguage = e.DefaultLanguage,
        TimeZoneId = e.TimeZoneId,
        WeekendDays = e.WeekendDays,
        CurrencyCode = e.CurrencyCode,
        TaxPercentage = e.TaxPercentage,
        EnableOnlinePayments = e.EnableOnlinePayments,
        EnableSmsNotifications = e.EnableSmsNotifications,
        EnableEmailNotifications = e.EnableEmailNotifications,
        MinPasswordLength = e.MinPasswordLength,
        AutoBackupEnabled = e.AutoBackupEnabled,
        ExtendedPreferencesJson = e.ExtendedPreferencesJson
    };
}