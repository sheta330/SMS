using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/terms")]
[Authorize]
public class TermsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public TermsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TermDto>>>> List(
        [FromQuery] TermFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListTermsAsync(filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<TermDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TermDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await _facade.GetTermAsync(id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "TERM_NOT_FOUND", Message = "Term not found." } });
        return Ok(new ApiResponse<TermDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<TermDto>>> Create(
        [FromBody] CreateTermRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateTermAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new ApiResponse<TermDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<TermDto>>> Update(Guid id, [FromBody] UpdateTermRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateTermAsync(id, request, ct);
        return Ok(new ApiResponse<TermDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _facade.DeleteTermAsync(id, ct);
        return NoContent();
    }
}
