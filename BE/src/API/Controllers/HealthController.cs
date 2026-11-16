using Microsoft.AspNetCore.Mvc;
using SMS.API.Common;

namespace SMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public ApiResponse<string> Get()
    {
        return new ApiResponse<string> { Data = "OK" };
    }
}
