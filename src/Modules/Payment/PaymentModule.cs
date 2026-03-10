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
        // Register module-specific services here
        // services.AddScoped<ISomeService, SomeService>();

        return services;
    }
}
