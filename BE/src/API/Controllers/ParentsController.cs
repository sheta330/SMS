using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/parents")]
[Authorize]
public class ParentsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public ParentsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ParentDto>>>> List(
        Guid tenantId, [FromQuery] ParentFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListParentsAsync(tenantId, filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<ParentDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ParentDto>>> Get(Guid tenantId, Guid id, CancellationToken ct)
    {
        var result = await _facade.GetParentAsync(tenantId, id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "PARENT_NOT_FOUND", Message = "Parent not found." } });
        return Ok(new ApiResponse<ParentDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<ParentDto>>> Create(
        Guid tenantId, [FromBody] CreateParentRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateParentAsync(tenantId, request, ct);
        return CreatedAtAction(nameof(Get), new { tenantId, id = result.Id }, new ApiResponse<ParentDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<ParentDto>>> Update(
        Guid tenantId, Guid id, [FromBody] UpdateParentRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateParentAsync(tenantId, id, request, ct);
        return Ok(new ApiResponse<ParentDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid tenantId, Guid id, CancellationToken ct)
    {
        await _facade.DeleteParentAsync(tenantId, id, ct);
        return NoContent();
    }
}
