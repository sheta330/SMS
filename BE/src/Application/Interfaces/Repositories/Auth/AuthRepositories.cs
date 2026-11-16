using SMS.Domain.Entities.Auth;

namespace SMS.Application.Interfaces.Repositories.Auth;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User> AddAsync(User user, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
}

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Tenant?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<Tenant> AddAsync(Tenant tenant, CancellationToken ct = default);
}

public interface IUserTenantRepository
{
    Task<List<UserTenant>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<UserTenant?> GetByUserAndTenantAsync(Guid userId, Guid tenantId, CancellationToken ct = default);
    Task<UserTenant> AddAsync(UserTenant membership, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid userId, Guid tenantId, CancellationToken ct = default);
}

public interface ILinkingCodeRepository
{
    Task<LinkingCode?> GetByHashAsync(string codeHash, CancellationToken ct = default);
    Task<LinkingCode> AddAsync(LinkingCode code, CancellationToken ct = default);
    Task UpdateAsync(LinkingCode code, CancellationToken ct = default);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task<RefreshToken> AddAsync(RefreshToken token, CancellationToken ct = default);
    Task UpdateAsync(RefreshToken token, CancellationToken ct = default);
    Task RevokeFamilyAsync(Guid familyId, CancellationToken ct = default);
}
