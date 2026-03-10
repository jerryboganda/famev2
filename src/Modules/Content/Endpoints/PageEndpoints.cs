using FAME.Modules.Content.Features;
using FAME.Modules.Content.Features.Pages;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Content.Endpoints;

public static class PageEndpoints
{
    public static void MapPageEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pages").WithTags("CMS Pages");

        // Public: list published pages
        group.MapGet("/", async (bool? publishedOnly, ISender sender) =>
        {
            var result = await sender.Send(new ListPagesQuery(publishedOnly ?? true));
            return Results.Ok(result);
        });

        // Public: get page by slug
        group.MapGet("/slug/{slug}", async (string slug, ISender sender) =>
        {
            var result = await sender.Send(new GetPageBySlugQuery(slug));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetPageQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/", async (CreatePageRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreatePageCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/pages/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPut("/{id:guid}", async (Guid id, UpdatePageRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdatePageCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/publish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new PublishPageCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/unpublish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new UnpublishPageCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/archive", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ArchivePageCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeletePageCommand(id));
            return result.IsSuccess
                ? Results.NoContent()
                : MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");
    }

    internal static IResult MapError(FAME.SharedKernel.Domain.Error error)
    {
        if (error.Code == "Validation") return Results.BadRequest(new { error = error.Message });
        if (error.Code == "Conflict") return Results.Conflict(new { error = error.Message });
        if (error.Code.EndsWith(".NotFound", StringComparison.Ordinal)) return Results.NotFound(new { error = error.Message });
        return Results.UnprocessableEntity(new { error = error.Message });
    }
}
