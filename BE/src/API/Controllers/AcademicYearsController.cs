using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/academic-years")]
[Authorize]
public class AcademicYearsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public AcademicYearsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AcademicYearDto>>>> List(
        [FromQuery] AcademicYearFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListAcademicYearsAsync(filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<AcademicYearDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await _facade.GetAcademicYearAsync(id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "ACADEMIC_YEAR_NOT_FOUND", Message = "Academic year not found." } });
        return Ok(new ApiResponse<AcademicYearDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> Create(
        [FromBody] CreateAcademicYearRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateAcademicYearAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new ApiResponse<AcademicYearDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> Update(Guid id, [FromBody] UpdateAcademicYearRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateAcademicYearAsync(id, request, ct);
        return Ok(new ApiResponse<AcademicYearDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _facade.DeleteAcademicYearAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/set-current")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> SetCurrent(Guid id, CancellationToken ct)
    {
        var result = await _facade.SetCurrentAcademicYearAsync(id, ct);
        return Ok(new ApiResponse<AcademicYearDto> { Data = result });
    }
}
