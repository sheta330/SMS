using SMS.Domain.Interfaces;

namespace SMS.Domain.Entities.Settings;

public class SystemSetting : IAuditable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }

    // Organization Info
    public string InstitutionNameAr { get; set; } = string.Empty;
    public string? InstitutionNameEn { get; set; }
    public string? LogoUrl { get; set; }
    public string? OfficialEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? TaxRegistrationNumber { get; set; }

    // Academic & Localization Defaults
    public Guid? ActiveAcademicYearId { get; set; }
    public Guid? ActiveSemesterId { get; set; }
    public string DefaultLanguage { get; set; } = "ar";
    public string TimeZoneId { get; set; } = "Africa/Cairo";
    public string WeekendDays { get; set; } = "[\"Friday\",\"Saturday\"]";

    // Financial Settings
    public string CurrencyCode { get; set; } = "EGP";
    public decimal TaxPercentage { get; set; } = 0m;
    public bool EnableOnlinePayments { get; set; } = false;

    // Notification & Security Flags
    public bool EnableSmsNotifications { get; set; } = false;
    public bool EnableEmailNotifications { get; set; } = true;
    public int MinPasswordLength { get; set; } = 8;
    public bool AutoBackupEnabled { get; set; } = true;

    // Extensible Metadata
    public string ExtendedPreferencesJson { get; set; } = "{}";

    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
}