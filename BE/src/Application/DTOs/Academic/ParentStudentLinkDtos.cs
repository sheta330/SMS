namespace SMS.Application.DTOs.Academic;

public class ParentStudentLinkDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ParentId { get; set; }
    public string ParentName { get; set; } = string.Empty;
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}

public class CreateParentStudentLinkRequest
{
    public Guid ParentId { get; set; }
    public Guid StudentId { get; set; }
    public bool IsPrimary { get; set; } = false;
}
