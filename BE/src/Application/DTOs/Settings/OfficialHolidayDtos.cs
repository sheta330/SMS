namespace SMS.Application.DTOs.Settings;

public class OfficialHolidayDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid AcademicYearId { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string? TitleEn { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsRecurringAnnually { get; set; }
}

public class CreateOfficialHolidayRequest
{
    public Guid AcademicYearId { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string? TitleEn { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsRecurringAnnually { get; set; }
}