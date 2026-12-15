using Microsoft.AspNetCore.Mvc;

namespace WikiBackend.Api.Controllers;

/// <summary>Health and readiness probes.</summary>
[ApiController]
[Route("health")]
[Produces("application/json")]
public sealed class HealthController : ControllerBase
{
    /// <summary>Returns 200 OK when the service is running.</summary>
    /// <returns>A health status object.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    public IActionResult Get() =>
        Ok(new HealthResponse("healthy", DateTimeOffset.UtcNow));
}

/// <summary>Health check response payload.</summary>
/// <param name="Status">Current status of the service.</param>
/// <param name="Timestamp">UTC timestamp of the check.</param>
public sealed record HealthResponse(string Status, DateTimeOffset Timestamp);
