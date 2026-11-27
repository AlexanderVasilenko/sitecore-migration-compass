using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects custom data providers and item providers: code that injects
/// external data into the content tree at runtime.
/// </summary>
public sealed class CustomDataProviderRule : RuleBase
{
    private static readonly string[] ProviderBases = { "DataProvider", "ItemProvider" };
    private static readonly string[] SitecoreDataNamespaces = { "Sitecore.Data" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP007",
        Title: "Custom data providers and item providers",
        Area: DecisionArea.DataAndIntegrations,
        DefaultSeverity: Severity.Blocker,
        DecisionPrompt:
            "Custom data providers inject external data into the content tree at runtime, which SitecoreAI "
            + "does not support. Decide per provider: import the data as content on a schedule, fetch it in "
            + "the head application, or serve it from a separate API.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var codeFile in context.CodeFiles)
        {
            // "DataProvider" is a common name, so require a Sitecore.Data import or a qualified base type.
            var importsSitecoreData = SyntaxQueries.ImportsNamespace(codeFile, SitecoreDataNamespaces);
            foreach (var (declaration, baseType) in SyntaxQueries.ClassesDerivingFrom(codeFile, ProviderBases))
            {
                var qualified = baseType.Type.ToString().StartsWith("Sitecore.", StringComparison.Ordinal);
                if (!importsSitecoreData && !qualified)
                {
                    continue;
                }

                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Custom data or item provider.",
                    SyntaxQueries.ClassSignature(declaration));
            }
        }

        foreach (var configFile in context.ConfigFiles)
        {
            foreach (var element in configFile.Document.Descendants())
            {
                var type = ConfigQueries.TypeAttribute(element);
                var parent = element.Parent?.Name.LocalName;
                var grandparent = element.Parent?.Parent?.Name.LocalName;
                var isProviderRegistration = element.Name.LocalName == "dataProvider"
                                             || parent == "dataProviders"
                                             || (parent == "providers" && grandparent == "itemManager");

                if (type is null || !isProviderRegistration || ConfigQueries.IsDeleted(element)
                    || !ConfigQueries.IsCustom(type, context))
                {
                    continue;
                }

                yield return Create(
                    configFile.Path,
                    ConfigQueries.LineOf(element),
                    "Custom data provider registered (" + ConfigQueries.OriginLabel(type, context) + ").",
                    ConfigQueries.StartTag(element));
            }
        }
    }
}
