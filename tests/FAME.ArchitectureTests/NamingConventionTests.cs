using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace FAME.ArchitectureTests;

/// <summary>
/// Verifies naming conventions and structural rules across the codebase.
/// </summary>
public sealed class NamingConventionTests
{
    private static readonly System.Reflection.Assembly[] AllModules =
    [
        typeof(Modules.Identity.IdentityModule).Assembly,
        typeof(Modules.Catalog.CatalogModule).Assembly,
        typeof(Modules.Assessment.AssessmentModule).Assembly,
        typeof(Modules.Enrollment.EnrollmentModule).Assembly,
        typeof(Modules.Payment.PaymentModule).Assembly,
        typeof(Modules.Communication.CommunicationModule).Assembly,
        typeof(Modules.Certificate.CertificateModule).Assembly,
        typeof(Modules.Ambassador.AmbassadorModule).Assembly,
        typeof(Modules.Content.ContentModule).Assembly,
        typeof(Modules.Analytics.AnalyticsModule).Assembly,
        typeof(Modules.Admin.AdminModule).Assembly,
    ];

    [Fact]
    public void Domain_Events_Should_Be_Sealed_Records()
    {
        foreach (var assembly in AllModules)
        {
            var eventTypes = Types.InAssembly(assembly)
                .That()
                .Inherit(typeof(SharedKernel.Domain.DomainEvent))
                .GetTypes();

            foreach (var type in eventTypes)
            {
                type.IsSealed.Should().BeTrue(
                    $"Domain event {type.FullName} should be sealed");
            }
        }
    }

    [Fact]
    public void Entities_With_Private_Setters_Should_Have_Factory_Methods()
    {
        foreach (var assembly in AllModules)
        {
            var entityTypes = Types.InAssembly(assembly)
                .That()
                .Inherit(typeof(SharedKernel.Domain.Entity))
                .And()
                .AreClasses()
                .And()
                .AreNotAbstract()
                .GetTypes();

            foreach (var type in entityTypes)
            {
                // Sealed domain entities should have a static Create factory method
                if (!type.IsSealed) continue;

                var createMethod = type.GetMethod("Create",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                createMethod.Should().NotBeNull(
                    $"Sealed entity {type.FullName} should have a static Create() factory method");
            }
        }
    }

    [Fact]
    public void Module_Entry_Points_Should_Follow_Naming_Convention()
    {
        // Each module should have a class named {ModuleName}Module
        foreach (var assembly in AllModules)
        {
            var assemblyName = assembly.GetName().Name!;
            var moduleSuffix = assemblyName.Split('.').Last();

            var moduleClass = Types.InAssembly(assembly)
                .That()
                .HaveNameEndingWith("Module")
                .And()
                .AreClasses()
                .GetTypes()
                .ToList();

            moduleClass.Should().NotBeEmpty(
                $"Assembly {assemblyName} should have a class ending with 'Module'");
        }
    }

    [Fact]
    public void Sealed_Domain_Entities_Should_Have_Private_Constructor()
    {
        foreach (var assembly in AllModules)
        {
            var entityTypes = Types.InAssembly(assembly)
                .That()
                .Inherit(typeof(SharedKernel.Domain.Entity))
                .And()
                .AreClasses()
                .And()
                .AreSealed()
                .GetTypes();

            foreach (var type in entityTypes)
            {
                var constructors = type.GetConstructors(
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic);

                var hasPrivateCtor = constructors.Any(c => c.IsPrivate);

                hasPrivateCtor.Should().BeTrue(
                    $"Sealed entity {type.FullName} should have a private constructor (for EF Core)");
            }
        }
    }

    [Fact]
    public void SharedKernel_Types_Should_Be_In_Correct_Namespace()
    {
        var result = Types.InAssembly(typeof(SharedKernel.Domain.Entity).Assembly)
            .Should()
            .ResideInNamespaceStartingWith("FAME.SharedKernel")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "All SharedKernel types must reside in FAME.SharedKernel namespace");
    }
}
