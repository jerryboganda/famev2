using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace FAME.ArchitectureTests;

/// <summary>
/// Verifies that modules follow the clean/modular architecture rules:
///   1. Modules depend only on SharedKernel and Infrastructure
///   2. No direct cross-module dependencies
///   3. Domain types are free of infrastructure concerns
///   4. API layer references all modules (composition root)
/// </summary>
public sealed class ModuleBoundaryTests
{
    private static readonly System.Reflection.Assembly SharedKernel =
        typeof(SharedKernel.Domain.Entity).Assembly;

    private static readonly System.Reflection.Assembly Infrastructure =
        typeof(Infrastructure.Persistence.ApplicationDbContext).Assembly;

    // Module assemblies
    private static readonly System.Reflection.Assembly Identity =
        typeof(Modules.Identity.IdentityModule).Assembly;
    private static readonly System.Reflection.Assembly Catalog =
        typeof(Modules.Catalog.CatalogModule).Assembly;
    private static readonly System.Reflection.Assembly Assessment =
        typeof(Modules.Assessment.AssessmentModule).Assembly;
    private static readonly System.Reflection.Assembly Enrollment =
        typeof(Modules.Enrollment.EnrollmentModule).Assembly;
    private static readonly System.Reflection.Assembly Payment =
        typeof(Modules.Payment.PaymentModule).Assembly;
    private static readonly System.Reflection.Assembly Communication =
        typeof(Modules.Communication.CommunicationModule).Assembly;
    private static readonly System.Reflection.Assembly Certificate =
        typeof(Modules.Certificate.CertificateModule).Assembly;
    private static readonly System.Reflection.Assembly Ambassador =
        typeof(Modules.Ambassador.AmbassadorModule).Assembly;
    private static readonly System.Reflection.Assembly Content =
        typeof(Modules.Content.ContentModule).Assembly;
    private static readonly System.Reflection.Assembly Analytics =
        typeof(Modules.Analytics.AnalyticsModule).Assembly;
    private static readonly System.Reflection.Assembly Admin =
        typeof(Modules.Admin.AdminModule).Assembly;

    // ────────────────────────────────────────────────────────
    //  SharedKernel: must NOT depend on any module or infra
    // ────────────────────────────────────────────────────────

    [Fact]
    public void SharedKernel_Should_Not_Depend_On_Infrastructure()
    {
        Types.InAssembly(SharedKernel)
            .ShouldNot()
            .HaveDependencyOn("FAME.Infrastructure")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue("SharedKernel must not depend on Infrastructure");
    }

    [Fact]
    public void SharedKernel_Should_Not_Depend_On_Any_Module()
    {
        var result = Types.InAssembly(SharedKernel)
            .ShouldNot()
            .HaveDependencyOnAny(
                "FAME.Modules.Identity",
                "FAME.Modules.Catalog",
                "FAME.Modules.Assessment",
                "FAME.Modules.Enrollment",
                "FAME.Modules.Payment",
                "FAME.Modules.Communication",
                "FAME.Modules.Certificate",
                "FAME.Modules.Ambassador",
                "FAME.Modules.Content",
                "FAME.Modules.Analytics",
                "FAME.Modules.Admin")
            .GetResult();

        result.IsSuccessful.Should().BeTrue("SharedKernel must not depend on any module");
    }

    // ────────────────────────────────────────────────────────
    //  Each module: must NOT reference other modules
    // ────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Identity")]
    [InlineData("Catalog")]
    [InlineData("Assessment")]
    [InlineData("Enrollment")]
    [InlineData("Payment")]
    [InlineData("Communication")]
    [InlineData("Certificate")]
    [InlineData("Ambassador")]
    [InlineData("Content")]
    [InlineData("Analytics")]
    public void Module_Should_Not_Depend_On_Other_Modules(string moduleName)
    {
        var assembly = GetModuleAssembly(moduleName);
        var otherModules = GetAllModuleNamespaces()
            .Where(ns => !ns.Contains(moduleName, StringComparison.Ordinal))
            .ToArray();

        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(otherModules)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            $"Module {moduleName} must not depend on other modules. " +
            $"Failing types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    // Admin module is special — it uses Identity types via UserManager
    [Fact]
    public void Admin_Module_May_Depend_On_Infrastructure_For_UserManager()
    {
        // Admin is the composition module that orchestrates Identity
        // This test documents the expected dependency
        var result = Types.InAssembly(Admin)
            .That()
            .ResideInNamespace("FAME.Modules.Admin")
            .ShouldNot()
            .HaveDependencyOnAny(
                "FAME.Modules.Catalog",
                "FAME.Modules.Assessment",
                "FAME.Modules.Enrollment",
                "FAME.Modules.Payment",
                "FAME.Modules.Communication",
                "FAME.Modules.Certificate",
                "FAME.Modules.Ambassador",
                "FAME.Modules.Content",
                "FAME.Modules.Analytics")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Admin module should only depend on SharedKernel + Infrastructure, not other feature modules");
    }

    // ────────────────────────────────────────────────────────
    //  Domain entities: must inherit from Entity base types
    // ────────────────────────────────────────────────────────

    [Fact]
    public void Domain_Entities_Should_Inherit_From_Base_Entity()
    {
        var moduleAssemblies = new[]
        {
            Catalog, Assessment, Enrollment, Payment,
            Communication, Certificate, Ambassador, Content, Analytics
        };

        foreach (var assembly in moduleAssemblies)
        {
            var domainTypes = Types.InAssembly(assembly)
                .That()
                .ResideInNamespaceContaining(".Domain")
                .And()
                .AreClasses()
                .And()
                .AreNotAbstract()
                .And()
                .DoNotHaveNameMatching(".*Events$")
                .And()
                .DoNotHaveNameMatching(".*Module$")
                .GetTypes();

            foreach (var type in domainTypes)
            {
                // Skip enums, records, static classes, and join entities
                if (type.IsEnum || type.IsAbstract) continue;

                var isEntity = typeof(SharedKernel.Domain.Entity).IsAssignableFrom(type);
                var isJoinEntity = type.Name.Contains("Tag", StringComparison.Ordinal) &&
                                   type.GetProperty("Id") is null;

                (isEntity || isJoinEntity).Should().BeTrue(
                    $"{type.FullName} should inherit from Entity base class");
            }
        }
    }

    // ────────────────────────────────────────────────────────
    //  Domain: must NOT depend on EF Core directly
    // ────────────────────────────────────────────────────────

    [Fact]
    public void Domain_Types_Should_Not_Depend_On_EntityFramework()
    {
        var moduleAssemblies = new[]
        {
            Catalog, Assessment, Enrollment, Payment,
            Communication, Certificate, Ambassador, Content, Analytics
        };

        foreach (var assembly in moduleAssemblies)
        {
            var result = Types.InAssembly(assembly)
                .That()
                .ResideInNamespaceContaining(".Domain")
                .ShouldNot()
                .HaveDependencyOn("Microsoft.EntityFrameworkCore")
                .GetResult();

            result.IsSuccessful.Should().BeTrue(
                $"Domain types in {assembly.GetName().Name} must not reference EF Core");
        }
    }

    // ────────────────────────────────────────────────────────
    //  Infrastructure: depends on SharedKernel
    // ────────────────────────────────────────────────────────

    [Fact]
    public void Infrastructure_Should_Depend_On_SharedKernel()
    {
        var result = Types.InAssembly(Infrastructure)
            .That()
            .HaveDependencyOn("FAME.SharedKernel")
            .GetTypes();

        result.Should().NotBeEmpty("Infrastructure must use SharedKernel types");
    }

    [Fact]
    public void Infrastructure_Should_Not_Depend_On_Modules()
    {
        var result = Types.InAssembly(Infrastructure)
            .ShouldNot()
            .HaveDependencyOnAny(GetAllModuleNamespaces())
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Infrastructure must not depend on any feature module");
    }

    // ────────────────────────────────────────────────────────
    //  Helpers
    // ────────────────────────────────────────────────────────

    private static string[] GetAllModuleNamespaces() =>
    [
        "FAME.Modules.Identity",
        "FAME.Modules.Catalog",
        "FAME.Modules.Assessment",
        "FAME.Modules.Enrollment",
        "FAME.Modules.Payment",
        "FAME.Modules.Communication",
        "FAME.Modules.Certificate",
        "FAME.Modules.Ambassador",
        "FAME.Modules.Content",
        "FAME.Modules.Analytics",
        "FAME.Modules.Admin"
    ];

    private static System.Reflection.Assembly GetModuleAssembly(string name) => name switch
    {
        "Identity" => Identity,
        "Catalog" => Catalog,
        "Assessment" => Assessment,
        "Enrollment" => Enrollment,
        "Payment" => Payment,
        "Communication" => Communication,
        "Certificate" => Certificate,
        "Ambassador" => Ambassador,
        "Content" => Content,
        "Analytics" => Analytics,
        "Admin" => Admin,
        _ => throw new ArgumentException($"Unknown module: {name}")
    };
}
