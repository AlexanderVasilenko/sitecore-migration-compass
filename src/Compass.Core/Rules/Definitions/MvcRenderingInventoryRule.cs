using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Inventories the server-side rendering layer that a headless rebuild
/// replaces: Razor views, MVC controllers and Glass Mapper models.
/// </summary>
public sealed class MvcRenderingInventoryRule : RuleBase
{
    private static readonly string[] ControllerBases = { "Controller", "SitecoreController", "GlassController" };
    private static readonly string[] GlassNamespaces = { "Glass.Mapper" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP006",
        Title: "MVC renderings inventory",
        Area: DecisionArea.Rendering,
        DefaultSeverity: Severity.Info,
        DecisionPrompt:
            "Every MVC rendering becomes a component in the head application. Use this inventory to size "
            + "the rebuild, and decide which components to consolidate or drop rather than port one-to-one.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        if (context.RazorFiles.Count > 0)
        {
            var folders = context.RazorFiles
                .Select(f => System.IO.Path.GetDirectoryName(f.Path) ?? string.Empty)
                .Distinct(StringComparer.Ordinal)
                .Count();

            yield return Create(
                context.RootPath,
                0,
                "Razor views found. Each one is server-side markup the head application replaces.",
                context.RazorFiles.Count + " .cshtml file(s) in " + folders + " folder(s)");
        }

        foreach (var codeFile in context.CodeFiles)
        {
            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, ControllerBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "MVC controller.",
                    SyntaxQueries.ClassSignature(declaration));
            }

            var glassImport = SyntaxQueries.UsingsMatching(codeFile, GlassNamespaces).FirstOrDefault();
            if (glassImport is not null)
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(glassImport),
                    "Glass Mapper in use: the model is tied to server-side rendering.",
                    SyntaxQueries.Snippet(glassImport));
            }
        }
    }
}
