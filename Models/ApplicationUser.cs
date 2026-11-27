using Microsoft.AspNetCore.Identity;

namespace AuthCrudApi.Models;

/// <summary>
/// Application user extending ASP.NET Core Identity with profile metadata.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Full display name of the user.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the account was created.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
