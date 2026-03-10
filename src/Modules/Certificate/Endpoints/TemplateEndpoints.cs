using FAME.Modules.Certificate.Features;
using FAME.Modules.Certificate.Features.Templates;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Certificate.Endpoints;

public static class TemplateEndpoints
{
    public static void MapTemplateEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/certificate-templates")
            .WithTags("Certificate Templates")
            .RequireAuthorization("AdminPolicy");

        group.MapGet("/", async (bool? includeInactive, ISender sender) =>
        {
            var result = await sender.Send(new ListTemplatesQuery(includeInactive ?? false));
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetTemplateQuery(id));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        });

        group.MapPost("/", async (CreateTemplateRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreateTemplateCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/certificate-templates/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateTemplateRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateTemplateCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        });

        group.MapPost("/{id:guid}/activate", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ActivateTemplateCommand(id));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        });

        group.MapPost("/{id:guid}/deactivate", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeactivateTemplateCommand(id));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        });

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteTemplateCommand(id));
            return result.IsSuccess ? Results.NoContent() : MapError(result.Error);
        });
    }

    internal static IResult MapError(Error error)
    {
        return error.Code switch
        {
            "Validation" => Results.Problem(error.Message, statusCode: 400),
            "Unauthorized" => Results.Problem(error.Message, statusCode: 401),
            "Forbidden" => Results.Problem(error.Message, statusCode: 403),
            "Conflict" => Results.Problem(error.Message, statusCode: 409),
            _ when error.Code.EndsWith(".NotFound", StringComparison.Ordinal)
                => Results.Problem(error.Message, statusCode: 404),
            _ => Results.Problem(error.Message, statusCode: 500)
        };
    }
}
