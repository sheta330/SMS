using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Academic;

public class AdmissionApplicationDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string StudentFirstNameAr { get; set; } = string.Empty;
    public string StudentLastNameAr { get; set; } = string.Empty;
    public string StudentFirstNameEn { get; set; } = string.Empty;
    public string StudentLastNameEn { get; set; } = string.Empty;
    public DateTime? StudentDateOfBirth { get; set; }
    public Gender? StudentGender { get; set; }
    public string StudentNationalId { get; set; } = string.Empty;
    public Guid GradeLevelId { get; set; }
    public string GradeLevelNameAr { get; set; } = string.Empty;
    public Guid AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public string ParentFirstNameAr { get; set; } = string.Empty;
    public string ParentLastNameAr { get; set; } = string.Empty;
    public string ParentPhoneNumber { get; set; } = string.Empty;
    public string ParentEmail { get; set; } = string.Empty;
    public AdmissionStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string? Notes { get; set; }
}

public class CreateAdmissionApplicationRequest
{
    public string StudentFirstNameAr { get; set; } = string.Empty;
    public string StudentLastNameAr { get; set; } = string.Empty;
    public string StudentFirstNameEn { get; set; } = string.Empty;
    public string StudentLastNameEn { get; set; } = string.Empty;
    public DateTime? StudentDateOfBirth { get; set; }
    public Gender? StudentGender { get; set; }
    public string StudentNationalId { get; set; } = string.Empty;
    public Guid GradeLevelId { get; set; }
    public Guid AcademicYearId { get; set; }
    public string ParentFirstNameAr { get; set; } = string.Empty;
    public string ParentLastNameAr { get; set; } = string.Empty;
    public string ParentPhoneNumber { get; set; } = string.Empty;
    public string ParentEmail { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class UpdateAdmissionApplicationRequest
{
    public AdmissionStatus Status { get; set; }
    public string? Notes { get; set; }
}

public class AdmissionApplicationFilter
{
    public AdmissionStatus? Status { get; set; }
    public Guid? GradeLevelId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public string? Search { get; set; }
}
