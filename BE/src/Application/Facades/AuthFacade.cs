using FluentValidation;
using Microsoft.Extensions.Configuration;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces.Repositories;
using SMS.Application.Interfaces.Repositories.Auth;
using SMS.Application.Interfaces.Services;
using SMS.Application.Interfaces.Services.Auth;
using SMS.Domain.Entities.Auth;
using SMS.Domain.Enums;
using SMS.Domain.Exceptions;

namespace SMS.Application.Facades;

public class AuthFacade : IAuthFacade
{
    private readonly IUserRepository _users;
    private readonly ITenantRepository _tenants;
    private readonly IUserTenantRepository _memberships;
    private readonly ILinkingCodeRepository _codes;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ITenantSeederService _seeder;
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _config;
    private readonly IValidator<InstitutionRegisterRequestDto> _institutionValidator;

    public AuthFacade(
        IUserRepository users, ITenantRepository tenants, IUserTenantRepository memberships,
        ILinkingCodeRepository codes, IRefreshTokenRepository refreshTokens,
        IPasswordHasher passwordHasher, ITokenService tokenService, ITenantSeederService seeder,
        IUnitOfWork uow, IConfiguration config,
        IValidator<InstitutionRegisterRequestDto> institutionValidator)
    {
        _users = users; _tenants = tenants; _memberships = memberships; _codes = codes;
        _refreshTokens = refreshTokens; _passwordHasher = passwordHasher; _tokenService = tokenService;
        _seeder = seeder; _uow = uow; _config = config;
        _institutionValidator = institutionValidator;
    }

    private static string HashCode(string code)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(code));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public async Task<AuthResponseDto> SelfRegisterAsync(SelfRegisterRequestDto request, CancellationToken ct = default)
    {
        var existing = await _users.GetByEmailAsync(request.Email, ct);
        if (existing != null) throw new ConflictException("EMAIL_ALREADY_EXIST", "Email already registered.");

        var user = new User
        {
            Email = request.Email,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };
        await _users.AddAsync(user, ct);
        return new AuthResponseDto { UserId = user.Id };
    }

    public async Task<InstitutionRegisterResponseDto> RegisterInstitutionAsync(InstitutionRegisterRequestDto request, CancellationToken ct = default)
    {
        // FluentValidation
        var validationResult = await _institutionValidator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.ToDictionary(
                e => e.PropertyName,
                e => e.ErrorMessage
            );
            throw new BadRequestException("VALIDATION_ERROR", "Invalid request payload.", errors);
        }

        var existingTenant = await _tenants.GetBySlugAsync(request.Slug, ct);
        if (existingTenant != null) throw new ConflictException("TENANT_SLUG_EXISTS", "Institution slug already exists.");

        var existingUser = await _users.GetByEmailAsync(request.AdminEmail, ct);

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var tenant = new Tenant { Name = request.InstitutionName, Slug = request.Slug };
            await _tenants.AddAsync(tenant, ct);

            User user;
            if (existingUser != null)
            {
                user = existingUser;
            }
            else
            {
                user = new User
                {
                    Email = request.AdminEmail,
                    FullName = request.AdminFullName,
                    PasswordHash = _passwordHasher.Hash(request.AdminPassword)
                };
                await _users.AddAsync(user, ct);
            }

            var membership = new UserTenant
            {
                UserId = user.Id,
                TenantId = tenant.Id,
                Role = TenantRole.Admin,
                Status = MembershipStatus.Active
            };
            await _memberships.AddAsync(membership, ct);

            await _seeder.SeedDefaultPermissionsAsync(tenant.Id, ct);

            await _uow.CommitAsync(ct);

            var (refreshToken, refreshHash) = _tokenService.CreateRefreshToken();
            var rt = new RefreshToken
            {
                TokenHash = refreshHash,
                UserId = user.Id,
                TenantId = tenant.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
            await _refreshTokens.AddAsync(rt, ct);

            var accessToken = _tokenService.CreateAccessToken(user.Id, tenant.Id, TenantRole.Admin.ToString());

            return new InstitutionRegisterResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new InstitutionUserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName
                },
                Tenant = new InstitutionTenantDto
                {
                    Id = tenant.Id,
                    Name = tenant.Name,
                    Slug = tenant.Slug,
                    Role = TenantRole.Admin.ToString()
                }
            };
        }
        catch
        {
            await _uow.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<object> LoginAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, ct);
        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("INVALID_CREDENTIALS", "Invalid email or password.");

        var memberships = await _memberships.GetByUserIdAsync(user.Id, ct);
        if (memberships.Count == 0)
            throw new ForbiddenException("NO_TENANT_MEMBERSHIP", "User has no tenant memberships.");

        if (memberships.Count == 1)
        {
            var m = memberships[0];
            var tenant = await _tenants.GetByIdAsync(m.TenantId, ct);
            var (refreshToken, refreshHash) = _tokenService.CreateRefreshToken();
            var rt = new RefreshToken
            {
                TokenHash = refreshHash,
                UserId = user.Id,
                TenantId = m.TenantId,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
            await _refreshTokens.AddAsync(rt, ct);

            var accessToken = _tokenService.CreateAccessToken(user.Id, m.TenantId, m.Role.ToString());
            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                UserId = user.Id,
                TenantId = m.TenantId,
                Role = m.Role.ToString()
            };
        }

        // Multiple memberships -> tenant selection
        var tenants = new List<TenantOptionDto>();
        foreach (var m in memberships)
        {
            var t = await _tenants.GetByIdAsync(m.TenantId, ct);
            if (t != null)
                tenants.Add(new TenantOptionDto { TenantId = t.Id, TenantName = t.Name, Role = m.Role.ToString() });
        }
        var selectionToken = _tokenService.CreateSelectionToken(user.Id);
        return new TenantSelectionResponseDto
        {
            RequiresTenantSelection = true,
            Tenants = tenants,
            SelectionToken = selectionToken
        };
    }

    public async Task<AuthResponseDto> SelectTenantAsync(Guid userId, SelectTenantRequestDto request, CancellationToken ct = default)
    {
        var membership = await _memberships.GetByUserAndTenantAsync(userId, request.TenantId, ct);
        if (membership == null)
            throw new ForbiddenException("INVALID_TENANT", "User is not a member of this tenant.");

        var tenant = await _tenants.GetByIdAsync(request.TenantId, ct);
        if (tenant == null) throw new NotFoundException("INVALID_TENANT", "Tenant not found.");

        var (refreshToken, refreshHash) = _tokenService.CreateRefreshToken();
        var rt = new RefreshToken
        {
            TokenHash = refreshHash,
            UserId = userId,
            TenantId = request.TenantId,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await _refreshTokens.AddAsync(rt, ct);

        var accessToken = _tokenService.CreateAccessToken(userId, request.TenantId, membership.Role.ToString());
        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = userId,
            TenantId = request.TenantId,
            Role = membership.Role.ToString()
        };
    }

    public async Task<AuthResponseDto> SwitchTenantAsync(Guid userId, SwitchTenantRequestDto request, CancellationToken ct = default)
    {
        return await SelectTenantAsync(userId, new SelectTenantRequestDto { TenantId = request.TenantId }, ct);
    }

    public async Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, CancellationToken ct = default)
    {
        var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(request.RefreshToken))).ToLowerInvariant();
        var stored = await _refreshTokens.GetByHashAsync(hash, ct);
        if (stored == null)
            throw new UnauthorizedException("INVALID_REFRESH_TOKEN", "Invalid refresh token.");

        // Reuse detection
        if (stored.RevokedAt.HasValue)
        {
            await _refreshTokens.RevokeFamilyAsync(stored.FamilyId, ct);
            throw new UnauthorizedException("REFRESH_TOKEN_REUSED", "Refresh token reuse detected.");
        }

        if (stored.ExpiresAt <= DateTime.UtcNow)
            throw new UnauthorizedException("REFRESH_TOKEN_EXPIRED", "Refresh token expired.");

        // Rotate
        stored.RevokedAt = DateTime.UtcNow;
        var (newToken, newHash) = _tokenService.CreateRefreshToken();
        var newRt = new RefreshToken
        {
            TokenHash = newHash,
            UserId = stored.UserId,
            TenantId = stored.TenantId,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            FamilyId = stored.FamilyId
        };
        stored.ReplacedByTokenHash = newHash;
        await _refreshTokens.UpdateAsync(stored, ct);
        await _refreshTokens.AddAsync(newRt, ct);

        var membership = await _memberships.GetByUserAndTenantAsync(stored.UserId, stored.TenantId, ct);
        var role = membership?.Role.ToString();
        var accessToken = _tokenService.CreateAccessToken(stored.UserId, stored.TenantId, role);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newToken,
            UserId = stored.UserId,
            TenantId = stored.TenantId,
            Role = role
        };
    }

    public async Task<LinkCodeResponseDto> GenerateCodeAsync(Guid tenantId, Guid createdByUserId, GenerateCodeRequestDto request, CancellationToken ct = default)
    {
        var code = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        var codeHash = HashCode(code);
        var linkingCode = new LinkingCode
        {
            CodeHash = codeHash,
            TenantId = tenantId,
            TargetRole = (LinkingCodeRole)(int)request.TargetRole,
            ExpiresAt = DateTime.UtcNow.AddHours(request.ExpiresInHours),
            CreatedByUserId = createdByUserId
        };
        await _codes.AddAsync(linkingCode, ct);
        return new LinkCodeResponseDto { Code = code, ExpiresAt = linkingCode.ExpiresAt };
    }

    public async Task<AuthResponseDto> ConsumeCodeAsync(string email, string password, ConsumeCodeRequestDto request, CancellationToken ct = default)
    {
        // Authenticate the user
        var user = await _users.GetByEmailAsync(email, ct);
        if (user == null || !_passwordHasher.Verify(password, user.PasswordHash))
            throw new UnauthorizedException("INVALID_CREDENTIALS", "Invalid email or password.");

        var codeHash = HashCode(request.Code);
        var linkingCode = await _codes.GetByHashAsync(codeHash, ct);
        if (linkingCode == null)
            throw new BadRequestException("CODE_INVALID", "Invalid code.");
        if (linkingCode.ConsumedAt.HasValue)
            throw new BadRequestException("CODE_CONSUMED", "Code already consumed.");
        if (linkingCode.ExpiresAt <= DateTime.UtcNow)
            throw new BadRequestException("CODE_EXPIRED", "Code expired.");

        var exists = await _memberships.ExistsAsync(user.Id, linkingCode.TenantId, ct);
        if (exists)
            throw new ConflictException("ALREADY_MEMBER", "User is already a member of this tenant.");

        var role = linkingCode.TargetRole switch
        {
            LinkingCodeRole.Teacher => TenantRole.Teacher,
            LinkingCodeRole.Student => TenantRole.Student,
            LinkingCodeRole.Parent => TenantRole.Parent,
            _ => TenantRole.Student
        };

        var membership = new UserTenant
        {
            UserId = user.Id,
            TenantId = linkingCode.TenantId,
            Role = role,
            Status = MembershipStatus.Active
        };
        await _memberships.AddAsync(membership, ct);

        linkingCode.ConsumedAt = DateTime.UtcNow;
        linkingCode.ConsumedByUserId = user.Id;
        await _codes.UpdateAsync(linkingCode, ct);

        // Issue scoped JWT + refresh token
        var tenant = await _tenants.GetByIdAsync(linkingCode.TenantId, ct);
        var (refreshToken, refreshHash) = _tokenService.CreateRefreshToken();
        var rt = new RefreshToken
        {
            TokenHash = refreshHash,
            UserId = user.Id,
            TenantId = linkingCode.TenantId,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await _refreshTokens.AddAsync(rt, ct);

        var accessToken = _tokenService.CreateAccessToken(user.Id, linkingCode.TenantId, role.ToString());

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = user.Id,
            TenantId = linkingCode.TenantId,
            Role = role.ToString()
        };
    }

    public async Task<User> AdminCreateUserAsync(Guid tenantId, Guid createdByUserId, AdminCreateUserRequestDto request, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, ct);
        if (user == null)
        {
            user = new User
            {
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = string.IsNullOrEmpty(request.InitialPassword)
                    ? _passwordHasher.Hash(Guid.NewGuid().ToString())
                    : _passwordHasher.Hash(request.InitialPassword)
            };
            await _users.AddAsync(user, ct);
        }

        var exists = await _memberships.ExistsAsync(user.Id, tenantId, ct);
        if (!exists)
        {
            var membership = new UserTenant
            {
                UserId = user.Id,
                TenantId = tenantId,
                Role = request.Role,
                Status = MembershipStatus.Active
            };
            await _memberships.AddAsync(membership, ct);
        }

        return user;
    }
}


