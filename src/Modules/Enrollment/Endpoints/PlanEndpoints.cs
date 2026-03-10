using FAME.Modules.Enrollment.Features.Plans;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Enrollment.Endpoints;

public static class PlanEndpoints
{
    public static void MapPlanEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/plans").WithTags("Subscription Plans");

        group.MapGet("/", async (bool? includeInactive, ISender sender) =>
        {
            var result = await sender.Send(new ListPlansQuery(includeInactive ?? false));
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetPlanQuery(id));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        });

        group.MapPost("/", async (Features.CreatePlanRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreatePlanCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/plans/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPut("/{id:guid}", async (Guid id, Features.UpdatePlanRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdatePlanCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeletePlanCommand(id));
            return result.IsSuccess ? Results.NoContent() : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");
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
