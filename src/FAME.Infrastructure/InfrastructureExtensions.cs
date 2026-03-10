using FAME.Infrastructure.Caching;
using FAME.Infrastructure.Email;
using FAME.Infrastructure.Jobs;
using FAME.Infrastructure.Logging;
using FAME.Infrastructure.Persistence;
using FAME.Infrastructure.Persistence.Interceptors;
using FAME.Infrastructure.Search;
using FAME.Infrastructure.Storage;
using Hangfire;
using Hangfire.PostgreSql;
using Meilisearch;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

namespace FAME.Infrastructure;

/// <summary>
/// Central registration for all infrastructure services.
/// Called from the API host's Program.cs.
/// </summary>
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // --- EF Core + PostgreSQL ---
        services.AddScoped<AuditableEntityInterceptor>();
        services.AddScoped<DomainEventInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    npgsqlOptions.EnableRetryOnFailure(3);
                });

            options.AddInterceptors(
                sp.GetRequiredService<AuditableEntityInterceptor>(),
                sp.GetRequiredService<DomainEventInterceptor>());

            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        // --- ASP.NET Core Identity ---
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            // Password policy
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;

            // Lockout
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User
            options.User.RequireUniqueEmail = true;

            // Sign-in
            options.SignIn.RequireConfirmedEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // --- Redis Cache ---
        var redisConnection = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
            options.InstanceName = "fame:";
        });

        // Register IConnectionMultiplexer for cache prefix deletion
        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(redisConnection));

        services.AddSingleton<ICacheService>(sp =>
            new RedisCacheService(
                sp.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>(),
                sp.GetRequiredService<IConnectionMultiplexer>(),
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<RedisCacheService>>(),
                "fame:"));

        // --- Email ---
        if (environment.IsDevelopment())
        {
            services.AddSingleton<IEmailService, DevelopmentEmailService>();
        }
        else
        {
            services.Configure<BrevoEmailOptions>(configuration.GetSection(BrevoEmailOptions.SectionName));
            services.AddSingleton<IEmailService, BrevoEmailService>();
        }

        // --- Storage ---
        if (environment.IsDevelopment())
        {
            services.AddSingleton<IStorageService>(new LocalStorageService());
        }
        else
        {
            services.Configure<S3StorageOptions>(configuration.GetSection(S3StorageOptions.SectionName));
            services.AddSingleton<IStorageService, S3StorageService>();
        }

        // --- Search (Meilisearch) ---
        if (environment.IsDevelopment())
        {
            services.AddSingleton<ISearchService, DevelopmentSearchService>();
        }
        else
        {
            var meiliUrl = configuration["Meilisearch:Url"] ?? "http://localhost:7700";
            var meiliKey = configuration["Meilisearch:ApiKey"] ?? string.Empty;
            services.AddSingleton(new MeilisearchClient(meiliUrl, meiliKey));
            services.AddSingleton<ISearchService, MeilisearchService>();
        }

        // --- Background Jobs (Hangfire) ---
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddHangfire(config =>
            {
                config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(opts =>
                        opts.UseNpgsqlConnection(connectionString));
            });

            services.AddHangfireServer(options =>
            {
                options.WorkerCount = environment.IsDevelopment() ? 1 : 2;
                options.Queues = ["default", "email", "search"];
            });
        }

        services.AddSingleton<IJobService, HangfireJobService>();

        // --- Background Job workers (scoped services) ---
        services.AddScoped<TokenCleanupJob>();
        services.AddScoped<EnrollmentExpiryJob>();
        services.AddScoped<SearchIndexRebuildJob>();
        services.AddScoped<CacheMaintenanceJob>();
        services.AddScoped<EmailDispatchJob>();
        services.AddScoped<AnnouncementNotificationJob>();

        // --- Logging ---
        services.AddFameLogging();

        return services;
    }
}
