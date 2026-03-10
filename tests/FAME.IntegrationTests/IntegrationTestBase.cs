using FAME.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FAME.IntegrationTests;

/// <summary>
/// Base class for integration tests. Provides a pre-configured <see cref="HttpClient"/>
/// and access to the service provider for resolving scoped services.
/// </summary>
[Collection("IntegrationTests")]
public abstract class IntegrationTestBase : IClassFixture<FameWebApplicationFactory>, IAsyncLifetime
{
    protected FameWebApplicationFactory Factory { get; }
    protected HttpClient Client { get; }

    protected IntegrationTestBase(FameWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    /// <summary>
    /// Ensures the database is created and migrated before each test class.
    /// </summary>
    public virtual async Task InitializeAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public virtual Task DisposeAsync() => Task.CompletedTask;

    /// <summary>
    /// Helper to run a scoped action against the DI container.
    /// </summary>
    protected async Task ExecuteScoped(Func<IServiceProvider, Task> action)
    {
        using var scope = Factory.Services.CreateScope();
        await action(scope.ServiceProvider);
    }

    /// <summary>
    /// Helper to run a scoped function against the DI container.
    /// </summary>
    protected async Task<T> ExecuteScoped<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = Factory.Services.CreateScope();
        return await action(scope.ServiceProvider);
    }
}
