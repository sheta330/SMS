using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Academic;
using SMS.Application.Interfaces.Services.Academic;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/admission-applications")]
[Authorize]
public class AdmissionApplicationsController : ControllerBase
{
    private readonly IAcademicFacade _facade;

    public AdmissionApplicationsController(IAcademicFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AdmissionApplicationDto>>>> List(
        Guid tenantId, [FromQuery] AdmissionApplicationFilter? filter, CancellationToken ct)
    {
        var result = await _facade.ListAdmissionApplicationsAsync(tenantId, filter, ct);
        return Ok(new ApiResponse<IReadOnlyList<AdmissionApplicationDto>> { Data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<AdmissionApplicationDto>>> Get(Guid tenantId, Guid id, CancellationToken ct)
    {
        var result = await _facade.GetAdmissionApplicationAsync(tenantId, id, ct);
        if (result == null) return NotFound(new ErrorResponse { Error = new ApiError { Code = "ADMISSION_APPLICATION_NOT_FOUND", Message = "Admission application not found." } });
        return Ok(new ApiResponse<AdmissionApplicationDto> { Data = result });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<AdmissionApplicationDto>>> Create(
        Guid tenantId, [FromBody] CreateAdmissionApplicationRequest request, CancellationToken ct)
    {
        var result = await _facade.CreateAdmissionApplicationAsync(tenantId, request, ct);
        return CreatedAtAction(nameof(Get), new { tenantId, id = result.Id }, new ApiResponse<AdmissionApplicationDto> { Data = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<AdmissionApplicationDto>>> Update(
        Guid tenantId, Guid id, [FromBody] UpdateAdmissionApplicationRequest request, CancellationToken ct)
    {
        var result = await _facade.UpdateAdmissionApplicationAsync(tenantId, id, request, ct);
        return Ok(new ApiResponse<AdmissionApplicationDto> { Data = result });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid tenantId, Guid id, CancellationToken ct)
    {
        await _facade.DeleteAdmissionApplicationAsync(tenantId, id, ct);
        return NoContent();
    }
}
