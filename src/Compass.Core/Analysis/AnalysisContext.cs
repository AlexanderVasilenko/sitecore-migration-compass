using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compass.Core.Analysis;

/// <summary>A C# source file with its parsed syntax tree.</summary>
public sealed class CodeFile
{
    public required string Path { get; init; }
    public required SyntaxTree SyntaxTree { get; init; }
}

/// <summary>An XML configuration file (App_Config patches, web.config and friends).</summary>
public sealed class ConfigFile
{
    public required string Path { get; init; }
    public required XDocument Document { get; init; }
}

/// <summary>A text file kept as raw text, such as a Razor view.</summary>
public sealed record TextFile(string Path, string Text);

/// <summary>
/// A package or binary reference found in a project file, a props file or
/// packages.config. Assembly references (&lt;Reference&gt; with a HintPath) are
/// flagged, because a Sitecore DLL copied into a lib folder is a signal too.
/// </summary>
public sealed record PackageReference(
    string SourceFile,
    string Id,
    string? Version,
    int Line = 0,
    bool IsAssemblyReference = false);

/// <summary>
/// Everything a rule can look at. Built once per scan and shared by all rules.
/// Analysis is purely static: no build, no NuGet restore and no running
/// Sitecore instance are required. Point it at a checkout and go.
/// </summary>
public sealed class AnalysisContext
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly string[] ExcludedDirectories =
    {
        "bin", "obj", ".git", ".vs", ".idea", "node_modules", "packages", ".next", "artifacts", "TestResults"
    };

    private IReadOnlySet<string>? _declaredNamespaces;

    public required string RootPath { get; init; }
    public required IReadOnlyList<CodeFile> CodeFiles { get; init; }
    public required IReadOnlyList<ConfigFile> ConfigFiles { get; init; }
    public required IReadOnlyList<PackageReference> PackageReferences { get; init; }

    /// <summary>Files that could not be read or parsed. Never fails the scan.</summary>
    public required IReadOnlyList<string> SkippedFiles { get; init; }

    /// <summary>Razor views (.cshtml), kept as text. Razor is not compiled.</summary>
    public IReadOnlyList<TextFile> RazorFiles { get; init; } = Array.Empty<TextFile>();

    /// <summary>Every file seen during the scan, for inventory-style rules.</summary>
    public IReadOnlyList<string> AllFiles { get; init; } = Array.Empty<string>();

    /// <summary>
    /// Namespaces declared by the scanned C# code. Used to tell the solution's
    /// own types apart from Sitecore and third-party types in configuration.
    /// </summary>
    public IReadOnlySet<string> DeclaredNamespaces => _declaredNamespaces ??= CollectNamespaces(CodeFiles);

    /// <summary>Path relative to the scan root, with forward slashes on every OS.</summary>
    public string RelativePath(string path)
    {
        var relative = System.IO.Path.GetRelativePath(RootPath, path);
        return relative.Replace('\\', '/');
    }

    public static AnalysisContext Create(string rootPath)
    {
        var root = System.IO.Path.GetFullPath(rootPath);
        var allFiles = EnumerateFiles(root).OrderBy(f => f, StringComparer.Ordinal).ToList();

        var codeFiles = new List<CodeFile>();
        var configFiles = new List<ConfigFile>();
        var razorFiles = new List<TextFile>();
        var packages = new List<PackageReference>();
        var centralVersions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var skipped = new List<string>();

        foreach (var file in allFiles)
        {
            var name = System.IO.Path.GetFileName(file);
            var extension = System.IO.Path.GetExtension(file).ToLowerInvariant();
            if (extension is not (".cs" or ".cshtml" or ".config" or ".csproj" or ".props"))
            {
                continue;
            }

            try
            {
                if (new FileInfo(file).Length > MaxFileSizeBytes)
                {
                    skipped.Add(file);
                    continue;
                }

                switch (extension)
                {
                    case ".cs":
                        codeFiles.Add(new CodeFile
                        {
                            Path = file,
                            SyntaxTree = CSharpSyntaxTree.ParseText(File.ReadAllText(file), path: file)
                        });
                        break;

                    case ".cshtml":
                        razorFiles.Add(new TextFile(file, File.ReadAllText(file)));
                        break;

                    case ".config":
                        var document = XDocument.Load(file, LoadOptions.SetLineInfo);
                        configFiles.Add(new ConfigFile { Path = file, Document = document });
                        if (name.Equals("packages.config", StringComparison.OrdinalIgnoreCase))
                        {
                            packages.AddRange(ReadPackagesConfig(file, document));
                        }
                        break;

                    case ".csproj":
                    case ".props":
                        var project = XDocument.Load(file, LoadOptions.SetLineInfo);
                        packages.AddRange(ReadProjectReferences(file, project));
                        if (name.Equals("Directory.Packages.props", StringComparison.OrdinalIgnoreCase))
                        {
                            ReadCentralVersions(project, centralVersions);
                        }
                        break;
                }
            }
            catch (Exception)
            {
                skipped.Add(file);
            }
        }

        // Central package management: a PackageReference without a version
        // takes its version from Directory.Packages.props.
        var resolvedPackages = packages
            .Select(p => p.Version is null && !p.IsAssemblyReference
                         && centralVersions.TryGetValue(p.Id, out var version)
                ? p with { Version = version }
                : p)
            .ToList();

        return new AnalysisContext
        {
            RootPath = root,
            CodeFiles = codeFiles,
            ConfigFiles = configFiles,
            RazorFiles = razorFiles,
            PackageReferences = resolvedPackages,
            AllFiles = allFiles,
            SkippedFiles = skipped
        };
    }

    private static IEnumerable<string> EnumerateFiles(string root)
    {
        var pending = new Stack<string>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            string[] directories;
            string[] files;

            try
            {
                directories = Directory.GetDirectories(current);
                files = Directory.GetFiles(current);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                continue;
            }

            foreach (var directory in directories)
            {
                var name = System.IO.Path.GetFileName(directory);
                if (ExcludedDirectories.Contains(name, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Do not follow symlinks or junctions: avoids loops and scanning outside the checkout.
                if (new DirectoryInfo(directory).Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    continue;
                }

                pending.Push(directory);
            }

            foreach (var file in files)
            {
                yield return file;
            }
        }
    }

    private static IEnumerable<PackageReference> ReadPackagesConfig(string file, XDocument document)
    {
        return document.Descendants("package")
            .Select(p => new PackageReference(
                file,
                (string?)p.Attribute("id") ?? string.Empty,
                (string?)p.Attribute("version"),
                LineOf(p)))
            .Where(p => p.Id.Length > 0)
            .ToList();
    }

    private static IEnumerable<PackageReference> ReadProjectReferences(string file, XDocument document)
    {
        var references = new List<PackageReference>();

        foreach (var element in document.Descendants())
        {
            switch (element.Name.LocalName)
            {
                case "PackageReference":
                    var id = (string?)element.Attribute("Include");
                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        var version = (string?)element.Attribute("Version")
                            ?? element.Elements().FirstOrDefault(c => c.Name.LocalName == "Version")?.Value;
                        references.Add(new PackageReference(file, id.Trim(), version, LineOf(element)));
                    }
                    break;

                case "Reference":
                    // Only binary references with a HintPath; framework and GAC references are noise.
                    // HintPaths into a NuGet packages folder come from packages.config, which is read separately.
                    var include = (string?)element.Attribute("Include");
                    var hintPath = element.Elements().FirstOrDefault(c => c.Name.LocalName == "HintPath")?.Value;
                    if (!string.IsNullOrWhiteSpace(include) && hintPath is not null && !IsNuGetPackagesPath(hintPath))
                    {
                        var assemblyName = include.Split(',')[0].Trim();
                        references.Add(new PackageReference(file, assemblyName, null, LineOf(element), IsAssemblyReference: true));
                    }
                    break;
            }
        }

        return references;
    }

    private static bool IsNuGetPackagesPath(string hintPath)
    {
        var normalised = hintPath.Replace('\\', '/');
        return normalised.Contains("/packages/", StringComparison.OrdinalIgnoreCase)
               || normalised.StartsWith("packages/", StringComparison.OrdinalIgnoreCase);
    }

    private static void ReadCentralVersions(XDocument document, IDictionary<string, string> versions)
    {
        foreach (var element in document.Descendants().Where(e => e.Name.LocalName == "PackageVersion"))
        {
            var id = (string?)element.Attribute("Include");
            var version = (string?)element.Attribute("Version");
            if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(version))
            {
                versions[id.Trim()] = version.Trim();
            }
        }
    }

    private static int LineOf(XObject node)
    {
        return node is IXmlLineInfo info && info.HasLineInfo() ? info.LineNumber : 0;
    }

    private static IReadOnlySet<string> CollectNamespaces(IEnumerable<CodeFile> codeFiles)
    {
        var namespaces = new HashSet<string>(StringComparer.Ordinal);
        foreach (var codeFile in codeFiles)
        {
            foreach (var declaration in codeFile.SyntaxTree.GetRoot().DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>())
            {
                var parts = declaration.AncestorsAndSelf()
                    .OfType<BaseNamespaceDeclarationSyntax>()
                    .Reverse()
                    .Select(n => n.Name.ToString());
                namespaces.Add(string.Join(".", parts));
            }
        }

        return namespaces;
    }
}
