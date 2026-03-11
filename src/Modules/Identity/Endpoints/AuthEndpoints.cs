using FAME.Modules.Identity.Features.Auth;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Identity.Endpoints;

/// <summary>
/// Maps authentication-related Minimal API endpoints.
/// POST /api/auth/register
/// POST /api/auth/login
/// POST /api/auth/refresh
/// POST /api/auth/logout
/// GET  /api/auth/me
/// </summary>
public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/register", Register)
            .AllowAnonymous()
            .WithName("Register")
            .Produces<AuthResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status409Conflict);

        group.MapPost("/login", Login)
            .AllowAnonymous()
            .WithName("Login")
            .Produces<AuthResponse>()
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapPost("/refresh", Refresh)
            .AllowAnonymous()
            .WithName("RefreshToken")
            .Produces<AuthResponse>()
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/me", GetMe)
            .RequireAuthorization()
            .WithName("GetCurrentUser")
            .Produces<UserDto>();

        group.MapPost("/forgot-password", ForgotPassword)
            .AllowAnonymous()
            .WithName("ForgotPassword")
            .Produces<MessageResponse>()
            .ProducesValidationProblem();

        group.MapPost("/reset-password", ResetPassword)
            .AllowAnonymous()
            .WithName("ResetPassword")
            .Produces<MessageResponse>()
            .ProducesValidationProblem();

        return app;
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        IMediator mediator,
        IValidator<RegisterRequest> validator,
        HttpContext httpContext)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString();
        var result = await mediator.Send(new RegisterCommand(request, ip));

        return result.Match(
            success => Results.Created("/api/auth/me", success),
            error => error.Code switch
            {
                "Conflict" => Results.Conflict(new { error.Code, error.Message }),
                "Validation" => Results.BadRequest(new { error.Code, error.Message }),
                _ => Results.Problem(error.Message, statusCode: 500)
            });
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        IMediator mediator,
        IValidator<LoginRequest> validator,
        HttpContext httpContext)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString();
        var result = await mediator.Send(new LoginCommand(request, ip));

        return result.Match(
            success => Results.Ok(success),
            error => error.Code switch
            {
                "Unauthorized" => Results.Unauthorized(),
                "Forbidden" => Results.Problem(error.Message, statusCode: 403),
                _ => Results.Problem(error.Message, statusCode: 500)
            });
    }

    private static async Task<IResult> Refresh(
        RefreshTokenRequest request,
        IMediator mediator,
        IValidator<RefreshTokenRequest> validator,
        HttpContext httpContext)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString();
        var result = await mediator.Send(new RefreshTokenCommand(request, ip));

        return result.Match(
            success => Results.Ok(success),
            error => Results.Unauthorized());
    }

    private static async Task<IResult> GetMe(
        HttpContext httpContext,
        Microsoft.AspNetCore.Identity.UserManager<FAME.Infrastructure.Persistence.ApplicationUser> userManager)
    {
        var userId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId is null || !Guid.TryParse(userId, out var id))
        {
            return Results.Unauthorized();
        }

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return Results.Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(user);

        return Results.Ok(new UserDto(
            user.Id, user.Email!, user.FirstName, user.LastName,
            user.FullName, user.AvatarUrl, roles, user.IsOnboarded));
    }

    private static async Task<IResult> ForgotPassword(
        ForgotPasswordRequest request,
        IMediator mediator,
        IValidator<ForgotPasswordRequest> validator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new ForgotPasswordCommand(request));
        return result.Match(
            success => Results.Ok(success),
            error => Results.BadRequest(new { error.Code, error.Message }));
    }

    private static async Task<IResult> ResetPassword(
        ResetPasswordRequest request,
        IMediator mediator,
        IValidator<ResetPasswordRequest> validator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new ResetPasswordCommand(request));
        return result.Match(
            success => Results.Ok(success),
            error => Results.BadRequest(new { error.Code, error.Message }));
    }
}
