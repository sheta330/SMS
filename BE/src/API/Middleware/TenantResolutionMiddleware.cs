using Microsoft.AspNetCore.Http;
using SMS.Application.Interfaces.Services;
using SMS.Infrastructure.Services;

namespace SMS.API.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, ICurrentUserService currentUser)
    {
        if (context.User?.Identity?.IsAuthenticated == true)
        {
            var tenantClaim = context.User.FindFirst("TenantId")?.Value;
            var roleClaim = context.User.FindFirst("role")?.Value;
            if (Guid.TryParse(tenantClaim, out var tenantId) && tenantContext is TenantContext tc)
            {
                tc.Set(tenantId, roleClaim ?? string.Empty);
            }
        }
        await _next(context);
    }
}
