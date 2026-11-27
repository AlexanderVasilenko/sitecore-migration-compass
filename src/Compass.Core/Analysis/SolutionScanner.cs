using Compass.Core.Rules;

namespace Compass.Core.Analysis;

/// <summary>A rule that threw while analysing. Recorded, never fatal.</summary>
public sealed record RuleError(string RuleId, string Message);

/// <summary>The aggregated outcome of a scan.</summary>
public sealed record AnalysisResult(
    AnalysisContext Context,
    IReadOnlyList<Finding> Findings,
    IReadOnlyList<RuleError>? RuleErrors = null)
{
    public IReadOnlyList<RuleError> Errors => RuleErrors ?? Array.Empty<RuleError>();

    public bool HasBlockers => Findings.Any(f => f.Severity == Severity.Blocker);

    public int Count(Severity severity) => Findings.Count(f => f.Severity == severity);
}

/// <summary>Runs every rule against a context and aggregates findings.</summary>
public sealed class SolutionScanner
{
    private readonly IReadOnlyList<IRule> _rules;

    public SolutionScanner(IEnumerable<IRule> rules)
    {
        _rules = rules.ToList();
    }

    public IReadOnlyList<IRule> Rules => _rules;

    /// <summary>Discovers all rules shipped in Compass.Core via reflection.</summary>
    public static SolutionScanner CreateDefault()
    {
        var rules = typeof(IRule).Assembly
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                        && typeof(IRule).IsAssignableFrom(t)
                        && t.GetConstructor(Type.EmptyTypes) is not null)
            .Select(t => (IRule)Activator.CreateInstance(t)!)
            .OrderBy(r => r.Descriptor.Id, StringComparer.Ordinal)
            .ToList();

        return new SolutionScanner(rules);
    }

    public AnalysisResult Scan(AnalysisContext context)
    {
        var findings = new List<Finding>();
        var errors = new List<RuleError>();

        foreach (var rule in _rules)
        {
            try
            {
                // Materialise inside the try: rules are lazy iterators.
                findings.AddRange(rule.Analyze(context).ToList());
            }
            catch (Exception ex)
            {
                errors.Add(new RuleError(rule.Descriptor.Id, ex.GetType().Name + ": " + ex.Message));
            }
        }

        var ordered = findings
            .Distinct()
            .OrderByDescending(f => f.Severity)
            .ThenBy(f => f.RuleId, StringComparer.Ordinal)
            .ThenBy(f => f.FilePath, StringComparer.Ordinal)
            .ThenBy(f => f.Line)
            .ToList();

        return new AnalysisResult(context, ordered, errors);
    }
}
