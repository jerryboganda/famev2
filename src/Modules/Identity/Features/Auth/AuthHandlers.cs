using FAME.Infrastructure.Persistence;
using FAME.Modules.Identity.Domain;
using FAME.Modules.Identity.Services;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FAME.Modules.Identity.Features.Auth;

// ═════════════════════════════════════════════════════════════
// REGISTER
// ═════════════════════════════════════════════════════════════

public sealed record RegisterCommand(RegisterRequest Request, string? IpAddress)
    : IRequest<Result<AuthResponse>>;

public sealed class RegisterHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<RegisterHandler> _logger;

    public RegisterHandler(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        IConfiguration configuration,
        ApplicationDbContext db,
        ILogger<RegisterHandler> logger)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _configuration = configuration;
        _db = db;
        _logger = logger;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        // Check if user already exists
        var existing = await _userManager.FindByEmailAsync(req.Email);
        if (existing is not null)
        {
            return Error.Conflict($"A user with email '{req.Email}' already exists.");
        }

        // Create user
        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = req.Email,
            Email = req.Email,
            FirstName = req.FirstName,
            LastName = req.LastName,
            PhoneNumber = req.PhoneNumber,
            City = req.City,
            Country = req.Country,
            Institution = req.Institution,
            EmailConfirmed = true, // Skip email confirmation for MVP
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, req.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            return Error.Validation(errors);
        }

        // Assign Student role by default
        await _userManager.AddToRoleAsync(user, FameRoles.Student);
        var roles = new List<string> { FameRoles.Student };

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshTokenString = _tokenService.GenerateRefreshTokenString();
        var refreshExpiryDays = _configuration.GetValue("Jwt:RefreshTokenExpiryDays", 7);

        var refreshToken = RefreshToken.Create(user.Id, refreshTokenString, refreshExpiryDays, command.IpAddress);
        _db.Set<RefreshToken>().Add(refreshToken);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogUserRegistered(user.Email, user.Id);

        var expiryMinutes = _configuration.GetValue("Jwt:AccessTokenExpiryMinutes", 15);

        return new AuthResponse(
            AccessToken: accessToken,
            RefreshToken: refreshTokenString,
            ExpiresAt: DateTimeOffset.UtcNow.AddMinutes(expiryMinutes),
            User: ToUserDto(user, roles));
    }

    private static UserDto ToUserDto(ApplicationUser user, IList<string> roles) =>
        new(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, user.AvatarUrl, roles, user.IsOnboarded);
}

// ═════════════════════════════════════════════════════════════
// LOGIN
// ═════════════════════════════════════════════════════════════

public sealed record LoginCommand(LoginRequest Request, string? IpAddress)
    : IRequest<Result<AuthResponse>>;

public sealed class LoginHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<LoginHandler> _logger;

    public LoginHandler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService,
        IConfiguration configuration,
        ApplicationDbContext db,
        ILogger<LoginHandler> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _configuration = configuration;
        _db = db;
        _logger = logger;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user is null)
        {
            return Error.Unauthorized("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return Error.Forbidden("Your account has been deactivated. Please contact support.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);
        if (signInResult.IsLockedOut)
        {
            _logger.LogUserLockedOut(user.Email!, user.Id);
            return Error.Forbidden("Account locked due to too many failed attempts. Try again in 15 minutes.");
        }

        if (!signInResult.Succeeded)
        {
            return Error.Unauthorized("Invalid email or password.");
        }

        // Update last login
        user.LastLoginAt = DateTimeOffset.UtcNow;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshTokenString = _tokenService.GenerateRefreshTokenString();
        var refreshExpiryDays = _configuration.GetValue("Jwt:RefreshTokenExpiryDays", 7);

        var refreshToken = RefreshToken.Create(user.Id, refreshTokenString, refreshExpiryDays, command.IpAddress);
        _db.Set<RefreshToken>().Add(refreshToken);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogUserLoggedIn(user.Email!, user.Id);

        var expiryMinutes = _configuration.GetValue("Jwt:AccessTokenExpiryMinutes", 15);

        return new AuthResponse(
            AccessToken: accessToken,
            RefreshToken: refreshTokenString,
            ExpiresAt: DateTimeOffset.UtcNow.AddMinutes(expiryMinutes),
            User: new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, user.AvatarUrl, roles, user.IsOnboarded));
    }
}

// ═════════════════════════════════════════════════════════════
// REFRESH TOKEN
// ═════════════════════════════════════════════════════════════

public sealed record RefreshTokenCommand(RefreshTokenRequest Request, string? IpAddress)
    : IRequest<Result<AuthResponse>>;

public sealed class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _db;

    public RefreshTokenHandler(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        IConfiguration configuration,
        ApplicationDbContext db)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _configuration = configuration;
        _db = db;
    }

    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        // Validate the expired access token to extract user ID
        var principal = _tokenService.GetPrincipalFromExpiredToken(req.AccessToken);
        if (principal is null)
        {
            return Error.Unauthorized("Invalid access token.");
        }

        var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Error.Unauthorized("Invalid access token claims.");
        }

        // Find the refresh token
        var storedToken = await _db.Set<RefreshToken>()
            .FirstOrDefaultAsync(r => r.Token == req.RefreshToken && r.UserId == userId, cancellationToken);

        if (storedToken is null || !storedToken.IsActive)
        {
            return Error.Unauthorized("Invalid or expired refresh token.");
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            return Error.Unauthorized("User not found or deactivated.");
        }

        // Rotate: revoke old, create new
        var newRefreshTokenString = _tokenService.GenerateRefreshTokenString();
        storedToken.Revoke(command.IpAddress, "Replaced by new token", newRefreshTokenString);

        var refreshExpiryDays = _configuration.GetValue("Jwt:RefreshTokenExpiryDays", 7);
        var newRefreshToken = RefreshToken.Create(user.Id, newRefreshTokenString, refreshExpiryDays, command.IpAddress);
        _db.Set<RefreshToken>().Add(newRefreshToken);
        await _db.SaveChangesAsync(cancellationToken);

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _tokenService.GenerateAccessToken(user, roles);
        var expiryMinutes = _configuration.GetValue("Jwt:AccessTokenExpiryMinutes", 15);

        return new AuthResponse(
            AccessToken: newAccessToken,
            RefreshToken: newRefreshTokenString,
            ExpiresAt: DateTimeOffset.UtcNow.AddMinutes(expiryMinutes),
            User: new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, user.AvatarUrl, roles, user.IsOnboarded));
    }
}

// ═════════════════════════════════════════════════════════════
// FORGOT PASSWORD
// ═════════════════════════════════════════════════════════════

public sealed record ForgotPasswordCommand(ForgotPasswordRequest Request)
    : IRequest<Result<MessageResponse>>;

public sealed class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, Result<MessageResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly global::FAME.Infrastructure.Email.IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ForgotPasswordHandler> _logger;

    public ForgotPasswordHandler(
        UserManager<ApplicationUser> userManager,
        global::FAME.Infrastructure.Email.IEmailService emailService,
        IConfiguration configuration,
        ILogger<ForgotPasswordHandler> logger)
    {
        _userManager = userManager;
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<MessageResponse>> Handle(
        ForgotPasswordCommand command, CancellationToken cancellationToken)
    {
        // Always return success to prevent email enumeration
        var user = await _userManager.FindByEmailAsync(command.Request.Email);
        if (user is null || !user.IsActive)
        {
            _logger.LogForgotPasswordNoUser(command.Request.Email);
            return new MessageResponse("If an account with that email exists, a reset link has been sent.");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var frontendUrl = _configuration["FrontendUrl"] ?? "https://app.firstaidmadeeasy.com.pk";
        var resetLink = $"{frontendUrl}/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

        await _emailService.SendAsync(new global::FAME.Infrastructure.Email.EmailMessage
        {
            ToEmail = user.Email!,
            ToName = user.FullName,
            Subject = "Reset Your FAME Password",
            HtmlBody = $"""
                <h2>Password Reset</h2>
                <p>Hi {user.FirstName},</p>
                <p>You requested a password reset. Click the link below to set a new password:</p>
                <p><a href="{resetLink}">Reset Password</a></p>
                <p>This link expires in 24 hours. If you did not request this, please ignore this email.</p>
                """
        }, cancellationToken);

        _logger.LogPasswordResetRequested(user.Email!, user.Id);
        return new MessageResponse("If an account with that email exists, a reset link has been sent.");
    }
}

// ═════════════════════════════════════════════════════════════
// RESET PASSWORD
// ═════════════════════════════════════════════════════════════

public sealed record ResetPasswordCommand(ResetPasswordRequest Request)
    : IRequest<Result<MessageResponse>>;

public sealed class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, Result<MessageResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ResetPasswordHandler> _logger;

    public ResetPasswordHandler(
        UserManager<ApplicationUser> userManager,
        ILogger<ResetPasswordHandler> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<Result<MessageResponse>> Handle(
        ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;
        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user is null)
        {
            return Error.Validation("Invalid or expired reset token.");
        }

        var result = await _userManager.ResetPasswordAsync(user, req.Token, req.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            return Error.Validation(errors);
        }

        _logger.LogPasswordReset(user.Email!, user.Id);
        return new MessageResponse("Password has been reset successfully. You can now log in with your new password.");
    }
}

// ═════════════════════════════════════════════════════════════
// High-performance log messages
// ═════════════════════════════════════════════════════════════

internal static partial class AuthLogMessages
{
    [LoggerMessage(Level = LogLevel.Information, Message = "User registered: {Email} (ID: {UserId})")]
    public static partial void LogUserRegistered(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "User logged in: {Email} (ID: {UserId})")]
    public static partial void LogUserLoggedIn(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "User locked out: {Email} (ID: {UserId})")]
    public static partial void LogUserLockedOut(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Password reset requested: {Email} (ID: {UserId})")]
    public static partial void LogPasswordResetRequested(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Forgot password for non-existent email: {Email}")]
    public static partial void LogForgotPasswordNoUser(this ILogger logger, string email);

    [LoggerMessage(Level = LogLevel.Information, Message = "Password reset completed: {Email} (ID: {UserId})")]
    public static partial void LogPasswordReset(this ILogger logger, string email, Guid userId);
}
