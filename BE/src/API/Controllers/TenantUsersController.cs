using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces.Services.Auth;
using SMS.Application.Facades;
using SMS.Domain.Entities.Auth;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}")]
public class TenantUsersController : ControllerBase
{
    private readonly IAuthFacade _auth;

    public TenantUsersController(IAuthFacade auth)
    {
        _auth = auth;
    }

    [HttpPost("users")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<ApiResponse<User>>> CreateUser(Guid tenantId, [FromBody] AdminCreateUserRequestDto request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var createdBy))
            return Unauthorized();
        var result = await _auth.AdminCreateUserAsync(tenantId, createdBy, request, ct);
        return Ok(new ApiResponse<User> { Data = result });
    }

    [HttpPost("codes")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<ApiResponse<LinkCodeResponseDto>>> GenerateCode(Guid tenantId, [FromBody] GenerateCodeRequestDto request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var createdBy))
            return Unauthorized();
        var result = await _auth.GenerateCodeAsync(tenantId, createdBy, request, ct);
        return Ok(new ApiResponse<LinkCodeResponseDto> { Data = result });
    }
}




