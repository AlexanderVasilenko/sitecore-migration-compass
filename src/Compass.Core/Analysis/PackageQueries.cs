namespace Compass.Core.Analysis;

/// <summary>Helpers for NuGet package and binary references.</summary>
internal static class PackageQueries
{
    /// <summary>NuGet ids are case-insensitive: "sitecore.kernel" matches "Sitecore".</summary>
    public static bool MatchesId(string id, IEnumerable<string> prefixes)
    {
        return prefixes.Any(p => id.Equals(p, StringComparison.OrdinalIgnoreCase)
                                 || id.StartsWith(p + ".", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>NuGet package references (not binary references) grouped by id.</summary>
    public static IEnumerable<IGrouping<string, PackageReference>> GroupMatching(
        AnalysisContext context,
        IReadOnlyList<string> prefixes)
    {
        return context.PackageReferences
            .Where(p => !p.IsAssemblyReference && MatchesId(p.Id, prefixes))
            .GroupBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>"Sitecore.Kernel 10.4.0 (3 project files)".</summary>
    public static string Describe(IGrouping<string, PackageReference> group)
    {
        var versions = DistinctVersions(group);
        var projects = group.Select(p => p.SourceFile).Distinct(StringComparer.Ordinal).Count();
        var text = group.First().Id;
        if (versions.Count > 0)
        {
            text += " " + string.Join(", ", versions);
        }

        return text + " (" + projects + (projects == 1 ? " project file)" : " project files)");
    }

    public static IReadOnlyList<string> DistinctVersions(IEnumerable<PackageReference> references)
    {
        return references
            .Select(p => p.Version)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(v => v, StringComparer.Ordinal)
            .ToList();
    }
}
