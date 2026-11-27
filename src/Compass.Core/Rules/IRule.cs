using Compass.Core.Analysis;

namespace Compass.Core.Rules;

/// <summary>
/// Metadata describing a rule and the decision it forces.
/// </summary>
public sealed record RuleDescriptor(
    string Id,
    string Title,
    DecisionArea Area,
    Severity DefaultSeverity,
    string DecisionPrompt);

/// <summary>
/// A migration readiness rule. Implementations must be stateless:
/// they receive everything they need through the analysis context.
/// </summary>
public interface IRule
{
    RuleDescriptor Descriptor { get; }

    IEnumerable<Finding> Analyze(AnalysisContext context);
}
