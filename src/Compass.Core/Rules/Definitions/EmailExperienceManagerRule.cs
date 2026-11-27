using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects Email Experience Manager (EXM), its Email Delivery Service (EDS)
/// and marketing automation usage in code, configuration and package references.
/// </summary>
public sealed class EmailExperienceManagerRule : RuleBase
{
    private static readonly string[] Namespaces =
    {
        "Sitecore.EmailCampaign",
        "Sitecore.Modules.EmailCampaign",
        "Sitecore.ExM",
        "Sitecore.EDS",
        "Sitecore.Marketing.Automation",
        "Sitecore.Xdb.MarketingAutomation"
    };

    private static readonly string[] Packages =
    {
        "Sitecore.EmailCampaign",
        "Sitecore.ExM",
        "Sitecore.EDS",
        "Sitecore.Marketing.Automation",
        "Sitecore.Xdb.MarketingAutomation"
    };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP002",
        Title: "Email Experience Manager and marketing automation usage",
        Area: DecisionArea.Email,
        DefaultSeverity: Severity.Blocker,
        DecisionPrompt:
            "Email Experience Manager and xDB marketing automation have no equivalent inside SitecoreAI CMS. "
            + "Decide per capability: move campaigns to Sitecore Send or another email platform, rebuild "
            + "automation journeys in your CDP or marketing tooling, or retire them. Subscriber lists and "
            + "consent records need a migration decision of their own.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var finding in ImportFindingsPerFile(context, Namespaces, "EXM or marketing automation namespaces imported."))
        {
            yield return finding;
        }

        foreach (var finding in ConfigTypeFindingsPerFile(context, Namespaces, "EXM or marketing automation types configured."))
        {
            yield return finding;
        }

        foreach (var finding in PackageFindings(context, Packages, "EXM or marketing automation package referenced."))
        {
            yield return finding;
        }
    }
}
