using System.Security.Claims;
using FAME.Infrastructure.Persistence;
using FAME.Infrastructure.Storage;
using FAME.Modules.Identity.Features.Auth;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace FAME.Modules.Identity.Features.Profile;

// ═══════════════════════════════════════════════════════
// UPDATE PROFILE
// ═══════════════════════════════════════════════════════

public sealed record UpdateProfileRequest(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? City,
    string? Country,
    string? Institution,
    string? ExamTrackPreference,
    DateTimeOffset? DateOfBirth);

public sealed record UpdateProfileCommand(Guid UserId, UpdateProfileRequest Request)
    : IRequest<Result<UserDto>>;

public sealed class UpdateProfileHandler(
    UserManager<ApplicationUser> userManager,
    ILogger<UpdateProfileHandler> logger)
    : IRequestHandler<UpdateProfileCommand, Result<UserDto>>
{
    public async Task<Result<UserDto>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(command.UserId.ToString());
        if (user is null)
            return Error.NotFound("User", command.UserId);

        var req = command.Request;
        user.FirstName = req.FirstName;
        user.LastName = req.LastName;
        user.PhoneNumber = req.PhoneNumber;
        user.City = req.City;
        user.Country = req.Country;
        user.Institution = req.Institution;
        user.ExamTrackPreference = req.ExamTrackPreference;
        user.DateOfBirth = req.DateOfBirth;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return Error.Validation(string.Join("; ", result.Errors.Select(e => e.Description)));

        var roles = await userManager.GetRolesAsync(user);
        logger.LogProfileUpdated(user.Email!, user.Id);

        return new UserDto(user.Id, user.Email!, user.FirstName, user.LastName,
            user.FullName, user.AvatarUrl, roles, user.IsOnboarded);
    }
}

// ═══════════════════════════════════════════════════════
// CHANGE PASSWORD
// ═══════════════════════════════════════════════════════

public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword)
    : IRequest<Result<MessageResponse>>;

public sealed class ChangePasswordHandler(
    UserManager<ApplicationUser> userManager,
    ILogger<ChangePasswordHandler> logger)
    : IRequestHandler<ChangePasswordCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(command.UserId.ToString());
        if (user is null)
            return Error.NotFound("User", command.UserId);

        var result = await userManager.ChangePasswordAsync(user, command.CurrentPassword, command.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            return Error.Validation(errors);
        }

        logger.LogPasswordChanged(user.Email!, user.Id);
        return new MessageResponse("Password changed successfully.");
    }
}

// ═══════════════════════════════════════════════════════
// UPLOAD AVATAR
// ═══════════════════════════════════════════════════════

public sealed record UploadAvatarCommand(Guid UserId, Stream FileStream, string FileName, string ContentType, long FileSize)
    : IRequest<Result<UserDto>>;

public sealed class UploadAvatarHandler(
    UserManager<ApplicationUser> userManager,
    IStorageService storage,
    ILogger<UploadAvatarHandler> logger)
    : IRequestHandler<UploadAvatarCommand, Result<UserDto>>
{
    private static readonly HashSet<string> AllowedTypes = ["image/jpeg", "image/png", "image/webp", "image/gif"];
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public async Task<Result<UserDto>> Handle(UploadAvatarCommand command, CancellationToken cancellationToken)
    {
        if (command.FileSize > MaxFileSize)
            return Error.Validation("Avatar file must be smaller than 5 MB.");

        if (!AllowedTypes.Contains(command.ContentType.ToLowerInvariant()))
            return Error.Validation("Avatar must be a JPEG, PNG, WebP, or GIF image.");

        var user = await userManager.FindByIdAsync(command.UserId.ToString());
        if (user is null)
            return Error.NotFound("User", command.UserId);

        // Delete old avatar if exists
        if (!string.IsNullOrEmpty(user.AvatarUrl))
        {
            try { await storage.DeleteAsync(user.AvatarUrl, cancellationToken); }
            catch { /* Ignore deletion errors for old avatar */ }
        }

        var extension = Path.GetExtension(command.FileName);
        var key = $"avatars/{command.UserId}{extension}";

        await storage.UploadAsync(key, command.FileStream, command.ContentType, cancellationToken);
        var publicUrl = storage.GetPublicUrl(key);

        user.AvatarUrl = publicUrl;
        await userManager.UpdateAsync(user);

        var roles = await userManager.GetRolesAsync(user);
        logger.LogAvatarUploaded(user.Email!, user.Id);

        return new UserDto(user.Id, user.Email!, user.FirstName, user.LastName,
            user.FullName, user.AvatarUrl, roles, user.IsOnboarded);
    }
}

// ═══════════════════════════════════════════════════════
// DELETE ACCOUNT (soft-delete)
// ═══════════════════════════════════════════════════════

public sealed record DeactivateAccountCommand(Guid UserId) : IRequest<Result<MessageResponse>>;

public sealed class DeactivateAccountHandler(
    UserManager<ApplicationUser> userManager,
    ILogger<DeactivateAccountHandler> logger)
    : IRequestHandler<DeactivateAccountCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(DeactivateAccountCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(command.UserId.ToString());
        if (user is null)
            return Error.NotFound("User", command.UserId);

        user.IsActive = false;
        await userManager.UpdateAsync(user);

        logger.LogAccountDeactivated(user.Email!, user.Id);
        return new MessageResponse("Account deactivated successfully.");
    }
}

// ═══════════════════════════════════════════════════════
// Log messages
// ═══════════════════════════════════════════════════════

internal static partial class ProfileLogMessages
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Profile updated: {Email} (ID: {UserId})")]
    public static partial void LogProfileUpdated(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Password changed: {Email} (ID: {UserId})")]
    public static partial void LogPasswordChanged(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Avatar uploaded: {Email} (ID: {UserId})")]
    public static partial void LogAvatarUploaded(this ILogger logger, string email, Guid userId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Account deactivated: {Email} (ID: {UserId})")]
    public static partial void LogAccountDeactivated(this ILogger logger, string email, Guid userId);
}