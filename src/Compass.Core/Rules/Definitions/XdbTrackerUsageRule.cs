using Compass.Core.Analysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects use of the xDB tracking, xConnect and analytics APIs. None of them
/// exist in SitecoreAI: tracking and personalisation move to the platform's
/// CDP and Personalize capabilities, into the head application, or are retired.
///
/// Detection is syntax-level by design, so occasional false positives are
/// expected (a custom class called Tracker, for example). A human confirms
/// every finding. The tool only collects evidence; it does not decide.
/// </summary>
public sealed class XdbTrackerUsageRule : RuleBase
{
    private static readonly string[] Namespaces = { "Sitecore.Analytics", "Sitecore.XConnect" };
    private static readonly string[] Packages = { "Sitecore.Analytics", "Sitecore.XConnect" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP001",
        Title: "xDB tracking and analytics API usage",
        Area: DecisionArea.AnalyticsAndPersonalization,
        DefaultSeverity: Severity.Blocker,
        DecisionPrompt:
            "xDB tracking, xConnect or analytics APIs are in use, and none of them exist in SitecoreAI. "
            + "Decide per feature: rebuild it on the CDP and Personalize capabilities, move the logic "
            + "into the head application, or retire it. Decide separately what happens to the contact "
            + "and interaction data already collected.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var finding in ImportFindingsPerFile(context, Namespaces, "xDB or xConnect namespaces imported."))
        {
            yield return finding;
        }

        foreach (var codeFile in context.CodeFiles)
        {
            foreach (var memberAccess in codeFile.SyntaxTree.GetRoot().DescendantNodes().OfType<MemberAccessExpressionSyntax>())
            {
                if (IsTrackerReference(memberAccess.Expression))
                {
                    yield return Create(
                        codeFile.Path,
                        SyntaxQueries.LineOf(memberAccess),
                        "xDB Tracker API accessed.",
                        SyntaxQueries.Snippet(memberAccess));
                }
            }
        }

        foreach (var finding in PackageFindings(context, Packages, "xDB or xConnect package referenced."))
        {
            yield return finding;
        }
    }

    /// <summary>Matches <c>Tracker.X</c> and the fully qualified <c>Sitecore.Analytics.Tracker.X</c>.</summary>
    private static bool IsTrackerReference(ExpressionSyntax expression)
    {
        return expression switch
        {
            IdentifierNameSyntax { Identifier.Text: "Tracker" } => true,
            MemberAccessExpressionSyntax { Name.Identifier.Text: "Tracker" } qualified =>
                qualified.Expression.ToString().EndsWith("Analytics", StringComparison.Ordinal),
            _ => false
        };
    }
}
