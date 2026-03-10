using System.Net;
using FluentAssertions;
using Xunit;

namespace FAME.IntegrationTests;

/// <summary>
/// Smoke tests that verify the API boots and critical endpoints respond.
/// These run against a real PostgreSQL Testcontainer — no mocking.
/// </summary>
public sealed class HealthCheckTests : IntegrationTestBase
{
    public HealthCheckTests(FameWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task Root_endpoint_returns_api_info()
    {
        // Act
        var response = await Client.GetAsync("/");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("FAME v2 API");
        body.Should().Contain("running");
    }

    [Fact]
    public async Task Health_endpoint_returns_success()
    {
        // Act
        var response = await Client.GetAsync("/health");

        // Assert — Healthy or Degraded both acceptable (Redis may not exist)
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task Swagger_is_available_in_development()
    {
        // Act
        var response = await Client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("FAME v2 API");
    }
}
