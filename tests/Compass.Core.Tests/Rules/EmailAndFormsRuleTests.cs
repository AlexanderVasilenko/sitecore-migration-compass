using Compass.Core.Rules.Definitions;
using Xunit;

namespace Compass.Core.Tests.Rules;

public class EmailExperienceManagerRuleTests
{
    [Fact]
    public void Flags_exm_namespace_config_and_package()
    {
        var context = new ContextBuilder()
            .Code("using Sitecore.EmailCampaign.Model.Messaging;\npublic class Sample { }")
            .Config(ContextBuilder.Patch("""
                <pipelines>
                  <SendEmail>
                    <processor type="Sitecore.EmailCampaign.Cm.Pipelines.SendEmail.FillEmail, Sitecore.EmailCampaign.Cm" />
                    <processor type="Sitecore.EmailCampaign.Cm.Pipelines.SendEmail.SendEmail, Sitecore.EmailCampaign.Cm" />
                  </SendEmail>
                </pipelines>
                """))
            .Package("Sitecore.EmailCampaign.Cm", "10.4.0")
            .Build();

        var findings = new EmailExperienceManagerRule().Analyze(context).ToList();

        Assert.Equal(3, findings.Count);
        Assert.Contains(findings, f => f.Evidence.Contains("(+1 more in this file)"));
    }

    [Fact]
    public void Ignores_unrelated_sitecore_namespaces()
    {
        var context = new ContextBuilder().Code("using Sitecore.Data.Items;\npublic class Sample { }").Build();

        Assert.Empty(new EmailExperienceManagerRule().Analyze(context));
    }
}

public class FormsUsageRuleTests
{
    [Fact]
    public void Flags_custom_submit_action()
    {
        var context = new ContextBuilder().Code("""
            using Sitecore.ExperienceForms.Processing.Actions;

            public class SendToCrm : SubmitActionBase<string>
            {
            }
            """).Build();

        var findings = new FormsUsageRule().Analyze(context).ToList();

        Assert.Contains(findings, f => f.Message == "Custom submit action." && f.Evidence.Contains("SendToCrm"));
        Assert.Contains(findings, f => f.Message == "Forms namespaces imported.");
    }

    [Fact]
    public void Generic_field_base_names_need_a_forms_import()
    {
        var context = new ContextBuilder().Code("public class Thing : InputViewModel { }").Build();

        Assert.Empty(new FormsUsageRule().Analyze(context));
    }

    [Fact]
    public void Flags_wffm_package()
    {
        var context = new ContextBuilder().Package("Sitecore.WFFM.Abstractions", "9.0.0").Build();

        Assert.Single(new FormsUsageRule().Analyze(context));
    }
}
