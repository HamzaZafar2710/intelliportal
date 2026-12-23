using Microsoft.AspNetCore.Mvc;

namespace IPAP.API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "IntelliPortal API",
            timestampUtc = DateTimeOffset.UtcNow
        });
    }
}
