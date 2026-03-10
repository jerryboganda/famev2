using FAME.Modules.Communication.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Communication;

/// <summary>
/// Notifications, announcements, support tickets, email logs.
/// Module registration entry point.
/// </summary>
public static class CommunicationModule
{
    public static IServiceCollection AddCommunicationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register this module's assembly for EF Core configuration discovery
        services.AddSingleton(new ModuleAssemblyMarker(typeof(CommunicationModule).Assembly));

        // FluentValidation validators from this assembly
        services.AddValidatorsFromAssembly(typeof(CommunicationModule).Assembly);

        return services;
    }

    /// <summary>
    /// Maps Communication module Minimal API endpoints.
    /// Called from Program.cs after app.Build().
    /// </summary>
    public static IEndpointRouteBuilder MapCommunicationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapNotificationEndpoints();
        app.MapAnnouncementEndpoints();
        app.MapTicketEndpoints();
        return app;
    }
}
