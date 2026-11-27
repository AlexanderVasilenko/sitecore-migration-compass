using Compass.Core.Analysis;
using Compass.Core.Reporting;
using Xunit;

namespace Compass.Core.Tests;

/// <summary>
/// End to end: scan the fictional legacy solution in samples/ from disk.
/// It is built so that every implemented rule has something to find, which
/// guards against silent false negatives when the scanner changes.
/// </summary>
public class SampleSolutionTests
{
    private static readonly Lazy<AnalysisResult> Result = new(() =>
        SolutionScanner.CreateDefault().Scan(AnalysisContext.Create(RepositoryPaths.SampleSolution)));

    [Fact]
    public void Sample_is_read_without_skipped_files_or_rule_errors()
    {
        Assert.Empty(Result.Value.Context.SkippedFiles);
        Assert.Empty(Result.Value.Errors);
        Assert.NotEmpty(Result.Value.Context.CodeFiles);
        Assert.NotEmpty(Result.Value.Context.ConfigFiles);
        Assert.NotEmpty(Result.Value.Context.RazorFiles);
    }

    [Fact]
    public void Every_implemented_rule_fires_on_the_sample()
    {
        var fired = Result.Value.Findings.Select(f => f.RuleId).ToHashSet();

        foreach (var rule in SolutionScanner.CreateDefault().Rules)
        {
            Assert.True(fired.Contains(rule.Descriptor.Id), rule.Descriptor.Id + " found nothing in the sample solution");
        }
    }

    [Fact]
    public void Stock_sitecore_processors_are_not_reported_as_custom()
    {
        var processorFindings = Result.Value.Findings.Where(f => f.RuleId == "COMP005").ToList();

        Assert.NotEmpty(processorFindings);
        Assert.DoesNotContain(processorFindings, f => f.Evidence.Contains("type=\"Sitecore.Pipelines", StringComparison.Ordinal));
    }

    [Fact]
    public void Central_package_versions_are_resolved()
    {
        var kernel = Result.Value.Context.PackageReferences
            .Where(p => p.Id == "Sitecore.Kernel" && !p.IsAssemblyReference)
            .ToList();

        Assert.NotEmpty(kernel);
        Assert.All(kernel, p => Assert.False(string.IsNullOrEmpty(p.Version)));
    }

    [Fact]
    public void Scans_are_deterministic()
    {
        var again = SolutionScanner.CreateDefault().Scan(AnalysisContext.Create(RepositoryPaths.SampleSolution));

        Assert.Equal(Result.Value.Findings, again.Findings);
    }

    [Fact]
    public void Reports_render_for_the_sample()
    {
        var rules = SolutionScanner.CreateDefault().Rules;

        var markdown = new MarkdownReportWriter().Write(Result.Value, rules);
        var drafts = new AdrDraftWriter().Render(Result.Value, rules);

        Assert.Contains("# Migration readiness report: LegacySolution", markdown);
        Assert.Equal(Result.Value.Findings.Select(f => f.Area).Distinct().Count(), drafts.Count);
    }
}
