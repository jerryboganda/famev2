using FAME.Infrastructure.Persistence;
using FAME.SharedKernel.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FAME.Modules.Identity.Services;

/// <summary>
/// Seeds default roles and the initial SuperAdmin user on application startup.
/// Called from Program.cs after migrations.
/// </summary>
public static partial class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationUser>>();

        // --- Seed Roles ---
        foreach (var roleName in FameRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole<Guid>
                {
                    Id = Guid.CreateVersion7(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });

                if (result.Succeeded)
                {
                    LogRoleSeeded(logger, roleName);
                }
            }
        }

        // --- Seed SuperAdmin user ---
        const string adminEmail = "admin@firstaidmadeeasy.com.pk";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                Id = Guid.CreateVersion7(),
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true,
                IsActive = true,
                IsOnboarded = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var createResult = await userManager.CreateAsync(adminUser, "Admin@Fame2026!");
            if (createResult.Succeeded)
            {
                await userManager.AddToRolesAsync(adminUser, [FameRoles.SuperAdmin, FameRoles.Admin]);
                LogSuperAdminSeeded(logger, adminEmail);
            }
            else
            {
                LogSuperAdminFailed(logger,
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Seeded role: {Role}")]
    private static partial void LogRoleSeeded(ILogger logger, string role);

    [LoggerMessage(Level = LogLevel.Information, Message = "Seeded SuperAdmin user: {Email}")]
    private static partial void LogSuperAdminSeeded(ILogger logger, string email);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Failed to seed SuperAdmin: {Errors}")]
    private static partial void LogSuperAdminFailed(ILogger logger, string errors);
}
