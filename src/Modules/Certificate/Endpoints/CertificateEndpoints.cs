using System.Security.Claims;
using FAME.Modules.Certificate.Features;
using FAME.Modules.Certificate.Features.Certificates;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Certificate.Endpoints;

public static class CertificateEndpoints
{
    public static void MapCertificateIssuanceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/certificates").WithTags("Certificates");

        // Public: verify certificate by code
        group.MapGet("/verify/{code}", async (string code, ISender sender) =>
        {
            var result = await sender.Send(new VerifyCertificateQuery(code));
            return Results.Ok(result);
        });

        // Student: my certificates
        group.MapGet("/my", async (ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new ListMyCertificatesQuery(studentId));
            return Results.Ok(result);
        }).RequireAuthorization();

        // Get specific certificate
        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetCertificateQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : TemplateEndpoints.MapError(result.Error);
        }).RequireAuthorization();

        // Admin: list all certificates
        group.MapGet("/", async (Guid? studentId, int? pageSize, int? skip, ISender sender) =>
        {
            var result = await sender.Send(
                new ListAllCertificatesQuery(studentId, pageSize ?? 50, skip ?? 0));
            return Results.Ok(result);
        }).RequireAuthorization("AdminPolicy");

        // Admin: issue certificate
        group.MapPost("/", async (IssueCertificateRequest request, ISender sender) =>
        {
            var result = await sender.Send(new IssueCertificateCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/certificates/{result.Value.Id}", result.Value)
                : TemplateEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        // Admin: revoke certificate
        group.MapPost("/{id:guid}/revoke", async (
            Guid id, RevokeCertificateRequest request, ISender sender) =>
        {
            var result = await sender.Send(new RevokeCertificateCommand(id, request.Reason));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : TemplateEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");
    }
}
