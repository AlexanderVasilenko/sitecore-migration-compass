using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Establishes the platform baseline from Sitecore package references:
/// the version in use, version drift between projects, and Sitecore
/// assemblies referenced from a local folder instead of NuGet.
/// </summary>
public sealed class SitecorePackageBaselineRule : RuleBase
{
    private static readonly string[] SitecorePrefix = { "Sitecore" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP011",
        Title: "Sitecore platform baseline",
        Area: DecisionArea.Platform,
        DefaultSeverity: Severity.Info,
        DecisionPrompt:
            "Confirm the source platform version and its support status, and decide whether to upgrade "
            + "before migrating. The version determines the supported migration tooling, how content and "
            + "serialised items can move, and how much code needs attention before migration even starts.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        var packages = context.PackageReferences
            .Where(p => !p.IsAssemblyReference && PackageQueries.MatchesId(p.Id, SitecorePrefix))
            .ToList();

        if (packages.Count > 0)
        {
            var distinctIds = packages.Select(p => p.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            var projectFiles = packages.Select(p => p.SourceFile).Distinct(StringComparer.Ordinal).Count();
            var kernelVersions = PackageQueries.DistinctVersions(
                packages.Where(p => p.Id.Equals("Sitecore.Kernel", StringComparison.OrdinalIgnoreCase)));

            var baseline = kernelVersions.Count > 0
                ? "Sitecore.Kernel " + string.Join(", ", kernelVersions)
                : "no Sitecore.Kernel reference found";

            yield return Create(
                context.RootPath,
                0,
                "Sitecore package baseline.",
                distinctIds + " Sitecore package(s) across " + projectFiles + " project file(s); " + baseline);
        }

        foreach (var group in PackageQueries.GroupMatching(context, SitecorePrefix))
        {
            var versions = PackageQueries.DistinctVersions(group);
            if (versions.Count < 2)
            {
                continue;
            }

            // Most common version first; point at the first reference to the least common one, the likely outlier.
            var byVersion = group
                .Where(p => !string.IsNullOrWhiteSpace(p.Version))
                .GroupBy(p => p.Version!.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(v => v.Select(p => p.SourceFile).Distinct(StringComparer.Ordinal).Count())
                .ThenBy(v => v.Key, StringComparer.Ordinal)
                .ToList();

            var outlier = byVersion[^1].First();
            var evidence = group.First().Id + ": " + string.Join(", ", byVersion.Select(v =>
            {
                var files = v.Select(p => p.SourceFile).Distinct(StringComparer.Ordinal).Count();
                return v.Key + " in " + files + (files == 1 ? " project file" : " project files");
            }));

            yield return Create(
                outlier.SourceFile,
                outlier.Line,
                "Version drift: projects reference different versions of the same Sitecore package.",
                evidence);
        }

        // One finding for the whole solution: the pattern matters, not each project's copy of it.
        var binaryReferences = context.PackageReferences
            .Where(p => p.IsAssemblyReference && PackageQueries.MatchesId(p.Id, SitecorePrefix))
            .ToList();

        if (binaryReferences.Count > 0)
        {
            var first = binaryReferences[0];
            var projects = binaryReferences.Select(p => p.SourceFile).Distinct(StringComparer.Ordinal).Count();
            var names = binaryReferences
                .Select(p => p.Id)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();

            var listed = string.Join(", ", names.Take(8)) + (names.Count > 8 ? ", and " + (names.Count - 8) + " more" : string.Empty);
            yield return Create(
                first.SourceFile,
                first.Line,
                "Sitecore assemblies referenced from a local folder or a Sitecore install instead of NuGet.",
                (names.Count == 1 ? "1 assembly in " : names.Count + " assemblies in ") + projects + (projects == 1 ? " project file: " : " project files: ") + listed);
        }
    }
}
