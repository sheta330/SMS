using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Academic;

public class StudentDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;
    public string FirstNameEn { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public string FullNameAr => $"{FirstNameAr} {LastNameAr}";
    public string FullNameEn => $"{FirstNameEn} {LastNameEn}";
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public Guid? ClassSectionId { get; set; }
    public string? ClassSectionName { get; set; }
    public Guid? AcademicYearId { get; set; }
    public string? AcademicYearName { get; set; }
    public StudentStatus Status { get; set; }
    public DateTime EnrollmentDate { get; set; }
}

public class CreateStudentRequest
{
    public string NationalId { get; set; } = string.Empty;
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;
    public string FirstNameEn { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public Guid? ClassSectionId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public StudentStatus Status { get; set; } = StudentStatus.Active;
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
}

public class UpdateStudentRequest
{
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;
    public string FirstNameEn { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public Guid? ClassSectionId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public StudentStatus Status { get; set; }
}

public class StudentFilter
{
    public Guid? ClassSectionId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public StudentStatus? Status { get; set; }
    public Gender? Gender { get; set; }
    public string? Search { get; set; }
}
