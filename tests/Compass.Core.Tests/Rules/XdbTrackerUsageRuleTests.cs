using Compass.Core.Rules;
using Compass.Core.Rules.Definitions;
using Xunit;

namespace Compass.Core.Tests.Rules;

public class XdbTrackerUsageRuleTests
{
    [Fact]
    public void Flags_using_directive_for_analytics_namespace()
    {
        var context = new ContextBuilder().Code("""
            using Sitecore.Analytics;

            public class Sample
            {
            }
            """).Build();

        var finding = Assert.Single(new XdbTrackerUsageRule().Analyze(context));

        Assert.Equal("COMP001", finding.RuleId);
        Assert.Equal(Severity.Blocker, finding.Severity);
        Assert.Equal(1, finding.Line);
    }

    [Fact]
    public void Counts_several_imports_in_one_file_once()
    {
        var context = new ContextBuilder().Code("""
            using Sitecore.Analytics;
            using Sitecore.Analytics.Model;
            using Sitecore.XConnect;

            public class Sample { }
            """).Build();

        var finding = Assert.Single(new XdbTrackerUsageRule().Analyze(context));

        Assert.Equal("using Sitecore.Analytics; (+2 more)", finding.Evidence);
    }

    [Fact]
    public void Flags_tracker_member_access()
    {
        var context = new ContextBuilder().Code("""
            public class Sample
            {
                public bool IsActive() => Tracker.Current != null;
            }
            """).Build();

        var finding = Assert.Single(new XdbTrackerUsageRule().Analyze(context));

        Assert.Contains("Tracker.Current", finding.Evidence);
    }

    [Fact]
    public void Flags_fully_qualified_tracker_once()
    {
        var context = new ContextBuilder().Code("""
            public class Sample
            {
                public object Contact() => Sitecore.Analytics.Tracker.Current.Contact;
            }
            """).Build();

        var finding = Assert.Single(new XdbTrackerUsageRule().Analyze(context));

        Assert.Equal(3, finding.Line);
    }

    [Fact]
    public void Aggregates_xconnect_packages_across_projects()
    {
        var context = new ContextBuilder()
            .Package("Sitecore.XConnect", "10.4.0", "/fixture/a.csproj")
            .Package("Sitecore.XConnect", "10.4.0", "/fixture/b.csproj")
            .Build();

        var finding = Assert.Single(new XdbTrackerUsageRule().Analyze(context));

        Assert.Contains("2 project files", finding.Evidence);
    }

    [Fact]
    public void Ignores_clean_code()
    {
        var context = new ContextBuilder().Code("""
            using System;

            public class Sample
            {
                public string Greet() => "hello";
            }
            """).Build();

        Assert.Empty(new XdbTrackerUsageRule().Analyze(context));
    }
}
