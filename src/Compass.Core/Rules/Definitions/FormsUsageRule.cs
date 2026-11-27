using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects Sitecore Forms (Sitecore.ExperienceForms) and the older Web Forms
/// for Marketers (WFFM), including custom submit actions and field types.
/// </summary>
public sealed class FormsUsageRule : RuleBase
{
    private static readonly string[] Namespaces = { "Sitecore.ExperienceForms", "Sitecore.Forms", "Sitecore.WFFM" };
    private static readonly string[] Packages = { "Sitecore.ExperienceForms", "Sitecore.Forms", "Sitecore.WFFM" };
    private static readonly string[] SubmitActionBases = { "SubmitActionBase" };
    private static readonly string[] FieldBases = { "FieldViewModel", "ListViewModel", "InputViewModel" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP003",
        Title: "Forms usage (Sitecore Forms or WFFM)",
        Area: DecisionArea.Forms,
        DefaultSeverity: Severity.Blocker,
        DecisionPrompt:
            "Sitecore Forms and WFFM forms do not migrate as they are. Decide per form: rebuild it with "
            + "the SitecoreAI forms capability, move it to an external form service, or build it in the "
            + "head application. Custom submit actions and field types need a new home either way, and "
            + "so does the form data already stored.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var finding in ImportFindingsPerFile(context, Namespaces, "Forms namespaces imported."))
        {
            yield return finding;
        }

        foreach (var codeFile in context.CodeFiles)
        {
            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, SubmitActionBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Custom submit action.",
                    SyntaxQueries.ClassSignature(declaration));
            }

            // These base names are generic, so only trust them next to a Forms import.
            if (!SyntaxQueries.ImportsNamespace(codeFile, Namespaces))
            {
                continue;
            }

            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, FieldBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Custom form field type.",
                    SyntaxQueries.ClassSignature(declaration));
            }
        }

        foreach (var finding in ConfigTypeFindingsPerFile(context, Namespaces, "Forms types configured."))
        {
            yield return finding;
        }

        foreach (var finding in PackageFindings(context, Packages, "Forms package referenced."))
        {
            yield return finding;
        }
    }
}
