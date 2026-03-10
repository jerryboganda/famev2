using FAME.Modules.Content.Features;
using FAME.Modules.Content.Features.Blog;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace FAME.Modules.Content.Endpoints;

public static class BlogEndpoints
{
    public static void MapBlogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/blog").WithTags("Blog");

        // Public: list published blog posts
        group.MapGet("/", async (bool? publishedOnly, string? tag, ISender sender) =>
        {
            var result = await sender.Send(
                new ListBlogPostsQuery(publishedOnly ?? true, tag));
            return Results.Ok(result);
        });

        // Public: get blog post by slug
        group.MapGet("/slug/{slug}", async (string slug, ISender sender) =>
        {
            var result = await sender.Send(new GetBlogPostBySlugQuery(slug));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetBlogPostQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/", async (CreateBlogPostRequest request,
            ClaimsPrincipal user, ISender sender) =>
        {
            var result = await sender.Send(new CreateBlogPostCommand(request, user));
            return result.IsSuccess
                ? Results.Created($"/api/blog/{result.Value.Id}", result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPut("/{id:guid}", async (Guid id, UpdateBlogPostRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateBlogPostCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/publish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new PublishBlogPostCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/unpublish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new UnpublishBlogPostCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/archive", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ArchiveBlogPostCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteBlogPostCommand(id));
            return result.IsSuccess
                ? Results.NoContent()
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");
    }
}
