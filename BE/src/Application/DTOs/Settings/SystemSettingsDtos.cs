namespace SMS.Application.DTOs.Settings;

public class SystemSettingsDto
{
    public Guid Id { get; set; }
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
    public decimal TaxPercentage { get; set; }
    public bool EnableOnlinePayments { get; set; }

    // Notification & Security Flags
    public bool EnableSmsNotifications { get; set; }
    public bool EnableEmailNotifications { get; set; } = true;
    public int MinPasswordLength { get; set; } = 8;
    public bool AutoBackupEnabled { get; set; } = true;

    // Extensible Metadata
    public string ExtendedPreferencesJson { get; set; } = "{}";
}

public class UpdateSystemSettingsRequest
{
    // Organization Info
    public string InstitutionNameAr { get; set; } = string.Empty;
    public string? InstitutionNameEn { get; set; }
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
    public decimal TaxPercentage { get; set; }
    public bool EnableOnlinePayments { get; set; }

    // Notification & Security Flags
    public bool EnableSmsNotifications { get; set; }
    public bool EnableEmailNotifications { get; set; } = true;
    public int MinPasswordLength { get; set; } = 8;
    public bool AutoBackupEnabled { get; set; } = true;

    // Extensible Metadata
    public string? ExtendedPreferencesJson { get; set; }
}