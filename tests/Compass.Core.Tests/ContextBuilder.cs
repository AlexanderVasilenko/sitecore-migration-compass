using System.Xml.Linq;
using Compass.Core.Analysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Compass.Core.Tests;

/// <summary>Builds an in-memory analysis context, so rule tests never touch the file system.</summary>
internal sealed class ContextBuilder
{
    public const string Root = "/fixture";

    private readonly List<CodeFile> _code = new();
    private readonly List<ConfigFile> _config = new();
    private readonly List<TextFile> _razor = new();
    private readonly List<PackageReference> _packages = new();
    private readonly List<string> _files = new();

    public ContextBuilder Code(string source, string path = Root + "/src/Sample.cs")
    {
        _code.Add(new CodeFile { Path = path, SyntaxTree = CSharpSyntaxTree.ParseText(source, path: path) });
        _files.Add(path);
        return this;
    }

    public ContextBuilder Config(string xml, string path = Root + "/App_Config/Include/Sample.config")
    {
        _config.Add(new ConfigFile { Path = path, Document = XDocument.Parse(xml, LoadOptions.SetLineInfo) });
        _files.Add(path);
        return this;
    }

    public ContextBuilder Razor(string text, string path = Root + "/Views/Sample.cshtml")
    {
        _razor.Add(new TextFile(path, text));
        _files.Add(path);
        return this;
    }

    public ContextBuilder Package(string id, string? version, string project = Root + "/src/Sample.csproj", bool assembly = false)
    {
        _packages.Add(new PackageReference(project, id, version, 1, assembly));
        return this;
    }

    public ContextBuilder File(string path)
    {
        _files.Add(path);
        return this;
    }

    public AnalysisContext Build()
    {
        return new AnalysisContext
        {
            RootPath = Root,
            CodeFiles = _code,
            ConfigFiles = _config,
            RazorFiles = _razor,
            PackageReferences = _packages,
            AllFiles = _files,
            SkippedFiles = Array.Empty<string>()
        };
    }

    /// <summary>Wraps include-patch content in the usual Sitecore configuration envelope.</summary>
    public static string Patch(string sitecoreContent)
    {
        return """
            <configuration xmlns:patch="http://www.sitecore.net/xmlconfig/" xmlns:role="http://www.sitecore.net/xmlconfig/role/">
              <sitecore>
            """ + "\n" + sitecoreContent + """

              </sitecore>
            </configuration>
            """;
    }
}
