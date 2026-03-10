using FAME.Modules.Catalog.Features.Media;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Catalog.Endpoints;

public static class MediaEndpoints
{
    public static IEndpointRouteBuilder MapMediaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/catalog/media")
            .WithTags("Media")
            .RequireAuthorization("ContentManagerPolicy")
            .DisableAntiforgery();

        group.MapPost("/upload", UploadMedia)
            .WithName("UploadCatalogMedia")
            .Produces<MediaUploadResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Accepts<IFormFile>("multipart/form-data");

        return app;
    }

    private static async Task<IResult> UploadMedia(
        IFormFile file,
        string? folder,
        IMediator mediator)
    {
        if (file.Length == 0)
        {
            return Results.Problem("File is empty.", statusCode: 400);
        }

        using var stream = file.OpenReadStream();

        var result = await mediator.Send(new UploadMediaCommand(
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            folder ?? "general"));

        return result.IsSuccess
            ? Results.Created($"/api/catalog/media/{result.Value.FileName}", result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }
}
