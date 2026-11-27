using System.Security.Claims;
using AuthCrudApi.DTOs.Auth;
using AuthCrudApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCrudApi.Controllers;

/// <summary>
/// Manages user registration, login, and authenticated profile endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    /// <summary>
    /// Initializes a new instance of <see cref="AuthController"/>.
    /// </summary>
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user account and returns a signed JWT token.
    /// </summary>
    /// <param name="request">User registration details.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>JWT access token, UTC expiration, and user profile.</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            return BuildProblemResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Response);
    }

    /// <summary>
    /// Authenticates an existing user and issues a signed JWT token.
    /// </summary>
    /// <param name="request">User login credentials.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>JWT access token, UTC expiration, and user profile.</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status423Locked)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            return BuildProblemResult(result);
        }

        return Ok(result.Response);
    }

    /// <summary>
    /// Returns profile details for the currently authenticated user.
    /// </summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Current user profile summary.</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserInfoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var user = await _authService.GetUserByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User not found",
                Detail = "The authenticated user account could not be found.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(user);
    }

    private IActionResult BuildProblemResult(AuthResult result)
    {
        var problem = new ProblemDetails
        {
            Status = result.StatusCode,
            Title = result.ErrorTitle ?? "Authentication error",
            Detail = string.Join(" ", result.Errors),
            Instance = HttpContext.Request.Path,
            Type = $"https://httpstatuses.com/{result.StatusCode}"
        };

        if (result.Errors.Count > 0)
        {
            problem.Extensions["errors"] = result.Errors;
        }

        return StatusCode(result.StatusCode, problem);
    }
}
