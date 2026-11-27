using System.ComponentModel.DataAnnotations;

namespace AuthCrudApi.DTOs.Auth;

/// <summary>
/// Request payload for authenticating an existing user.
/// </summary>
public sealed class LoginRequest
{
    /// <summary>
    /// Registered email address.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User password.
    /// </summary>
    [Required]
    public string Password { get; set; } = string.Empty;
}
