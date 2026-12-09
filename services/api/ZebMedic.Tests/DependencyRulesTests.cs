using System.Reflection;

namespace ZebMedic.Tests;

public class DependencyRulesTests
{
    private static readonly string[] InnerLayers =
    [
        "ZebMedic.Application",
        "ZebMedic.Infrastructure",
        "ZebMedic.Api",
    ];

    [Fact]
    public void Domain_DoesNotReferenceAnyOtherZebMedicProject()
    {
        var references = ReferencedAssemblyNames("ZebMedic.Domain");

        Assert.DoesNotContain(references, name => InnerLayers.Contains(name));
    }

    [Fact]
    public void Application_DoesNotReferenceInfrastructureOrApi()
    {
        var references = ReferencedAssemblyNames("ZebMedic.Application");

        Assert.DoesNotContain(references, name => name is "ZebMedic.Infrastructure" or "ZebMedic.Api");
    }

    private static string[] ReferencedAssemblyNames(string assemblyName)
    {
        var assembly = Assembly.Load(new AssemblyName(assemblyName));

        return assembly.GetReferencedAssemblies().Select(a => a.Name!).ToArray();
    }
}
