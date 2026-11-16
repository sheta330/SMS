using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/grade-stages")]
[Authorize]
public class GradeStagesController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public GradeStagesController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GradeStageDto>>>> List(CancellationToken ct)
    {
        var result = await _facade.ListGradeStagesAsync(ct);
        return Ok(new ApiResponse<IReadOnlyList<GradeStageDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<GradeStageDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await _facade.GetGradeStageAsync(id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "GRADE_STAGE_NOT_FOUND", Message = "Grade stage not found." } });
        return Ok(new ApiResponse<GradeStageDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GradeStageDto>>> Create(
        [FromBody] CreateGradeStageRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateGradeStageAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new ApiResponse<GradeStageDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GradeStageDto>>> Update(Guid id, [FromBody] UpdateGradeStageRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateGradeStageAsync(id, request, ct);
        return Ok(new ApiResponse<GradeStageDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _facade.DeleteGradeStageAsync(id, ct);
        return NoContent();
    }
}
