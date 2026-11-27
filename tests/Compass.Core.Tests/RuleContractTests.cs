using System.Text.RegularExpressions;
using Compass.Core.Analysis;
using Xunit;

namespace Compass.Core.Tests;

/// <summary>
/// Keeps the rule set honest: every rule states the decision it forces, and
/// the published catalogue matches what is actually implemented.
/// </summary>
public class RuleContractTests
{
    private static readonly Regex RuleId = new(@"^COMP\d{3}$");

    [Fact]
    public void Rules_have_unique_well_formed_ids()
    {
        var ids = SolutionScanner.CreateDefault().Rules.Select(r => r.Descriptor.Id).ToList();

        Assert.NotEmpty(ids);
        Assert.All(ids, id => Assert.Matches(RuleId, id));
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Every_rule_states_the_decision_it_forces()
    {
        foreach (var rule in SolutionScanner.CreateDefault().Rules)
        {
            var d = rule.Descriptor;
            Assert.False(string.IsNullOrWhiteSpace(d.Title), d.Id + " has no title");
            Assert.True(d.DecisionPrompt.Length >= 80, d.Id + " decision prompt is too thin");
            Assert.True(d.DecisionPrompt.Contains("ecide", StringComparison.Ordinal), d.Id + " prompt names no decision");
            Assert.False(d.DecisionPrompt.Contains('\u2014'), d.Id + " uses an em dash; house style is plain punctuation");
        }
    }

    [Fact]
    public void Catalogue_marks_exactly_the_implemented_rules_as_done()
    {
        var implemented = SolutionScanner.CreateDefault().Rules.Select(r => r.Descriptor.Id).ToHashSet();
        var rows = File.ReadAllLines(RepositoryPaths.RuleCatalogue)
            .Where(line => line.StartsWith("| COMP", StringComparison.Ordinal))
            .Select(line => line.Split('|', StringSplitOptions.TrimEntries))
            .Select(cells => (Id: cells[1], Status: cells[^2]))
            .ToList();

        var done = rows.Where(r => r.Status == "done").Select(r => r.Id).ToHashSet();

        Assert.Equal(implemented.OrderBy(x => x), done.OrderBy(x => x));
    }
}
