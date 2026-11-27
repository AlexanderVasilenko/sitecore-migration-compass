using System.Text.Json;
using Compass.Core.Analysis;
using Compass.Core.Reporting;
using Compass.Core.Rules;
using Xunit;

namespace Compass.Core.Tests;

public class ReportWriterTests
{
    private static (AnalysisResult Result, IReadOnlyList<IRule> Rules) Scan()
    {
        var context = new ContextBuilder()
            .Code("""
                using Sitecore.Analytics;

                public class Sample
                {
                    public string Odd() => "a|b`c";
                    public object Contact() => Tracker.Current.Contact;
                }
                """)
            .Config(ContextBuilder.Patch("""
                <scheduling>
                  <agent type="Acme.Tasks.FeedImportAgent, Acme.Tasks" method="Run" interval="00:15:00" />
                </scheduling>
                """))
            .Build();

        var scanner = SolutionScanner.CreateDefault();
        return (scanner.Scan(context), scanner.Rules);
    }

    [Fact]
    public void Markdown_report_has_summary_decisions_and_evidence()
    {
        var (result, rules) = Scan();

        var markdown = new MarkdownReportWriter().Write(result, rules);

        Assert.Contains("# Migration readiness report: fixture", markdown);
        Assert.Contains("## At a glance", markdown);
        Assert.Contains("## Decisions to make", markdown);
        Assert.Contains("### COMP001 xDB tracking and analytics API usage", markdown);
        Assert.Contains("### COMP008 Scheduled agents and tasks", markdown);
        Assert.Contains("`src/Sample.cs:1`", markdown);
        Assert.DoesNotContain("/fixture/", markdown);
    }

    [Fact]
    public void Markdown_cells_escape_pipes_and_backticks()
    {
        Assert.Equal("`a\\|b'c`", ReportFormatting.Code("a|b`c"));
    }

    [Fact]
    public void Markdown_report_explains_an_empty_result()
    {
        var context = new ContextBuilder().Code("public class Clean { }").Build();
        var scanner = SolutionScanner.CreateDefault();

        var markdown = new MarkdownReportWriter().Write(scanner.Scan(context), scanner.Rules);

        Assert.Contains("No findings.", markdown);
    }

    [Fact]
    public void Adr_drafts_are_one_per_decision_area_with_the_decision_left_open()
    {
        var (result, rules) = Scan();

        var drafts = new AdrDraftWriter().Render(result, rules);

        Assert.Equal(2, drafts.Count);
        Assert.Contains(drafts, d => d.FileName == "draft-adr-analytics-and-personalisation.md");
        Assert.Contains(drafts, d => d.FileName == "draft-adr-scheduling.md");
        Assert.All(drafts, d => Assert.Contains("- Status: Proposed", d.Content));
        Assert.All(drafts, d => Assert.Contains("## Decision\n\nTo be written by the team.", d.Content.Replace("\r\n", "\n")));
    }

    [Fact]
    public void Json_report_contains_every_finding()
    {
        var (result, rules) = Scan();

        using var json = JsonDocument.Parse(new JsonReportWriter().Write(result, rules));
        var root = json.RootElement;

        Assert.Equal(result.Findings.Count, root.GetProperty("findings").GetArrayLength());
        Assert.Equal(result.Count(Severity.Blocker), root.GetProperty("summary").GetProperty("blockers").GetInt32());
        Assert.Equal("src/Sample.cs", root.GetProperty("findings")[0].GetProperty("file").GetString());
    }
}
