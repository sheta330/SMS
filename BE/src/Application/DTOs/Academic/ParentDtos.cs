namespace SMS.Application.DTOs.Academic;

public class ParentDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;
    public string FirstNameEn { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public string FullNameAr => $"{FirstNameAr} {LastNameAr}";
    public string FullNameEn => $"{FirstNameEn} {LastNameEn}";
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public bool IsPrimaryContact { get; set; }
}

public class CreateParentRequest
{
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;
    public string FirstNameEn { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public bool IsPrimaryContact { get; set; } = false;
}

public class UpdateParentRequest
{
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;
    public string FirstNameEn { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public bool IsPrimaryContact { get; set; }
}

public class ParentFilter
{
    public string? Search { get; set; }
}
