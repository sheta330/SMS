using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SMS.Application.Interfaces.Services.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SMS.Infrastructure.Services;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    public TokenService(IConfiguration config) => _config = config;

    private string Key => _config["Jwt:Key"] ?? "dev-secret-key-change-me";
    private string Issuer => _config["Jwt:Issuer"] ?? "SMS";
    private string Audience => _config["Jwt:Audience"] ?? "SMS";

    public string CreateAccessToken(Guid userId, Guid? tenantId, string? role, string purpose = "access")
    {
        var claims = new List<Claim>
        {
            new("UserId", userId.ToString()),
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new("purpose", purpose)
        };
        if (tenantId.HasValue) claims.Add(new Claim("TenantId", tenantId.Value.ToString()));
        if (!string.IsNullOrEmpty(role)) claims.Add(new Claim("role", role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer: Issuer, audience: Audience, claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateSelectionToken(Guid userId)
    {
        return CreateAccessToken(userId, null, null, "tenant-selection");
    }

    public (string Token, string Hash) CreateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        var token = Convert.ToBase64String(bytes);
        var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
        return (token, hash);
    }

    public Guid? ValidateAccessToken(string token, string? purpose = null)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out var validated);
            var jwt = (JwtSecurityToken)validated;
            if (purpose != null && jwt.Claims.FirstOrDefault(c => c.Type == "purpose")?.Value != purpose)
                return null;
            var sub = jwt.Claims.FirstOrDefault(c => c.Type == "UserId" || c.Type == "sub")?.Value;
            return Guid.TryParse(sub, out var id) ? id : null;
        }
        catch
        {
            return null;
        }
    }
}
