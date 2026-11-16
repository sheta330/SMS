using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Auth;

public class SelfRegisterRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public LinkingCodeRole Role { get; set; } = LinkingCodeRole.Student;
}

public class AdminCreateUserRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public TenantRole Role { get; set; }
    public string? InitialPassword { get; set; }
}

public class InstitutionRegisterRequestDto
{
    public string InstitutionName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
    public string AdminFullName { get; set; } = string.Empty;
}

public class InstitutionUserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

public class InstitutionTenantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class InstitutionRegisterResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public InstitutionUserDto User { get; set; } = new();
    public InstitutionTenantDto Tenant { get; set; } = new();
}

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class SelectTenantRequestDto
{
    public string SelectionToken { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
}

public class SwitchTenantRequestDto
{
    public Guid TenantId { get; set; }
}

public class RefreshTokenRequestDto
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class GenerateCodeRequestDto
{
    public LinkingCodeRole TargetRole { get; set; }
    public int ExpiresInHours { get; set; } = 24;
}

public class ConsumeCodeRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class TenantOptionDto
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid? TenantId { get; set; }
    public string? Role { get; set; }
}

public class TenantSelectionResponseDto
{
    public bool RequiresTenantSelection { get; set; } = true;
    public List<TenantOptionDto> Tenants { get; set; } = new();
    public string SelectionToken { get; set; } = string.Empty;
}

public class LinkCodeResponseDto
{
    public string Code { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

