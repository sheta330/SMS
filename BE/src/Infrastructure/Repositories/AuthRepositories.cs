using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces.Repositories.Auth;
using SMS.Domain.Entities.Auth;
using SMS.Infrastructure.Persistence;

namespace SMS.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context) => _context = context;

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _context.Users.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted, ct);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);

    public async Task<User> AddAsync(User user, CancellationToken ct = default)
    {
        await _context.Users.AddAsync(user, ct);
        await _context.SaveChangesAsync(ct);
        return user;
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(ct);
    }
}

public class TenantRepository : ITenantRepository
{
    private readonly AppDbContext _context;
    public TenantRepository(AppDbContext context) => _context = context;

    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Tenants.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, ct);

    public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => _context.Tenants.FirstOrDefaultAsync(t => t.Slug == slug && !t.IsDeleted, ct);

    public async Task<Tenant> AddAsync(Tenant tenant, CancellationToken ct = default)
    {
        await _context.Tenants.AddAsync(tenant, ct);
        await _context.SaveChangesAsync(ct);
        return tenant;
    }
}

public class UserTenantRepository : IUserTenantRepository
{
    private readonly AppDbContext _context;
    public UserTenantRepository(AppDbContext context) => _context = context;

    public async Task<List<UserTenant>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _context.UserTenants.Where(ut => ut.UserId == userId && !ut.IsDeleted).ToListAsync(ct);

    public Task<UserTenant?> GetByUserAndTenantAsync(Guid userId, Guid tenantId, CancellationToken ct = default)
        => _context.UserTenants.FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TenantId == tenantId && !ut.IsDeleted, ct);

    public async Task<UserTenant> AddAsync(UserTenant membership, CancellationToken ct = default)
    {
        await _context.UserTenants.AddAsync(membership, ct);
        await _context.SaveChangesAsync(ct);
        return membership;
    }

    public Task<bool> ExistsAsync(Guid userId, Guid tenantId, CancellationToken ct = default)
        => _context.UserTenants.AnyAsync(ut => ut.UserId == userId && ut.TenantId == tenantId && !ut.IsDeleted, ct);
}

public class LinkingCodeRepository : ILinkingCodeRepository
{
    private readonly AppDbContext _context;
    public LinkingCodeRepository(AppDbContext context) => _context = context;

    public Task<LinkingCode?> GetByHashAsync(string codeHash, CancellationToken ct = default)
        => _context.LinkingCodes.IgnoreQueryFilters().FirstOrDefaultAsync(lc => lc.CodeHash == codeHash && !lc.IsDeleted, ct);

    public async Task<LinkingCode> AddAsync(LinkingCode code, CancellationToken ct = default)
    {
        await _context.LinkingCodes.AddAsync(code, ct);
        await _context.SaveChangesAsync(ct);
        return code;
    }

    public async Task UpdateAsync(LinkingCode code, CancellationToken ct = default)
    {
        _context.LinkingCodes.Update(code);
        await _context.SaveChangesAsync(ct);
    }
}

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _context;
    public RefreshTokenRepository(AppDbContext context) => _context = context;

    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        => _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash && !rt.IsDeleted, ct);

    public async Task<RefreshToken> AddAsync(RefreshToken token, CancellationToken ct = default)
    {
        await _context.RefreshTokens.AddAsync(token, ct);
        await _context.SaveChangesAsync(ct);
        return token;
    }

    public async Task UpdateAsync(RefreshToken token, CancellationToken ct = default)
    {
        _context.RefreshTokens.Update(token);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RevokeFamilyAsync(Guid familyId, CancellationToken ct = default)
    {
        var tokens = await _context.RefreshTokens.Where(rt => rt.FamilyId == familyId && rt.RevokedAt == null).ToListAsync(ct);
        foreach (var t in tokens) t.RevokedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
    }
}
