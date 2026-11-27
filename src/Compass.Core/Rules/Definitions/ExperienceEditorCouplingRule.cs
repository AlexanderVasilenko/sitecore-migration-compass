using Compass.Core.Analysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects code and views that branch on Experience Editor mode or render
/// edit frames, which assume server-side rendering inside Sitecore.
/// </summary>
public sealed class ExperienceEditorCouplingRule : RuleBase
{
    private static readonly HashSet<string> ModeChecks = new(StringComparer.Ordinal)
    {
        "IsExperienceEditor", "IsExperienceEditorEditing", "IsPageEditor", "IsPageEditorEditing"
    };

    private static readonly string[] RazorTokens =
    {
        "BeginEditFrame", "IsExperienceEditorEditing", "IsExperienceEditor", "IsPageEditorEditing", "IsPageEditor", "EditFrame("
    };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP012",
        Title: "Experience Editor coupled code",
        Area: DecisionArea.Rendering,
        DefaultSeverity: Severity.Rework,
        DecisionPrompt:
            "Code that branches on Experience Editor mode or renders edit frames assumes server-side rendering "
            + "inside Sitecore. Decide per component how editing works in the SitecoreAI Pages editor: plain "
            + "field editing, component fields and datasources, or dropping the custom editing affordance.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var codeFile in context.CodeFiles)
        {
            var root = codeFile.SyntaxTree.GetRoot();

            foreach (var memberAccess in root.DescendantNodes().OfType<MemberAccessExpressionSyntax>())
            {
                if (ModeChecks.Contains(memberAccess.Name.Identifier.Text))
                {
                    yield return Create(
                        codeFile.Path,
                        SyntaxQueries.LineOf(memberAccess),
                        "Code branches on Experience Editor mode.",
                        SyntaxQueries.Snippet(memberAccess));
                }
            }

            foreach (var creation in root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
            {
                if (SyntaxQueries.SimpleName(creation.Type) == "EditFrame")
                {
                    yield return Create(
                        codeFile.Path,
                        SyntaxQueries.LineOf(creation),
                        "Edit frame created in code.",
                        SyntaxQueries.Snippet(creation));
                }
            }
        }

        foreach (var view in context.RazorFiles)
        {
            var lines = view.Text.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var token = RazorTokens.FirstOrDefault(t => lines[i].Contains(t, StringComparison.Ordinal));
                if (token is null)
                {
                    continue;
                }

                yield return Create(
                    view.Path,
                    i + 1,
                    token.Contains("EditFrame", StringComparison.Ordinal)
                        ? "Edit frame rendered in a view."
                        : "View branches on Experience Editor mode.",
                    SyntaxQueries.Flatten(lines[i]));
            }
        }
    }
}
