using System.Security.Claims;
using FAME.Modules.Identity.Features.Auth;
using FAME.Modules.Identity.Features.Profile;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Identity.Endpoints;

public static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile")
            .WithTags("Profile")
            .RequireAuthorization();

        group.MapPut("/", UpdateProfile)
            .WithName("UpdateProfile")
            .Produces<UserDto>()
            .ProducesValidationProblem();

        group.MapPost("/change-password", ChangePassword)
            .WithName("ChangePassword")
            .Produces<MessageResponse>()
            .ProducesValidationProblem();

        group.MapPost("/avatar", UploadAvatar)
            .WithName("UploadAvatar")
            .Produces<UserDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .DisableAntiforgery()
            .Accepts<IFormFile>("multipart/form-data");

        group.MapPost("/deactivate", DeactivateAccount)
            .WithName("DeactivateAccount")
            .Produces<MessageResponse>();

        return app;
    }

    private static Guid GetUserId(HttpContext ctx) =>
        Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static async Task<IResult> UpdateProfile(
        UpdateProfileRequest request,
        IValidator<UpdateProfileRequest> validator,
        IMediator mediator,
        HttpContext ctx)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new UpdateProfileCommand(GetUserId(ctx), request));
        return result.Match(
            success => Results.Ok(success),
            error => error.Code switch
            {
                "NotFound" => Results.NotFound(new { error.Code, error.Message }),
                "Validation" => Results.BadRequest(new { error.Code, error.Message }),
                _ => Results.Problem(error.Message, statusCode: 500)
            });
    }

    private static async Task<IResult> ChangePassword(
        ChangePasswordRequest request,
        IValidator<ChangePasswordRequest> validator,
        IMediator mediator,
        HttpContext ctx)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new ChangePasswordCommand(
            GetUserId(ctx), request.CurrentPassword, request.NewPassword));
        return result.Match(
            success => Results.Ok(success),
            error => error.Code switch
            {
                "NotFound" => Results.NotFound(new { error.Code, error.Message }),
                "Validation" => Results.BadRequest(new { error.Code, error.Message }),
                _ => Results.Problem(error.Message, statusCode: 500)
            });
    }

    private static async Task<IResult> UploadAvatar(
        IFormFile file,
        IMediator mediator,
        HttpContext ctx)
    {
        if (file.Length == 0)
            return Results.Problem("File is empty.", statusCode: 400);

        using var stream = file.OpenReadStream();
        var result = await mediator.Send(new UploadAvatarCommand(
            GetUserId(ctx), stream, file.FileName, file.ContentType, file.Length));

        return result.Match(
            success => Results.Ok(success),
            error => error.Code switch
            {
                "NotFound" => Results.NotFound(new { error.Code, error.Message }),
                "Validation" => Results.BadRequest(new { error.Code, error.Message }),
                _ => Results.Problem(error.Message, statusCode: 500)
            });
    }

    private static async Task<IResult> DeactivateAccount(
        IMediator mediator,
        HttpContext ctx)
    {
        var result = await mediator.Send(new DeactivateAccountCommand(GetUserId(ctx)));
        return result.Match(
            success => Results.Ok(success),
            error => Results.Problem(error.Message, statusCode: 500));
    }
}