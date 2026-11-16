using SMS.Domain.Enums;
using SMS.Domain.Interfaces;

namespace SMS.Domain.Entities.Academic;

public class AdmissionApplication : IAuditable, ISoftDeletable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string StudentFirstNameAr { get; set; } = string.Empty;
    public string StudentLastNameAr { get; set; } = string.Empty;
    public string StudentFirstNameEn { get; set; } = string.Empty;
    public string StudentLastNameEn { get; set; } = string.Empty;
    public DateTime? StudentDateOfBirth { get; set; }
    public Gender? StudentGender { get; set; }
    public string StudentNationalId { get; set; } = string.Empty;
    public Guid GradeLevelId { get; set; } // Applying for
    public Guid AcademicYearId { get; set; } // Applying for
    public string ParentFirstNameAr { get; set; } = string.Empty;
    public string ParentLastNameAr { get; set; } = string.Empty;
    public string ParentPhoneNumber { get; set; } = string.Empty;
    public string ParentEmail { get; set; } = string.Empty;
    public AdmissionStatus Status { get; set; } = AdmissionStatus.Pending;
    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

