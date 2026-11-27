using System.Text.RegularExpressions;
using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects configuration patches that apply to content delivery but never to
/// content management: role:require expressions that name ContentDelivery
/// without ContentManagement, or that exclude ContentManagement outright.
/// SitecoreAI keeps a content management instance, so those patches would
/// never apply there.
/// </summary>
public sealed class ContentDeliveryRoleConfigRule : RuleBase
{
    private static readonly Regex Delivery = new(@"\bContentDelivery\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Management = new(@"(?<!!\s*)\bContentManagement\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex NotManagement = new(@"!\s*ContentManagement\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP010",
        Title: "Configuration for content delivery servers",
        Area: DecisionArea.Configuration,
        DefaultSeverity: Severity.Info,
        DecisionPrompt:
            "Configuration that only applies to content delivery servers has no home in SitecoreAI: "
            + "delivery moves to Experience Edge and the head application. Decide for each patch whether "
            + "it is obsolete, or whether the behaviour it configures has to move into the head.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        var require = ConfigQueries.RoleNamespace + "require";

        foreach (var configFile in context.ConfigFiles)
        {
            var matches = configFile.Document
                .Descendants()
                .Where(e => (string?)e.Attribute(require) is { } expression && IsDeliveryOnly(expression))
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

            yield return Create(
                configFile.Path,
                ConfigQueries.LineOf(matches[0]),
                "Patch applies to content delivery servers but not to content management.",
                evidence);
        }
    }

    internal static bool IsDeliveryOnly(string roleExpression)
    {
        return NotManagement.IsMatch(roleExpression)
               || (Delivery.IsMatch(roleExpression) && !Management.IsMatch(roleExpression));
    }
}
