using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/parent-student-links")]
[Authorize]
public class ParentStudentLinksController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public ParentStudentLinksController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet("parents/{parentId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ParentStudentLinkDto>>>> ListByParent(
        Guid tenantId, Guid parentId, CancellationToken ct)
    {
        var result = await _facade.ListParentStudentLinksByParentAsync(tenantId, parentId, ct);
        return Ok(new ApiResponse<IReadOnlyList<ParentStudentLinkDto>> { Data = result });
    }

    [HttpGet("students/{studentId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ParentStudentLinkDto>>>> ListByStudent(
        Guid tenantId, Guid studentId, CancellationToken ct)
    {
        var result = await _facade.ListParentStudentLinksByStudentAsync(tenantId, studentId, ct);
        return Ok(new ApiResponse<IReadOnlyList<ParentStudentLinkDto>> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ParentStudentLinkDto>>> Create(
        Guid tenantId, [FromBody] CreateParentStudentLinkRequest request, CancellationToken ct)
    {
        var result = await _facade.LinkParentToStudentAsync(tenantId, request, ct);
        return CreatedAtAction(nameof(ListByStudent), new { tenantId, studentId = result.StudentId }, new ApiResponse<ParentStudentLinkDto> { Data = result });
    }

    [HttpDelete("{linkId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid tenantId, Guid linkId, CancellationToken ct)
    {
        await _facade.UnlinkParentFromStudentAsync(tenantId, linkId, ct);
        return NoContent();
    }
}
