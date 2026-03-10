using FAME.Modules.Payment.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Payment;

/// <summary>
/// Packages, checkout, JazzCash, Easypaisa, Stripe, coupons, invoices.
/// Module registration entry point.
/// </summary>
public static class PaymentModule
{
    public static IServiceCollection AddPaymentModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register this module's assembly for EF Core configuration discovery
        services.AddSingleton(new ModuleAssemblyMarker(typeof(PaymentModule).Assembly));

        // FluentValidation validators from this assembly
        services.AddValidatorsFromAssembly(typeof(PaymentModule).Assembly);

        return services;
    }

    /// <summary>
    /// Maps Payment module Minimal API endpoints.
    /// Called from Program.cs after app.Build().
    /// </summary>
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapOrderEndpoints();
        app.MapCouponEndpoints();
        return app;
    }
}
