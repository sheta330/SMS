namespace SMS.Application.DTOs.Academic;

public class GradeLevelDto
{
    public Guid Id { get; set; }
    public Guid GradeStageId { get; set; }
    public string GradeStageNameAr { get; set; } = string.Empty;
    public string GradeStageNameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int LevelNumber { get; set; }
}

public class CreateGradeLevelRequest
{
    public Guid GradeStageId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int LevelNumber { get; set; }
}

public class UpdateGradeLevelRequest
{
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int LevelNumber { get; set; }
}

public class GradeLevelFilter
{
    public Guid? GradeStageId { get; set; }
    public string? Search { get; set; }
}
