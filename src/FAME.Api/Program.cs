using System.Threading.RateLimiting;
using FAME.Api;
using FAME.Api.Hubs;
using FAME.Api.Services;
using FAME.Infrastructure.Notifications;
using FAME.Infrastructure;
using FAME.Infrastructure.Jobs;
using FAME.Infrastructure.Logging;
using FAME.Infrastructure.Persistence;
using FAME.Infrastructure.Persistence.Interceptors;
using FAME.Infrastructure.Search;
using FAME.Modules.Admin;
using FAME.Modules.Ambassador;
using FAME.Modules.Analytics;
using FAME.Modules.Assessment;
using FAME.Modules.Catalog;
using FAME.Modules.Certificate;
using FAME.Modules.Communication;
using FAME.Modules.Content;
using FAME.Modules.Enrollment;
using FAME.Modules.Identity;
using FAME.Modules.Payment;
using FAME.SharedKernel.Extensions;
using Hangfire;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Serilog;

// ============================================================
// FAME v2 — API Host (Composition Root)
// ============================================================

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting FAME v2 API...");

    var builder = WebApplication.CreateBuilder(args);

    // --- Serilog ---
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithEnvironmentName()
            .Enrich.WithThreadId()
            .WriteTo.Console()
            .WriteTo.Seq(context.Configuration["Seq:Url"] ?? "http://localhost:5341");
    });

    // --- Core Services ---
    builder.Services.AddSharedKernel();
    builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

    // --- CurrentUser from HttpContext ---
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();

    // --- Feature Modules ---
    builder.Services.AddIdentityModule(builder.Configuration);
    builder.Services.AddCatalogModule(builder.Configuration);
    builder.Services.AddAssessmentModule(builder.Configuration);
    builder.Services.AddEnrollmentModule(builder.Configuration);
    builder.Services.AddPaymentModule(builder.Configuration);
    builder.Services.AddCommunicationModule(builder.Configuration);
    builder.Services.AddCertificateModule(builder.Configuration);
    builder.Services.AddAmbassadorModule(builder.Configuration);
    builder.Services.AddContentModule(builder.Configuration);
    builder.Services.AddAnalyticsModule(builder.Configuration);
    builder.Services.AddAdminModule(builder.Configuration);

    // --- MediatR (scans all module assemblies) ---
    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssemblies(
            typeof(IdentityModule).Assembly,
            typeof(CatalogModule).Assembly,
            typeof(AssessmentModule).Assembly,
            typeof(EnrollmentModule).Assembly,
            typeof(PaymentModule).Assembly,
            typeof(CommunicationModule).Assembly,
            typeof(CertificateModule).Assembly,
            typeof(AmbassadorModule).Assembly,
            typeof(ContentModule).Assembly,
            typeof(AnalyticsModule).Assembly,
            typeof(AdminModule).Assembly);
    });

    // --- API ---
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new()
        {
            Title = "FAME v2 API",
            Version = "v1",
            Description = "First Aid Made Easy — Medical Exam Preparation LMS"
        });
    });

    // --- CORS (configure for Next.js frontend) ---
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("FrontendPolicy", policy =>
        {
            var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>();
            if (origins is null || origins.Length == 0)
            {
                throw new InvalidOperationException(
                    "Cors:Origins must be configured. Add allowed origins to appsettings or environment variables.");
            }

            policy.WithOrigins(origins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });

    // --- Rate Limiting ---
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        // Auth endpoints: 5 requests per minute per IP (brute-force protection)
        options.AddPolicy("auth", context =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

        // Payment webhooks: 30 requests per minute per IP
        options.AddPolicy("webhooks", context =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 30,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

        // General API: 100 requests per minute per IP
        options.AddPolicy("api", context =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 100,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 2
                }));
    });

    // --- Health Checks ---
    // --- SignalR for real-time notifications ---
    builder.Services.AddSignalR();
    builder.Services.AddSingleton<INotificationPusher, SignalRNotificationPusher>();

    // --- Health Checks ---
    builder.Services.AddHealthChecks()
        .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!)
        .AddRedis(builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379");

    var app = builder.Build();

    // --- Middleware Pipeline ---
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // Security headers — must be early in pipeline
    app.UseMiddleware<SecurityHeadersMiddleware>();

    // Correlation ID
    app.UseMiddleware<CorrelationIdMiddleware>();

    // Rate limiting
    app.UseRateLimiter();

    app.UseSerilogRequestLogging(options =>
    {
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            if (httpContext.Items.TryGetValue("CorrelationId", out var correlationId)
                && correlationId is string cid)
            {
                diagnosticContext.Set("CorrelationId", cid);
            }
        };
    });

    app.UseCors("FrontendPolicy");
    app.UseAuthentication();
    app.UseAuthorization();

    // Hangfire dashboard (admin only in production, open in dev)
    app.MapHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = app.Environment.IsDevelopment()
            ? [new HangfireDevAuthFilter()]
            : [new HangfireAdminAuthFilter()],
        DashboardTitle = "FAME v2 — Background Jobs",
    });

    // --- Module endpoints ---
    app.MapIdentityEndpoints();
    app.MapCatalogEndpoints();
    app.MapAssessmentEndpoints();
    app.MapEnrollmentEndpoints();
    app.MapPaymentEndpoints();
    app.MapCommunicationEndpoints();
    app.MapCertificateEndpoints();
    app.MapContentEndpoints();
    app.MapAnalyticsEndpoints();
    app.MapAdminModuleEndpoints();
    app.MapAmbassadorModuleEndpoints();

    // --- Health endpoint ---
    app.MapHealthChecks("/health");

    // --- SignalR hubs ---
    app.MapHub<NotificationHub>("/hubs/notifications");

    // --- API info endpoint ---
    app.MapGet("/", () => Results.Ok(new
    {
        name = "FAME v2 API",
        version = "0.1.0",
        status = "running",
        timestamp = DateTimeOffset.UtcNow
    }));

    // --- Auto-migrate & seed in development ---
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        Log.Information("Database migrated successfully");

        await FAME.Modules.Identity.Services.IdentitySeeder.SeedAsync(app.Services);
        Log.Information("Identity seeding completed");
    }

    // --- Configure search indexes ---
    {
        using var scope = app.Services.CreateScope();
        var search = scope.ServiceProvider.GetRequiredService<ISearchService>();

        await search.ConfigureIndexAsync("courses", new IndexSettings
        {
            SearchableAttributes = ["title", "description", "slug"],
            FilterableAttributes = ["status", "examTrackId"],
            SortableAttributes = ["title", "createdAt"],
        });

        await search.ConfigureIndexAsync("questions", new IndexSettings
        {
            SearchableAttributes = ["text", "explanation"],
            FilterableAttributes = ["questionBankId", "difficulty"],
            SortableAttributes = ["createdAt"],
        });

        Log.Information("Search indexes configured");
    }

    // --- Register recurring jobs ---
    {
        var jobService = app.Services.GetRequiredService<IJobService>();
        RecurringJobs.RegisterAll(jobService);
        Log.Information("Recurring jobs registered");
    }

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "FAME v2 API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
