using System.Text;
using Compass.Core.Analysis;
using Compass.Core.Rules;

namespace Compass.Core.Reporting;

/// <summary>
/// Writes one draft ADR per decision area that has findings. The draft carries
/// the context and the evidence. The decision itself is left to the team:
/// Compass is a compass, not an autopilot.
/// </summary>
public sealed class AdrDraftWriter
{
    public int MaxEvidenceLines { get; init; } = 15;

    /// <summary>Writes the drafts and returns how many files were written.</summary>
    public int Write(AnalysisResult result, IReadOnlyList<IRule> rules, string directory)
    {
        Directory.CreateDirectory(directory);

        var written = 0;
        foreach (var (fileName, content) in Render(result, rules))
        {
            File.WriteAllText(System.IO.Path.Combine(directory, fileName), content);
            written++;
        }

        return written;
    }

    /// <summary>The drafts as (file name, Markdown) pairs, without touching the file system.</summary>
    public IReadOnlyList<(string FileName, string Content)> Render(AnalysisResult result, IReadOnlyList<IRule> rules)
    {
        var context = result.Context;
        var descriptors = rules.ToDictionary(r => r.Descriptor.Id, r => r.Descriptor);
        var drafts = new List<(string, string)>();

        foreach (var area in ReportFormatting.AreasBySeverity(result.Findings))
        {
            var findings = area.ToList();
            var sb = new StringBuilder();

            sb.AppendLine("# Decide: " + area.Key.DisplayName());
            sb.AppendLine();
            sb.AppendLine("- Status: Proposed");
            sb.AppendLine("- Date: " + DateTime.UtcNow.ToString("yyyy-MM-dd"));
            sb.AppendLine("- Deciders: to be named by the team");
            sb.AppendLine("- Drafted by " + CompassInfo.ProductName + " " + CompassInfo.Version
                + " from " + ReportFormatting.Plural(findings.Count, "finding", "findings"));
            sb.AppendLine();

            sb.AppendLine("## Context and problem statement");
            sb.AppendLine();
            var breakdown = new[] { Severity.Blocker, Severity.Rework, Severity.Info }
                .Select(s => (Severity: s, Count: findings.Count(f => f.Severity == s)))
                .Where(x => x.Count > 0)
                .Select(x => x.Count + " " + x.Severity.ToString().ToLowerInvariant());

            sb.AppendLine("The readiness scan of `" + ReportFormatting.ScanName(context) + "` found "
                + ReportFormatting.Plural(findings.Count, "finding", "findings") + " in this area ("
                + string.Join(", ", breakdown) + "). "
                + "Each rule below names a decision the team cannot avoid.");

            foreach (var ruleId in findings.Select(f => f.RuleId).Distinct().OrderBy(id => id, StringComparer.Ordinal))
            {
                if (!descriptors.TryGetValue(ruleId, out var descriptor))
                {
                    continue;
                }

                sb.AppendLine();
                sb.AppendLine("### " + descriptor.Id + " " + descriptor.Title);
                sb.AppendLine();
                sb.AppendLine(descriptor.DecisionPrompt);
            }

            sb.AppendLine();
            sb.AppendLine("## Evidence");
            sb.AppendLine();
            foreach (var finding in findings.Take(MaxEvidenceLines))
            {
                sb.AppendLine("- " + finding.RuleId + " `" + ReportFormatting.Location(context, finding) + "`: "
                    + finding.Message + " " + ReportFormatting.Code(finding.Evidence, 120));
            }
            if (findings.Count > MaxEvidenceLines)
            {
                sb.AppendLine("- and " + (findings.Count - MaxEvidenceLines) + " more, see the full report.");
            }

            sb.AppendLine();
            sb.AppendLine("## Options considered");
            sb.AppendLine();
            sb.AppendLine("To be written by the team. Start from the options each rule above names,");
            sb.AppendLine("and record the ones you rejected and why.");
            sb.AppendLine();
            sb.AppendLine("## Decision");
            sb.AppendLine();
            sb.AppendLine("To be written by the team.");
            sb.AppendLine();
            sb.AppendLine("## Consequences");
            sb.AppendLine();
            sb.AppendLine("To be written by the team: effort, risk, what becomes easier, what becomes harder.");

            drafts.Add(("draft-adr-" + area.Key.Slug() + ".md", sb.ToString()));
        }

        return drafts;
    }
}
