using System.Runtime.CompilerServices;

namespace Compass.Core.Tests;

/// <summary>Locates the repository root, for tests that read docs or samples.</summary>
internal static class RepositoryPaths
{
    public static string Root { get; } = FindRoot();

    public static string SampleSolution => Path.Combine(Root, "samples", "LegacySolution");

    public static string RuleCatalogue => Path.Combine(Root, "docs", "RULE_CATALOGUE.md");

    private static string FindRoot([CallerFilePath] string sourceFile = "")
    {
        // Prefer the location of this source file; fall back to the test binaries' location.
        foreach (var start in new[] { Path.GetDirectoryName(sourceFile), AppContext.BaseDirectory })
        {
            var directory = string.IsNullOrEmpty(start) ? null : new DirectoryInfo(start);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "Compass.sln")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }
        }

        throw new InvalidOperationException("Could not find the repository root (Compass.sln).");
    }
}
