using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces.Services.Auth;
using SMS.Application.Facades;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthFacade _auth;
    private readonly ITokenService _tokenService;

    public AuthController(IAuthFacade auth, ITokenService tokenService)
    {
        _auth = auth;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] SelfRegisterRequestDto request, CancellationToken ct)
    {
        var result = await _auth.SelfRegisterAsync(request, ct);
        return Ok(new ApiResponse<AuthResponseDto> { Data = result });
    }

    [HttpPost("register-institution")]
    public async Task<ActionResult<ApiResponse<InstitutionRegisterResponseDto>>> RegisterInstitution([FromBody] InstitutionRegisterRequestDto request, CancellationToken ct)
    {
        var result = await _auth.RegisterInstitutionAsync(request, ct);
        return CreatedAtAction(nameof(RegisterInstitution), new { }, new ApiResponse<InstitutionRegisterResponseDto> { Data = result });
    }

    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] LoginRequestDto request, CancellationToken ct)
    {
        var result = await _auth.LoginAsync(request, ct);
        return Ok(result);
    }

    [HttpPost("select-tenant")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> SelectTenant([FromBody] SelectTenantRequestDto request, CancellationToken ct)
    {
        var userId = _tokenService.ValidateAccessToken(request.SelectionToken, "tenant-selection");
        if (userId == null)
            return Unauthorized(new ErrorResponse { Error = new ApiError { Code = "INVALID_SELECTION_TOKEN", Message = "Invalid selection token." } });

        var result = await _auth.SelectTenantAsync(userId.Value, request, ct);
        return Ok(new ApiResponse<AuthResponseDto> { Data = result });
    }

    [HttpPost("switch-tenant")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> SwitchTenant([FromBody] SwitchTenantRequestDto request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        var result = await _auth.SwitchTenantAsync(userId, request, ct);
        return Ok(new ApiResponse<AuthResponseDto> { Data = result });
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh([FromBody] RefreshTokenRequestDto request, CancellationToken ct)
    {
        var result = await _auth.RefreshAsync(request, ct);
        return Ok(new ApiResponse<AuthResponseDto> { Data = result });
    }

    [HttpPost("link-code")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> LinkCode([FromBody] ConsumeCodeRequestDto request, CancellationToken ct)
    {
        var result = await _auth.ConsumeCodeAsync(request.Email, request.Password, request, ct);
        return Ok(new ApiResponse<AuthResponseDto> { Data = result });
    }
}
