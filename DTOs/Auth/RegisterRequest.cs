using System.ComponentModel.DataAnnotations;

namespace AuthCrudApi.DTOs.Auth;

/// <summary>
/// Request payload for registering a new user account.
/// </summary>
public sealed class RegisterRequest
{
    /// <summary>
    /// User's full display name.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Unique email address used for sign-in.
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Account password (minimum 8 characters, with uppercase, lowercase, digit, and symbol).
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
