using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/class-sections")]
[Authorize]
public class ClassSectionsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public ClassSectionsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ClassSectionDto>>>> List(
        Guid tenantId, [FromQuery] ClassSectionFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListClassSectionsAsync(tenantId, filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<ClassSectionDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ClassSectionDto>>> Get(Guid tenantId, Guid id, CancellationToken ct)
    {
        var result = await _facade.GetClassSectionAsync(tenantId, id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "CLASS_SECTION_NOT_FOUND", Message = "Class section not found." } });
        return Ok(new ApiResponse<ClassSectionDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<ClassSectionDto>>> Create(
        Guid tenantId, [FromBody] CreateClassSectionRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateClassSectionAsync(tenantId, request, ct);
        return CreatedAtAction(nameof(Get), new { tenantId, id = result.Id }, new ApiResponse<ClassSectionDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<ClassSectionDto>>> Update(
        Guid tenantId, Guid id, [FromBody] UpdateClassSectionRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateClassSectionAsync(tenantId, id, request, ct);
        return Ok(new ApiResponse<ClassSectionDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid tenantId, Guid id, CancellationToken ct)
    {
        await _facade.DeleteClassSectionAsync(tenantId, id, ct);
        return NoContent();
    }
}
