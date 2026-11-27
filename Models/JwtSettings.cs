using System.ComponentModel.DataAnnotations;

namespace AuthCrudApi.Models;

/// <summary>
/// Strongly typed JWT configuration options bound from the "Jwt" section.
/// </summary>
public sealed class JwtSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Symmetric signing key (minimum 32 characters recommended for HMAC-SHA256).
    /// </summary>
    [Required]
    [MinLength(32)]
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Token issuer claim ("iss").
    /// </summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Token audience claim ("aud").
    /// </summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Token lifetime in minutes.
    /// </summary>
    [Range(5, 10080)]
    public int ExpiryMinutes { get; set; } = 60;
}
