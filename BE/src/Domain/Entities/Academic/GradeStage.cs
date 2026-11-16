using GradeStageEnum = SMS.Domain.Enums.GradeStage;
using SMS.Domain.Interfaces;

namespace SMS.Domain.Entities.Academic;

public class GradeStage : IAuditable, ISoftDeletable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NameAr { get; set; } = string.Empty; // المرحلة الابتدائية
    public string NameEn { get; set; } = string.Empty; // Primary
    public string StageCode { get; set; } = string.Empty; // PRIMARY
    public GradeStageEnum StageType { get; set; } = GradeStageEnum.Primary;
    public int Order { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

