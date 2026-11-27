using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Reports which serialisation tooling the solution uses: Team Development
/// for Sitecore (TDS), Unicorn, or Sitecore Content Serialization (SCS).
/// </summary>
public sealed class SerializationToolingRule : RuleBase
{
    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP015",
        Title: "Serialisation tooling state",
        Area: DecisionArea.Serialization,
        DefaultSeverity: Severity.Info,
        DecisionPrompt:
            "Serialised items are the definition and content items you will move. If TDS or Unicorn is still "
            + "in use, decide the path to Sitecore Content Serialization, and decide which items travel as "
            + "code and which move as content.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var project in context.AllFiles.Where(f => f.EndsWith(".scproj", StringComparison.OrdinalIgnoreCase)))
        {
            yield return Create(
                project,
                0,
                "TDS project: items serialised with Team Development for Sitecore.",
                System.IO.Path.GetFileName(project));
        }

        foreach (var configFile in context.ConfigFiles)
        {
            var unicorn = configFile.Document.Descendants().FirstOrDefault(e => e.Name.LocalName == "unicorn");
            if (unicorn is null)
            {
                continue;
            }

            var configurations = unicorn.Descendants().Where(e => e.Name.LocalName == "configuration").ToList();
            var evidence = configurations.Count > 0
                ? ConfigQueries.StartTag(configurations[0]) + (configurations.Count > 1
                    ? " (+" + (configurations.Count - 1) + " more in this file)"
                    : string.Empty)
                : ConfigQueries.StartTag(unicorn);

            yield return Create(
                configFile.Path,
                ConfigQueries.LineOf(configurations.Count > 0 ? configurations[0] : unicorn),
                "Unicorn configuration: items serialised with Unicorn.",
                evidence);
        }

        var scsRoots = context.AllFiles
            .Where(f => System.IO.Path.GetFileName(f).Equals("sitecore.json", StringComparison.OrdinalIgnoreCase))
            .ToList();
        var scsModules = context.AllFiles.Count(f => f.EndsWith(".module.json", StringComparison.OrdinalIgnoreCase));

        foreach (var scsRoot in scsRoots)
        {
            yield return Create(
                scsRoot,
                0,
                "Sitecore Content Serialization already in use.",
                "sitecore.json with " + scsModules + " module file(s) in the checkout");
        }

        if (scsRoots.Count == 0 && scsModules > 0)
        {
            yield return Create(
                context.RootPath,
                0,
                "Sitecore Content Serialization module files without a sitecore.json root.",
                scsModules + " .module.json file(s)");
        }
    }
}
