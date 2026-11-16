using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;
using SMS.Application.DTOs.Settings;
using SMS.Application.Features.SystemSettings.Commands;
using SMS.Application.Features.SystemSettings.Queries;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/v1/system-settings")]
[Authorize]
public class SystemSettingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SystemSettingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "Settings.Manage")]
    public async Task<ActionResult<ApiResponse<SystemSettingsDto>>> Get(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetSystemSettingsQuery(), ct);
        return Ok(new ApiResponse<SystemSettingsDto> { Data = result });
    }

    [HttpPut]
    [Authorize(Policy = "Settings.Manage")]
    public async Task<ActionResult<ApiResponse<SystemSettingsDto>>> Update([FromBody] UpdateSystemSettingsRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateSystemSettingsCommand(request), ct);
        return Ok(new ApiResponse<SystemSettingsDto> { Data = result });
    }

    [HttpPost("logo")]
    [Authorize(Policy = "Settings.Manage")]
    public async Task<ActionResult<ApiResponse<SystemSettingsDto>>> UploadLogo(IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new ErrorResponse { Error = new ApiError { Code = "FILE_REQUIRED", Message = "Logo file is required." } });

        using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadInstitutionLogoCommand(stream, file.FileName, file.ContentType, file.Length), ct);
        return Ok(new ApiResponse<SystemSettingsDto> { Data = result });
    }

    [HttpGet("holidays")]
    [Authorize(Policy = "Settings.Manage")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OfficialHolidayDto>>>> ListHolidays([FromQuery] Guid academicYearId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetOfficialHolidaysQuery(academicYearId), ct);
        return Ok(new ApiResponse<IReadOnlyList<OfficialHolidayDto>> { Data = result });
    }

    [HttpPost("holidays")]
    [Authorize(Policy = "Settings.Manage")]
    public async Task<ActionResult<ApiResponse<OfficialHolidayDto>>> CreateHoliday([FromBody] CreateOfficialHolidayRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateOfficialHolidayCommand(request), ct);
        return Ok(new ApiResponse<OfficialHolidayDto> { Data = result });
    }

    [HttpDelete("holidays/{id:guid}")]
    [Authorize(Policy = "Settings.Manage")]
    public async Task<ActionResult> DeleteHoliday(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteOfficialHolidayCommand(id), ct);
        return NoContent();
    }
}