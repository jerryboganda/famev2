using FAME.SharedKernel.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FAME.Infrastructure.Persistence;

/// <summary>
/// The single EF Core DbContext for the entire application.
/// Module-specific configurations are registered via IEntityTypeConfiguration.
/// Includes ASP.NET Core Identity tables.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IEnumerable<System.Reflection.Assembly> _moduleAssemblies;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IEnumerable<ModuleAssemblyMarker>? moduleMarkers = null)
        : base(options)
    {
        _moduleAssemblies = moduleMarkers?.Select(m => m.Assembly).ToList()
            ?? [];
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply IEntityTypeConfiguration from this assembly
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Apply IEntityTypeConfiguration from all registered module assemblies
        foreach (var assembly in _moduleAssemblies)
        {
            builder.ApplyConfigurationsFromAssembly(assembly);
        }

        // Global query filter for soft-deletable entities
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(SoftDeletableEntity).IsAssignableFrom(entityType.ClrType))
            {
                builder.Entity(entityType.ClrType)
                    .HasQueryFilter(
                        GenerateSoftDeleteFilter(entityType.ClrType));
            }
        }

        // Customize Identity table names to use lowercase with underscores (PostgreSQL convention)
        builder.Entity<ApplicationUser>(b => b.ToTable("users"));
        builder.Entity<IdentityRole<Guid>>(b => b.ToTable("roles"));
        builder.Entity<IdentityUserRole<Guid>>(b => b.ToTable("user_roles"));
        builder.Entity<IdentityUserClaim<Guid>>(b => b.ToTable("user_claims"));
        builder.Entity<IdentityUserLogin<Guid>>(b => b.ToTable("user_logins"));
        builder.Entity<IdentityUserToken<Guid>>(b => b.ToTable("user_tokens"));
        builder.Entity<IdentityRoleClaim<Guid>>(b => b.ToTable("role_claims"));
    }

    /// <summary>
    /// Generates a lambda expression: entity => !((SoftDeletableEntity)entity).IsDeleted
    /// </summary>
    private static System.Linq.Expressions.LambdaExpression GenerateSoftDeleteFilter(Type entityType)
    {
        var parameter = System.Linq.Expressions.Expression.Parameter(entityType, "e");
        var isDeletedProperty = System.Linq.Expressions.Expression.Property(parameter, nameof(SoftDeletableEntity.IsDeleted));
        var notDeleted = System.Linq.Expressions.Expression.Not(isDeletedProperty);
        return System.Linq.Expressions.Expression.Lambda(notDeleted, parameter);
    }
}

/// <summary>
/// The application user entity. Extends ASP.NET Core Identity with FAME-specific properties.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }

    public string? PhoneNumber2 { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public string? Institution { get; set; }

    public string? ExamTrackPreference { get; set; }

    public DateTimeOffset? DateOfBirth { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastLoginAt { get; set; }

    public bool IsOnboarded { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>V1 user ID (GUID string) for migration mapping. Null for V2-native users.</summary>
    public string? V1UserId { get; set; }

    /// <summary>V1 password hash for dual-hash migration. Cleared after first V2 login.</summary>
    public string? V1PasswordHash { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
