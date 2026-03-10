using FAME.Infrastructure.Persistence;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Admin.Features.Users;

// ── Queries ────────────────────────────────────────────────

public sealed record ListUsersQuery(string? Search, string? Role, int Take = 50)
    : IRequest<List<UserSummaryDto>>;

public sealed record GetUserQuery(string UserId) : IRequest<Result<UserSummaryDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record AssignRoleCommand(AssignRoleRequest Request)
    : IRequest<Result<MessageResponse>>;

public sealed record RemoveRoleCommand(RemoveRoleRequest Request)
    : IRequest<Result<MessageResponse>>;

public sealed record LockUserCommand(string UserId) : IRequest<Result<MessageResponse>>;
public sealed record UnlockUserCommand(string UserId) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListUsersHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<ListUsersQuery, List<UserSummaryDto>>
{
    public async Task<List<UserSummaryDto>> Handle(ListUsersQuery request, CancellationToken ct)
    {
        var query = userManager.Users.AsNoTracking();

        if (!string.IsNullOrEmpty(request.Search))
        {
#pragma warning disable CA1862
            query = query.Where(u =>
                u.Email!.Contains(request.Search) ||
                (u.UserName != null && u.UserName.Contains(request.Search)));
#pragma warning restore CA1862
        }

        var users = await query
            .OrderBy(u => u.Email)
            .Take(request.Take)
            .ToListAsync(ct);

        var result = new List<UserSummaryDto>();
        foreach (var u in users)
        {
            var roles = await userManager.GetRolesAsync(u);
            if (!string.IsNullOrEmpty(request.Role) &&
                !roles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
                continue;

            result.Add(new UserSummaryDto(
                u.Id.ToString(), u.Email!, u.UserName,
                u.EmailConfirmed, u.LockoutEnabled,
                u.LockoutEnd, [.. roles]));
        }

        return result;
    }
}

internal sealed class GetUserHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<GetUserQuery, Result<UserSummaryDto>>
{
    public async Task<Result<UserSummaryDto>> Handle(GetUserQuery request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return Result<UserSummaryDto>.Failure(Error.NotFound("User", request.UserId));

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserSummaryDto>.Success(new UserSummaryDto(
            user.Id.ToString(), user.Email!, user.UserName,
            user.EmailConfirmed, user.LockoutEnabled,
            user.LockoutEnd, [.. roles]));
    }
}

internal sealed class AssignRoleHandler(UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager)
    : IRequestHandler<AssignRoleCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(AssignRoleCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.Request.UserId);
        if (user is null)
            return Result<MessageResponse>.Failure(Error.NotFound("User", request.Request.UserId));

        if (!await roleManager.RoleExistsAsync(request.Request.Role))
            return Result<MessageResponse>.Failure(
                Error.Validation($"Role '{request.Request.Role}' does not exist."));

        var result = await userManager.AddToRoleAsync(user, request.Request.Role);
        return result.Succeeded
            ? Result<MessageResponse>.Success(new MessageResponse($"Role '{request.Request.Role}' assigned."))
            : Result<MessageResponse>.Failure(Error.Validation(string.Join("; ", result.Errors.Select(e => e.Description))));
    }
}

internal sealed class RemoveRoleHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<RemoveRoleCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(RemoveRoleCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.Request.UserId);
        if (user is null)
            return Result<MessageResponse>.Failure(Error.NotFound("User", request.Request.UserId));

        var result = await userManager.RemoveFromRoleAsync(user, request.Request.Role);
        return result.Succeeded
            ? Result<MessageResponse>.Success(new MessageResponse($"Role '{request.Request.Role}' removed."))
            : Result<MessageResponse>.Failure(Error.Validation(string.Join("; ", result.Errors.Select(e => e.Description))));
    }
}

internal sealed class LockUserHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<LockUserCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(LockUserCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return Result<MessageResponse>.Failure(Error.NotFound("User", request.UserId));

        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));

        return Result<MessageResponse>.Success(new MessageResponse("User locked."));
    }
}

internal sealed class UnlockUserHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<UnlockUserCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(UnlockUserCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return Result<MessageResponse>.Failure(Error.NotFound("User", request.UserId));

        await userManager.SetLockoutEndDateAsync(user, null);

        return Result<MessageResponse>.Success(new MessageResponse("User unlocked."));
    }
}
