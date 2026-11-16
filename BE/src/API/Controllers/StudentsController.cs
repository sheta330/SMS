using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public StudentsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<StudentDto>>>> List(
        Guid tenantId, [FromQuery] StudentFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListStudentsAsync(tenantId, filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<StudentDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Get(Guid tenantId, Guid id, CancellationToken ct)
    {
        var result = await _facade.GetStudentAsync(tenantId, id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "STUDENT_NOT_FOUND", Message = "Student not found." } });
        return Ok(new ApiResponse<StudentDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Create(
        Guid tenantId, [FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateStudentAsync(tenantId, request, ct);
        return CreatedAtAction(nameof(Get), new { tenantId, id = result.Id }, new ApiResponse<StudentDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Update(
        Guid tenantId, Guid id, [FromBody] UpdateStudentRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateStudentAsync(tenantId, id, request, ct);
        return Ok(new ApiResponse<StudentDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid tenantId, Guid id, CancellationToken ct)
    {
        await _facade.DeleteStudentAsync(tenantId, id, ct);
        return NoContent();
    }
}
