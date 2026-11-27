namespace AuthCrudApi.DTOs.Auth;

/// <summary>
/// Authentication response containing the signed JWT token, expiration timestamp, and user summary.
/// </summary>
public sealed class AuthResponse
{
    /// <summary>
    /// Signed JSON Web Token to pass in the Authorization Bearer header.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Token scheme name ("Bearer").
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// UTC timestamp when the token expires.
    /// </summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>
    /// Authenticated user details.
    /// </summary>
    public UserInfoDto User { get; set; } = new();
}

/// <summary>
/// Public profile information returned for an authenticated user.
/// </summary>
public sealed class UserInfoDto
{
    /// <summary>
    /// Unique Identity user ID.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// User's full display name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Assigned Identity roles.
    /// </summary>
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
