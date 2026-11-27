using System.Xml.Linq;
using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects pipeline processors and event handlers that point at non-Sitecore
/// types, and calls out the ones in delivery-side pipelines, whose logic will
/// never run once pages are served from Experience Edge.
/// </summary>
public sealed class CustomPipelineProcessorRule : RuleBase
{
    private static readonly HashSet<string> DeliveryPipelines = new(StringComparer.OrdinalIgnoreCase)
    {
        "preprocessRequest",
        "httpRequestBegin",
        "httpRequestProcessed",
        "httpRequestEnd",
        "getPageItem",
        "renderLayout",
        "insertRenderings",
        "renderRendering",
        "renderField",
        "getMediaStream",
        "mediaRequest",
        "getTranslation"
    };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP005",
        Title: "Custom pipeline processors and event handlers",
        Area: DecisionArea.Configuration,
        DefaultSeverity: Severity.Rework,
        DecisionPrompt:
            "Custom pipeline processors and event handlers run inside the Sitecore process. In SitecoreAI "
            + "the content management instance can still host many authoring-side customisations, but pages "
            + "are delivered through Experience Edge, so delivery-side logic never runs. Decide for each one: "
            + "keep it on the content management side, move it into the head application or middleware, "
            + "replace it with a webhook, or retire it.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var configFile in context.ConfigFiles)
        {
            foreach (var element in configFile.Document.Descendants())
            {
                var kind = element.Name.LocalName;
                if (kind is not ("processor" or "handler"))
                {
                    continue;
                }

                var type = ConfigQueries.TypeAttribute(element);
                if (type is null || ConfigQueries.IsDeleted(element) || !ConfigQueries.IsCustom(type, context))
                {
                    continue;
                }

                yield return Create(
                    configFile.Path,
                    ConfigQueries.LineOf(element),
                    Describe(element, kind, type, context),
                    ConfigQueries.StartTag(element));
            }
        }
    }

    private static string Describe(XElement element, string kind, string type, AnalysisContext context)
    {
        var origin = " (" + ConfigQueries.OriginLabel(type, context) + ")";
        var replaces = element.Attribute(ConfigQueries.PatchNamespace + "instead") is not null
            ? " It replaces a stock processor."
            : string.Empty;

        if (kind == "handler")
        {
            var eventName = (string?)element.Parent?.Attribute("name") ?? element.Parent?.Name.LocalName ?? "unknown";
            return "Custom handler for event '" + eventName + "'" + origin + "." + replaces;
        }

        var pipeline = PipelineName(element);
        if (IsDeliveryPipeline(pipeline))
        {
            return "Custom processor in delivery-side pipeline '" + pipeline + "'" + origin
                   + ": this logic will not run behind Experience Edge." + replaces;
        }

        return "Custom processor in pipeline '" + pipeline + "'" + origin + "." + replaces;
    }

    private static string PipelineName(XElement processor)
    {
        var parent = processor.Parent;
        if (parent is null)
        {
            return "unknown";
        }

        // <processors><uiDuplicateItem>...</uiDuplicateItem></processors> and similar.
        return parent.Name.LocalName;
    }

    private static bool IsDeliveryPipeline(string pipeline)
    {
        return DeliveryPipelines.Contains(pipeline)
               || pipeline.StartsWith("mvc.", StringComparison.OrdinalIgnoreCase);
    }
}
