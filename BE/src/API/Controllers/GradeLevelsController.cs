using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/grade-levels")]
[Authorize]
public class GradeLevelsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public GradeLevelsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GradeLevelDto>>>> List(
        [FromQuery] GradeLevelFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListGradeLevelsAsync(filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<GradeLevelDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<GradeLevelDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await _facade.GetGradeLevelAsync(id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "GRADE_LEVEL_NOT_FOUND", Message = "Grade level not found." } });
        return Ok(new ApiResponse<GradeLevelDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GradeLevelDto>>> Create(
        [FromBody] CreateGradeLevelRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateGradeLevelAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new ApiResponse<GradeLevelDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GradeLevelDto>>> Update(Guid id, [FromBody] UpdateGradeLevelRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateGradeLevelAsync(id, request, ct);
        return Ok(new ApiResponse<GradeLevelDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _facade.DeleteGradeLevelAsync(id, ct);
        return NoContent();
    }
}
