using Compass.Core.Analysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects custom scheduling agents in configuration and scheduled task
/// commands in code (the Execute(Item[], CommandItem, ScheduleItem) shape).
/// </summary>
public sealed class ScheduledTaskRule : RuleBase
{
    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP008",
        Title: "Scheduled agents and tasks",
        Area: DecisionArea.Scheduling,
        DefaultSeverity: Severity.Rework,
        DecisionPrompt:
            "Scheduled agents and task commands run inside the Sitecore process on a timer. Decide how to "
            + "re-platform each job: an external scheduler or serverless function calling the APIs, an "
            + "event-driven flow using webhooks, or retire it.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var configFile in context.ConfigFiles)
        {
            foreach (var agent in configFile.Document.Descendants().Where(e => e.Name.LocalName == "agent"))
            {
                var type = ConfigQueries.TypeAttribute(agent);
                if (type is null || ConfigQueries.IsDeleted(agent) || !ConfigQueries.IsCustom(type, context))
                {
                    continue;
                }

                var interval = (string?)agent.Attribute("interval");
                yield return Create(
                    configFile.Path,
                    ConfigQueries.LineOf(agent),
                    "Custom scheduling agent" + (interval is null ? "." : " running every " + interval + "."),
                    ConfigQueries.StartTag(agent));
            }
        }

        foreach (var codeFile in context.CodeFiles)
        {
            foreach (var method in codeFile.SyntaxTree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                var parameters = method.ParameterList.Parameters;
                if (method.Identifier.Text != "Execute" || parameters.Count < 3)
                {
                    continue;
                }

                var lastType = parameters[parameters.Count - 1].Type;
                if (lastType is null || SyntaxQueries.SimpleName(lastType) != "ScheduleItem")
                {
                    continue;
                }

                var owner = method.Parent is TypeDeclarationSyntax type ? type.Identifier.Text + "." : string.Empty;
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(method),
                    "Scheduled task command, run from a schedule item.",
                    owner + "Execute" + SyntaxQueries.Flatten(method.ParameterList.ToString()));
            }
        }
    }
}
