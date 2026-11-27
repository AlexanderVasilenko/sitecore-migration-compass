using Compass.Core.Rules;
using Compass.Core.Rules.Definitions;
using Xunit;

namespace Compass.Core.Tests.Rules;

public class CustomDataProviderRuleTests
{
    [Fact]
    public void Flags_sitecore_data_provider_subclass_and_registration()
    {
        var context = new ContextBuilder()
            .Code("""
                using Sitecore.Data.DataProviders;

                namespace Acme.Catalog
                {
                    public class ProductDataProvider : DataProvider { }
                }
                """)
            .Config(ContextBuilder.Patch("""
                <dataProviders>
                  <productCatalog type="Acme.Catalog.ProductDataProvider, Acme.Catalog" />
                </dataProviders>
                """))
            .Build();

        var findings = new CustomDataProviderRule().Analyze(context).ToList();

        Assert.Equal(2, findings.Count);
        Assert.All(findings, f => Assert.Equal(Severity.Blocker, f.Severity));
    }

    [Fact]
    public void Ignores_unrelated_classes_called_data_provider()
    {
        var context = new ContextBuilder().Code("public class Report : DataProvider { }").Build();

        Assert.Empty(new CustomDataProviderRule().Analyze(context));
    }
}

public class ScheduledTaskRuleTests
{
    [Fact]
    public void Flags_custom_agent_and_task_command()
    {
        var context = new ContextBuilder()
            .Config(ContextBuilder.Patch("""
                <scheduling>
                  <agent type="Sitecore.Tasks.CleanupAgent" method="Run" interval="06:00:00" />
                  <agent type="Acme.Tasks.FeedImportAgent, Acme.Tasks" method="Run" interval="00:15:00" />
                </scheduling>
                """))
            .Code("""
                public class NightlyImport
                {
                    public void Execute(Item[] items, CommandItem command, ScheduleItem schedule) { }
                }
                """)
            .Build();

        var findings = new ScheduledTaskRule().Analyze(context).ToList();

        Assert.Equal(2, findings.Count);
        Assert.Contains(findings, f => f.Message == "Custom scheduling agent running every 00:15:00.");
        Assert.Contains(findings, f => f.Evidence.StartsWith("NightlyImport.Execute("));
    }
}

public class SecurityCustomisationRuleTests
{
    [Fact]
    public void Flags_membership_provider_virtual_user_and_registration()
    {
        var context = new ContextBuilder()
            .Code("""
                using System.Web.Security;

                namespace Acme.Security
                {
                    public class CrmMembershipProvider : MembershipProvider { }

                    public class Login
                    {
                        public void SignIn(string name) => Sitecore.Security.Authentication.AuthenticationManager.BuildVirtualUser(name, true);
                    }
                }
                """)
            .Config("""
                <configuration>
                  <system.web>
                    <membership defaultProvider="sitecore">
                      <providers>
                        <add name="sitecore" type="Sitecore.Security.SitecoreMembershipProvider, Sitecore.Kernel" />
                        <add name="sql" type="System.Web.Security.SqlMembershipProvider" />
                        <add name="crm" type="Acme.Security.CrmMembershipProvider, Acme.Security" />
                      </providers>
                    </membership>
                  </system.web>
                </configuration>
                """, "/fixture/web.config")
            .Build();

        var findings = new SecurityCustomisationRule().Analyze(context).ToList();

        Assert.Equal(3, findings.Count);
        Assert.Contains(findings, f => f.Message == "Custom membership provider registered (solution type).");
        Assert.Contains(findings, f => f.Message == "Virtual user created at runtime.");
    }
}

public class ContentDeliveryRoleConfigRuleTests
{
    [Fact]
    public void Flags_one_finding_per_file_with_a_count()
    {
        var context = new ContextBuilder().Config(ContextBuilder.Patch("""
            <settings role:require="ContentDelivery">
              <setting name="Acme.CacheSize" value="200MB" />
            </settings>
            <sites>
              <site name="acme" role:require="Standalone or ContentDelivery" />
            </sites>
            <pipelines role:require="ContentManagement" />
            <events role:require="Standalone or ContentDelivery or ContentManagement" />
            """)).Build();

        var finding = Assert.Single(new ContentDeliveryRoleConfigRule().Analyze(context));

        Assert.Equal(3, finding.Line);
        Assert.Contains("(+1 more in this file)", finding.Evidence);
    }

    [Fact]
    public void Delivery_only_means_never_reaching_content_management()
    {
        Assert.True(ContentDeliveryRoleConfigRule.IsDeliveryOnly("ContentDelivery"));
        Assert.True(ContentDeliveryRoleConfigRule.IsDeliveryOnly("Standalone or ContentDelivery"));
        Assert.True(ContentDeliveryRoleConfigRule.IsDeliveryOnly("!ContentManagement"));
        Assert.True(ContentDeliveryRoleConfigRule.IsDeliveryOnly("ContentDelivery and !ContentManagement"));
        Assert.False(ContentDeliveryRoleConfigRule.IsDeliveryOnly("ContentDelivery or ContentManagement"));
        Assert.False(ContentDeliveryRoleConfigRule.IsDeliveryOnly("Standalone or ContentDelivery or ContentManagement"));
        Assert.False(ContentDeliveryRoleConfigRule.IsDeliveryOnly("ContentManagement or DedicatedDispatch"));
    }
}

public class SitecorePackageBaselineRuleTests
{
    [Fact]
    public void Reports_baseline_drift_and_lib_folder_references()
    {
        var context = new ContextBuilder()
            .Package("Sitecore.Kernel", "10.4.0", "/fixture/a.csproj")
            .Package("Sitecore.Kernel", "10.3.1", "/fixture/b.csproj")
            .Package("Sitecore.Mvc", "10.4.0", "/fixture/a.csproj")
            .Package("Sitecore.Kernel", null, "/fixture/legacy.csproj", assembly: true)
            .Package("Newtonsoft.Json", "13.0.3", "/fixture/a.csproj")
            .Build();

        var findings = new SitecorePackageBaselineRule().Analyze(context).ToList();

        Assert.Contains(findings, f => f.Line == 0 && f.Evidence.Contains("Sitecore.Kernel 10.3.1, 10.4.0"));
        Assert.Contains(findings, f => f.Message.StartsWith("Version drift")
                                       && f.Evidence == "Sitecore.Kernel: 10.3.1 in 1 project file, 10.4.0 in 1 project file");
        Assert.Contains(findings, f => f.Message.Contains("local folder") && f.FilePath == "/fixture/legacy.csproj"
                                       && f.Evidence == "1 assembly in 1 project file: Sitecore.Kernel");
        Assert.DoesNotContain(findings, f => f.Evidence.Contains("Newtonsoft"));
    }
}

public class SerializationToolingRuleTests
{
    [Fact]
    public void Reports_tds_unicorn_and_scs()
    {
        var context = new ContextBuilder()
            .File("/fixture/src/Project/Website/tds/Acme.Master.scproj")
            .File("/fixture/sitecore.json")
            .File("/fixture/src/Feature/Navigation/Acme.Feature.Navigation.module.json")
            .Config(ContextBuilder.Patch("""
                <unicorn>
                  <configurations>
                    <configuration name="Acme.Project.Website" description="Templates and content" />
                    <configuration name="Acme.Feature.Search" />
                  </configurations>
                </unicorn>
                """))
            .Build();

        var findings = new SerializationToolingRule().Analyze(context).ToList();

        Assert.Equal(3, findings.Count);
        Assert.Contains(findings, f => f.Message.StartsWith("TDS project"));
        Assert.Contains(findings, f => f.Message.StartsWith("Unicorn") && f.Evidence.Contains("(+1 more in this file)"));
        Assert.Contains(findings, f => f.Evidence == "sitecore.json with 1 module file(s) in the checkout");
    }
}
