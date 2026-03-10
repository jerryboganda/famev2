using FAME.Modules.Content.Features;
using FAME.Modules.Content.Features.Faqs;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Content.Endpoints;

public static class FaqEndpoints
{
    public static void MapFaqEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/faqs").WithTags("FAQs");

        // Public: list published FAQs
        group.MapGet("/", async (bool? publishedOnly, string? category, ISender sender) =>
        {
            var result = await sender.Send(
                new ListFaqsQuery(publishedOnly ?? true, category));
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetFaqQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/", async (CreateFaqRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreateFaqCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/faqs/{result.Value.Id}", result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPut("/{id:guid}", async (Guid id, UpdateFaqRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateFaqCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/publish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new PublishFaqCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapPost("/{id:guid}/unpublish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new UnpublishFaqCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteFaqCommand(id));
            return result.IsSuccess
                ? Results.NoContent()
                : PageEndpoints.MapError(result.Error);
        }).RequireAuthorization("ContentManagerPolicy");
    }
}
