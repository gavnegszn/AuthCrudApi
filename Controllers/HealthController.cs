using AuthCrudApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthCrudApi.Controllers;

/// <summary>
/// Public health check endpoint reporting API and database readiness.
/// </summary>
[ApiController]
[Route("health")]
[Produces("application/json")]
public sealed class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of <see cref="HealthController"/>.
    /// </summary>
    public HealthController(ApplicationDbContext context, IHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    /// <summary>
    /// Checks service availability and SQL Server database connectivity.
    /// </summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Service health status summary.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthStatusResponse>> Get(CancellationToken cancellationToken)
    {
        var dbConnected = false;
        try
        {
            dbConnected = await _context.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            dbConnected = false;
        }

        var response = new HealthStatusResponse
        {
            Status = dbConnected ? "Healthy" : "Degraded",
            Database = dbConnected ? "Connected" : "Unavailable",
            Environment = _environment.EnvironmentName,
            TimestampUtc = DateTime.UtcNow
        };

        return dbConnected
            ? Ok(response)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}

/// <summary>
/// Response payload returned by the <c>GET /health</c> endpoint.
/// </summary>
public sealed class HealthStatusResponse
{
    /// <summary>
    /// Overall API health status ("Healthy" or "Degraded").
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Database connectivity status ("Connected" or "Unavailable").
    /// </summary>
    public string Database { get; set; } = string.Empty;

    /// <summary>
    /// Active ASP.NET Core hosting environment.
    /// </summary>
    public string Environment { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the check ran.
    /// </summary>
    public DateTime TimestampUtc { get; set; }
}
