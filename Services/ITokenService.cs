using AuthCrudApi.Models;

namespace AuthCrudApi.Services;

/// <summary>
/// Generates signed JWT access tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Creates a signed JWT token and returns both the raw token string and its UTC expiration time.
    /// </summary>
    (string Token, DateTime ExpiresAtUtc) GenerateToken(ApplicationUser user, IEnumerable<string> roles);
}
