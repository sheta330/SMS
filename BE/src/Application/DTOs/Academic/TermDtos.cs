using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Academic;

public class TermDto
{
    public Guid Id { get; set; }
    public Guid AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public TermType TermType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class CreateTermRequest
{
    public Guid AcademicYearId { get; set; }
    public string Name { get; set; } = string.Empty;
    public TermType TermType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class UpdateTermRequest
{
    public string Name { get; set; } = string.Empty;
    public TermType TermType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class TermFilter
{
    public Guid? AcademicYearId { get; set; }
    public TermType? TermType { get; set; }
    public bool? IsCurrent { get; set; }
    public string? Search { get; set; }
}
