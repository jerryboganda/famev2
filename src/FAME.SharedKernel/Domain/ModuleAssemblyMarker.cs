using System.Reflection;

namespace FAME.SharedKernel.Domain;

/// <summary>
/// Marker registered by each module to enable EF Core configuration discovery.
/// The DbContext scans registered module assemblies for IEntityTypeConfiguration.
/// </summary>
public sealed class ModuleAssemblyMarker
{
    public Assembly Assembly { get; }

    public ModuleAssemblyMarker(Assembly assembly)
    {
        Assembly = assembly;
    }
}
