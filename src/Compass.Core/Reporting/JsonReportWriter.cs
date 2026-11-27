using System.Text.Json;
using Compass.Core.Analysis;
using Compass.Core.Rules;

namespace Compass.Core.Reporting;

/// <summary>
/// Machine-readable report with every finding, for CI dashboards and for
/// tracking readiness over time. The Markdown report caps rows; this does not.
/// </summary>
public sealed class JsonReportWriter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public string Write(AnalysisResult result, IReadOnlyList<IRule> rules)
    {
        var context = result.Context;
        var counts = result.Findings.GroupBy(f => f.RuleId).ToDictionary(g => g.Key, g => g.Count());

        var report = new
        {
            Tool = CompassInfo.ProductName,
            CompassInfo.Version,
            GeneratedAtUtc = DateTime.UtcNow,
            Scanned = new
            {
                Name = ReportFormatting.ScanName(context),
                CodeFiles = context.CodeFiles.Count,
                ConfigFiles = context.ConfigFiles.Count,
                RazorFiles = context.RazorFiles.Count,
                PackageReferences = context.PackageReferences.Count,
                SkippedFiles = context.SkippedFiles.Select(context.RelativePath).ToList()
            },
            Summary = new
            {
                Blockers = result.Count(Severity.Blocker),
                Rework = result.Count(Severity.Rework),
                Info = result.Count(Severity.Info),
                DecisionAreas = result.Findings.Select(f => f.Area).Distinct().Count()
            },
            Rules = rules.Select(r => new
            {
                r.Descriptor.Id,
                r.Descriptor.Title,
                Area = r.Descriptor.Area.DisplayName(),
                DefaultSeverity = r.Descriptor.DefaultSeverity.ToString(),
                r.Descriptor.DecisionPrompt,
                Findings = counts.GetValueOrDefault(r.Descriptor.Id)
            }),
            Findings = result.Findings.Select(f => new
            {
                f.RuleId,
                Severity = f.Severity.ToString(),
                Area = f.Area.DisplayName(),
                File = context.RelativePath(f.FilePath),
                f.Line,
                f.Message,
                f.Evidence
            }),
            RuleErrors = result.Errors
        };

        return JsonSerializer.Serialize(report, Options);
    }
}
