using Compass.Core.Analysis;
using Xunit;

namespace Compass.Core.Tests;

/// <summary>Reading a checkout from disk: what is collected, what is skipped, what is resolved.</summary>
public class AnalysisContextTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "compass-tests-" + Guid.NewGuid().ToString("N"));

    public AnalysisContextTests()
    {
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        Directory.Delete(_root, recursive: true);
    }

    private void Write(string relativePath, string content)
    {
        var path = Path.Combine(_root, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    [Fact]
    public void Skips_build_output_and_dependency_folders()
    {
        Write("src/Keep.cs", "public class Keep { }");
        Write("src/bin/Debug/Generated.cs", "public class Generated { }");
        Write("src/obj/Temp.cs", "public class Temp { }");
        Write("node_modules/lib/Vendor.cs", "public class Vendor { }");

        var context = AnalysisContext.Create(_root);

        var file = Assert.Single(context.CodeFiles);
        Assert.EndsWith("Keep.cs", file.Path);
    }

    [Fact]
    public void Records_unparseable_config_as_skipped_instead_of_failing()
    {
        Write("App_Config/Broken.config", "<configuration><sitecore>");
        Write("App_Config/Fine.config", "<configuration />");

        var context = AnalysisContext.Create(_root);

        Assert.Single(context.ConfigFiles);
        Assert.EndsWith("Broken.config", Assert.Single(context.SkippedFiles));
    }

    [Fact]
    public void Reads_package_references_from_every_supported_source()
    {
        Write("Directory.Packages.props", """
            <Project>
              <ItemGroup>
                <PackageVersion Include="Sitecore.Kernel" Version="10.4.0" />
              </ItemGroup>
            </Project>
            """);
        Write("src/Modern/Modern.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <ItemGroup>
                <PackageReference Include="Sitecore.Kernel" />
              </ItemGroup>
            </Project>
            """);
        Write("src/Legacy/Legacy.csproj", """
            <Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
              <ItemGroup>
                <Reference Include="System.Web" />
                <Reference Include="Sitecore.Mvc, Version=3.0.0.0">
                  <HintPath>..\..\lib\Sitecore.Mvc.dll</HintPath>
                </Reference>
                <Reference Include="Sitecore.Kernel">
                  <HintPath>..\..\packages\Sitecore.Kernel.10.3.1\lib\net48\Sitecore.Kernel.dll</HintPath>
                </Reference>
              </ItemGroup>
            </Project>
            """);
        Write("src/Legacy/packages.config", """
            <packages>
              <package id="Sitecore.Kernel" version="10.3.1" targetFramework="net48" />
            </packages>
            """);

        var context = AnalysisContext.Create(_root);
        var references = context.PackageReferences;

        Assert.Contains(references, p => p.Id == "Sitecore.Kernel" && p.Version == "10.4.0" && !p.IsAssemblyReference);
        Assert.Contains(references, p => p.Id == "Sitecore.Kernel" && p.Version == "10.3.1" && p.SourceFile.EndsWith("packages.config"));
        Assert.Contains(references, p => p.Id == "Sitecore.Mvc" && p.IsAssemblyReference && p.Line == 4);
        Assert.DoesNotContain(references, p => p.Id == "System.Web");
        Assert.DoesNotContain(references, p => p.Id == "Sitecore.Kernel" && p.IsAssemblyReference);
    }

    [Fact]
    public void Collects_declared_namespaces_including_nested_and_file_scoped()
    {
        Write("src/A.cs", "namespace Acme.Feature { namespace Search { public class A { } } }");
        Write("src/B.cs", "namespace Acme.Foundation.Pipelines;\npublic class B { }");

        var namespaces = AnalysisContext.Create(_root).DeclaredNamespaces;

        Assert.Contains("Acme.Feature.Search", namespaces);
        Assert.Contains("Acme.Foundation.Pipelines", namespaces);
    }
}
