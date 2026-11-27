using Compass.Core.Analysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects Content Search customisation: custom indexes, computed fields,
/// custom search result models and direct index queries.
/// </summary>
public sealed class ContentSearchCustomisationRule : RuleBase
{
    private static readonly string[] ComputedFieldBases = { "IComputedIndexField", "AbstractComputedIndexField" };
    private static readonly string[] SearchResultBases = { "SearchResultItem" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP004",
        Title: "Content Search and Solr customisation",
        Area: DecisionArea.Search,
        DefaultSeverity: Severity.Rework,
        DecisionPrompt:
            "Content Search indexes, Solr cores and computed fields are not available in SitecoreAI. "
            + "Decide per search use case: Sitecore Search, Experience Edge GraphQL queries, or an external "
            + "index fed by webhooks. Computed fields usually turn into content model changes or into "
            + "indexing logic in the new search pipeline.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var codeFile in context.CodeFiles)
        {
            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, ComputedFieldBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Custom computed index field.",
                    SyntaxQueries.ClassSignature(declaration));
            }

            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, SearchResultBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Custom search result model.",
                    SyntaxQueries.ClassSignature(declaration),
                    Severity.Info);
            }

            foreach (var invocation in SyntaxQueries.InvocationsOf(codeFile, "GetIndex"))
            {
                if (invocation.Expression is MemberAccessExpressionSyntax memberAccess
                    && memberAccess.Expression.ToString().EndsWith("ContentSearchManager", StringComparison.Ordinal))
                {
                    yield return Create(
                        codeFile.Path,
                        SyntaxQueries.LineOf(invocation),
                        "Index queried directly through ContentSearchManager.",
                        SyntaxQueries.Snippet(invocation));
                }
            }
        }

        foreach (var configFile in context.ConfigFiles)
        {
            foreach (var element in configFile.Document.Descendants())
            {
                if (ConfigQueries.IsDeleted(element))
                {
                    continue;
                }

                if (element.Name.LocalName == "index"
                    && element.Attribute("id") is not null
                    && ConfigQueries.HasAncestor(element, "contentSearch"))
                {
                    yield return Create(
                        configFile.Path,
                        ConfigQueries.LineOf(element),
                        "Index defined or patched.",
                        ConfigQueries.StartTag(element));
                }

                var hint = (string?)element.Attribute("hint");
                if (hint is not null && hint.Contains("AddComputedIndexField", StringComparison.OrdinalIgnoreCase))
                {
                    var registrations = element.Elements().Count(e => !ConfigQueries.IsDeleted(e));
                    if (registrations > 0)
                    {
                        yield return Create(
                            configFile.Path,
                            ConfigQueries.LineOf(element),
                            registrations == 1
                                ? "1 computed field registered."
                                : registrations + " computed fields registered.",
                            ConfigQueries.StartTag(element));
                    }
                }
            }
        }
    }
}
