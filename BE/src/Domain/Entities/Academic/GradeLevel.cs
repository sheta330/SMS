using SMS.Domain.Interfaces;

namespace SMS.Domain.Entities.Academic;

public class GradeLevel : IAuditable, ISoftDeletable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid GradeStageId { get; set; }
    public string NameAr { get; set; } = string.Empty; // الصف الأول الابتدائي
    public string NameEn { get; set; } = string.Empty; // Grade 1
    public int LevelNumber { get; set; } // 1-12
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

