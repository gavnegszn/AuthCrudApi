using AuthCrudApi.DTOs.Auth;
using AuthCrudApi.Models;
using Microsoft.AspNetCore.Identity;

namespace AuthCrudApi.Services;

/// <summary>
/// ASP.NET Core Identity implementation of <see cref="IAuthService"/>.
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="AuthService"/>.
    /// </summary>
    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim();
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            return AuthResult.Failure(
                StatusCodes.Status409Conflict,
                "Email already registered",
                $"An account with email '{normalizedEmail}' already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = request.FullName.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToArray();
            return AuthResult.Failure(
                StatusCodes.Status400BadRequest,
                "Registration failed",
                errors);
        }

        _logger.LogInformation("Registered new user {UserId} ({Email}).", user.Id, user.Email);

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var (token, expiresAtUtc) = _tokenService.GenerateToken(user, roles);

        return AuthResult.Success(
            BuildAuthResponse(user, roles, token, expiresAtUtc),
            StatusCodes.Status201Created);
    }

    /// <inheritdoc />
    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return AuthResult.Failure(
                StatusCodes.Status401Unauthorized,
                "Invalid credentials",
                "The email or password provided is incorrect.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (signInResult.IsLockedOut)
        {
            _logger.LogWarning("Locked out user {UserId} attempted login.", user.Id);
            return AuthResult.Failure(
                StatusCodes.Status423Locked,
                "Account locked",
                "Too many failed login attempts. Please try again later.");
        }

        if (!signInResult.Succeeded)
        {
            return AuthResult.Failure(
                StatusCodes.Status401Unauthorized,
                "Invalid credentials",
                "The email or password provided is incorrect.");
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var (token, expiresAtUtc) = _tokenService.GenerateToken(user, roles);

        _logger.LogInformation("User {UserId} authenticated successfully.", user.Id);

        return AuthResult.Success(BuildAuthResponse(user, roles, token, expiresAtUtc));
    }

    /// <inheritdoc />
    public async Task<UserInfoDto?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        return new UserInfoDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = roles
        };
    }

    private static AuthResponse BuildAuthResponse(
        ApplicationUser user,
        IReadOnlyList<string> roles,
        string token,
        DateTime expiresAtUtc) =>
        new()
        {
            Token = token,
            TokenType = "Bearer",
            ExpiresAtUtc = expiresAtUtc,
            User = new UserInfoDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = roles
            }
        };
}
