using System.Text;

namespace Compass.Core.Rules;

/// <summary>
/// The decision domain a finding belongs to. Findings are grouped by area
/// in reports, and each area with findings produces one draft ADR.
/// </summary>
public enum DecisionArea
{
    AnalyticsAndPersonalization,
    Email,
    Forms,
    Search,
    Rendering,
    Configuration,
    DataAndIntegrations,
    Scheduling,
    SecurityAndIdentity,
    Serialization,
    Media,
    Platform
}

/// <summary>Human-facing names for decision areas, in British English.</summary>
public static class DecisionAreaNames
{
    public static string DisplayName(this DecisionArea area) => area switch
    {
        DecisionArea.AnalyticsAndPersonalization => "Analytics and personalisation",
        DecisionArea.Email => "Email and marketing automation",
        DecisionArea.Forms => "Forms",
        DecisionArea.Search => "Search",
        DecisionArea.Rendering => "Rendering",
        DecisionArea.Configuration => "Configuration",
        DecisionArea.DataAndIntegrations => "Data and integrations",
        DecisionArea.Scheduling => "Scheduling",
        DecisionArea.SecurityAndIdentity => "Security and identity",
        DecisionArea.Serialization => "Serialisation",
        DecisionArea.Media => "Media",
        DecisionArea.Platform => "Platform",
        _ => area.ToString()
    };

    /// <summary>"Analytics and personalisation" becomes "analytics-and-personalisation".</summary>
    public static string Slug(this DecisionArea area)
    {
        var sb = new StringBuilder();
        foreach (var c in area.DisplayName().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c))
            {
                sb.Append(c);
            }
            else if (sb.Length > 0 && sb[^1] != '-')
            {
                sb.Append('-');
            }
        }

        return sb.ToString().Trim('-');
    }
}
