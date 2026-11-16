using SMS.Domain.Interfaces;

namespace SMS.Domain.Entities.Academic;

public class ClassSection : IAuditable, ISoftDeletable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid GradeLevelId { get; set; }
    public Guid AcademicYearId { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "1-A", "الثاني أ"
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

