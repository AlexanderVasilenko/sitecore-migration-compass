namespace Compass.Core.Rules;

/// <summary>
/// How strongly a finding affects migration readiness.
/// </summary>
public enum Severity
{
    /// <summary>Inventory that shapes scope. No action forced.</summary>
    Info = 0,

    /// <summary>Requires rework during migration, but a known path exists.</summary>
    Rework = 1,

    /// <summary>A decision must exist before migration starts.</summary>
    Blocker = 2
}
