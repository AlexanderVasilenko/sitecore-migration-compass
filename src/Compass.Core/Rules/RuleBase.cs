using Compass.Core.Analysis;

namespace Compass.Core.Rules;

/// <summary>
/// Convenience base class for rules: builds findings from the descriptor and
/// provides the common "package referenced" and "config types in this file"
/// signals so individual rules stay short and readable.
/// </summary>
public abstract class RuleBase : IRule
{
    public abstract RuleDescriptor Descriptor { get; }

    public abstract IEnumerable<Finding> Analyze(AnalysisContext context);

    protected Finding Create(string path, int line, string message, string evidence, Severity? severity = null)
    {
        return new Finding(
            Descriptor.Id,
            path,
            line,
            message,
            severity ?? Descriptor.DefaultSeverity,
            Descriptor.Area,
            evidence);
    }

    /// <summary>
    /// One finding per matching package id, aggregated across project files,
    /// so a package referenced by forty projects is one row, not forty.
    /// </summary>
    protected IEnumerable<Finding> PackageFindings(
        AnalysisContext context,
        IReadOnlyList<string> idPrefixes,
        string message,
        Severity? severity = null)
    {
        foreach (var group in PackageQueries.GroupMatching(context, idPrefixes))
        {
            var first = group.First();
            yield return Create(first.SourceFile, first.Line, message, PackageQueries.Describe(group), severity);
        }
    }

    /// <summary>
    /// One finding per C# file that imports any of the given namespaces, at the
    /// first import, so four <c>using Sitecore.Analytics.*</c> lines count once.
    /// </summary>
    protected IEnumerable<Finding> ImportFindingsPerFile(
        AnalysisContext context,
        IReadOnlyList<string> namespacePrefixes,
        string message,
        Severity? severity = null)
    {
        foreach (var codeFile in context.CodeFiles)
        {
            var imports = SyntaxQueries.UsingsMatching(codeFile, namespacePrefixes).ToList();
            if (imports.Count == 0)
            {
                continue;
            }

            var evidence = SyntaxQueries.Snippet(imports[0]);
            if (imports.Count > 1)
            {
                evidence += " (+" + (imports.Count - 1) + " more)";
            }

            yield return Create(codeFile.Path, SyntaxQueries.LineOf(imports[0]), message, evidence, severity);
        }
    }

    /// <summary>
    /// One finding per config file that references types from the given
    /// namespaces, located at the first reference and counting the rest.
    /// </summary>
    protected IEnumerable<Finding> ConfigTypeFindingsPerFile(
        AnalysisContext context,
        IReadOnlyList<string> namespacePrefixes,
        string message,
        Severity? severity = null)
    {
        foreach (var configFile in context.ConfigFiles)
        {
            var matches = configFile.Document
                .Descendants()
                .Where(e => ConfigQueries.TypeAttribute(e) is { } type
                            && SyntaxQueries.MatchesNamespace(ConfigQueries.TypeName(type), namespacePrefixes))
                .ToList();

            if (matches.Count == 0)
            {
                continue;
            }

            var evidence = ConfigQueries.StartTag(matches[0]);
            if (matches.Count > 1)
            {
                evidence += " (+" + (matches.Count - 1) + " more in this file)";
            }

            yield return Create(configFile.Path, ConfigQueries.LineOf(matches[0]), message, evidence, severity);
        }
    }
}
