namespace SMS.Application.DTOs.Academic;

public class ClassSectionDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid GradeLevelId { get; set; }
    public string GradeLevelNameAr { get; set; } = string.Empty;
    public string GradeLevelNameEn { get; set; } = string.Empty;
    public Guid AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
}

public class CreateClassSectionRequest
{
    public Guid GradeLevelId { get; set; }
    public Guid AcademicYearId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateClassSectionRequest
{
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ClassSectionFilter
{
    public Guid? GradeLevelId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public bool? IsActive { get; set; }
    public string? Search { get; set; }
}
