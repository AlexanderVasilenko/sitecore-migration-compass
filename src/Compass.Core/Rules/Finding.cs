namespace Compass.Core.Rules;

/// <summary>
/// A single piece of evidence produced by a rule. Line is 1-based;
/// 0 means the finding applies to a whole file or to the whole solution.
/// </summary>
public sealed record Finding(
    string RuleId,
    string FilePath,
    int Line,
    string Message,
    Severity Severity,
    DecisionArea Area,
    string Evidence);
