using AuthCrudApi.DTOs.Auth;

namespace AuthCrudApi.Services;

/// <summary>
/// Represents the outcome of an authentication operation.
/// </summary>
public sealed class AuthResult
{
    /// <summary>
    /// Indicates whether the operation succeeded.
    /// </summary>
    public bool Succeeded { get; init; }

    /// <summary>
    /// HTTP status code reflecting the outcome.
    /// </summary>
    public int StatusCode { get; init; }

    /// <summary>
    /// Short human-readable error title when <see cref="Succeeded"/> is false.
    /// </summary>
    public string? ErrorTitle { get; init; }

    /// <summary>
    /// Detailed error messages when <see cref="Succeeded"/> is false.
    /// </summary>
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    /// <summary>
    /// Authentication payload when <see cref="Succeeded"/> is true.
    /// </summary>
    public AuthResponse? Response { get; init; }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    public static AuthResult Success(AuthResponse response, int statusCode = StatusCodes.Status200OK) =>
        new()
        {
            Succeeded = true,
            StatusCode = statusCode,
            Response = response
        };

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    public static AuthResult Failure(int statusCode, string title, params string[] errors) =>
        new()
        {
            Succeeded = false,
            StatusCode = statusCode,
            ErrorTitle = title,
            Errors = errors
        };
}

/// <summary>
/// Handles user registration, credential verification, and profile retrieval.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registers a new user account and issues a JWT token.
    /// </summary>
    Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates user credentials and issues a JWT token.
    /// </summary>
    Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves profile information for the specified user identifier.
    /// </summary>
    Task<UserInfoDto?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default);
}
