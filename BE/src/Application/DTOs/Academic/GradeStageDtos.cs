using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Academic;

public class GradeStageDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string StageCode { get; set; } = string.Empty;
    public GradeStage StageType { get; set; }
    public int Order { get; set; }
}

public class CreateGradeStageRequest
{
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string StageCode { get; set; } = string.Empty;
    public GradeStage Stage { get; set; }
    public int Order { get; set; }
}

public class UpdateGradeStageRequest
{
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string StageCode { get; set; } = string.Empty;
    public GradeStage Stage { get; set; }
    public int Order { get; set; }
}
