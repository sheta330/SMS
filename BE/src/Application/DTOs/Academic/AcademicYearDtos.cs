using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Academic;

public class AcademicYearDto
{
    public Guid Id { get; set; }
    public string YearName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class CreateAcademicYearRequest
{
    public string YearName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class UpdateAcademicYearRequest
{
    public string YearName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class AcademicYearFilter
{
    public bool? IsCurrent { get; set; }
    public string? Search { get; set; }
}
