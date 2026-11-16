using SMS.Application.DTOs.Auth;
using SMS.Domain.Entities.Auth;

namespace SMS.Application.Interfaces.Services.Auth;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface ITokenService
{
    string CreateAccessToken(Guid userId, Guid? tenantId, string? role, string purpose = "access");
    string CreateSelectionToken(Guid userId);
    (string Token, string Hash) CreateRefreshToken();
    Guid? ValidateAccessToken(string token, string? purpose = null);
}

public interface ITenantSeederService
{
    Task SeedDefaultPermissionsAsync(Guid tenantId, CancellationToken ct = default);
}

public interface IAuthFacade
{
    Task<AuthResponseDto> SelfRegisterAsync(SelfRegisterRequestDto request, CancellationToken ct = default);
    Task<InstitutionRegisterResponseDto> RegisterInstitutionAsync(InstitutionRegisterRequestDto request, CancellationToken ct = default);
    Task<object> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
    Task<AuthResponseDto> SelectTenantAsync(Guid userId, SelectTenantRequestDto request, CancellationToken ct = default);
    Task<AuthResponseDto> SwitchTenantAsync(Guid userId, SwitchTenantRequestDto request, CancellationToken ct = default);
    Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, CancellationToken ct = default);
    Task<LinkCodeResponseDto> GenerateCodeAsync(Guid tenantId, Guid createdByUserId, GenerateCodeRequestDto request, CancellationToken ct = default);
    Task<AuthResponseDto> ConsumeCodeAsync(string email, string password, ConsumeCodeRequestDto request, CancellationToken ct = default);
    Task<User> AdminCreateUserAsync(Guid tenantId, Guid createdByUserId, AdminCreateUserRequestDto request, CancellationToken ct = default);
}
