using Compass.Core.Rules;
using Compass.Core.Rules.Definitions;
using Xunit;

namespace Compass.Core.Tests.Rules;

public class ContentSearchCustomisationRuleTests
{
    [Fact]
    public void Flags_computed_field_and_direct_index_query()
    {
        var context = new ContextBuilder().Code("""
            using Sitecore.ContentSearch;
            using Sitecore.ContentSearch.ComputedFields;

            public class CategoryField : IComputedIndexField
            {
                public object ComputeFieldValue(IIndexable indexable) => null;
            }

            public class Service
            {
                public void Query() => ContentSearchManager.GetIndex("sitecore_web_index");
            }
            """).Build();

        var findings = new ContentSearchCustomisationRule().Analyze(context).ToList();

        Assert.Contains(findings, f => f.Message == "Custom computed index field.");
        Assert.Contains(findings, f => f.Message.Contains("ContentSearchManager"));
    }

    [Fact]
    public void Flags_index_definition_and_computed_field_registrations()
    {
        var context = new ContextBuilder().Config(ContextBuilder.Patch("""
            <contentSearch>
              <configuration>
                <indexes>
                  <index id="acme_products_index" type="Sitecore.ContentSearch.SolrProvider.SolrSearchIndex, Sitecore.ContentSearch.SolrProvider" />
                </indexes>
              </configuration>
              <indexConfigurations>
                <defaultSolrIndexConfiguration>
                  <documentOptions>
                    <fields hint="raw:AddComputedIndexField">
                      <field fieldName="category">Acme.Search.CategoryField, Acme.Search</field>
                      <field fieldName="price">Acme.Search.PriceField, Acme.Search</field>
                    </fields>
                  </documentOptions>
                </defaultSolrIndexConfiguration>
              </indexConfigurations>
            </contentSearch>
            """)).Build();

        var findings = new ContentSearchCustomisationRule().Analyze(context).ToList();

        Assert.Contains(findings, f => f.Message == "Index defined or patched." && f.Evidence.Contains("acme_products_index"));
        Assert.Contains(findings, f => f.Message == "2 computed fields registered.");
    }
}

public class CustomPipelineProcessorRuleTests
{
    private const string Solution = """
        namespace Acme.Foundation.Pipelines
        {
            public class LegacyRedirectResolver { }
        }
        """;

    [Fact]
    public void Flags_solution_processor_in_delivery_pipeline()
    {
        var context = new ContextBuilder()
            .Code(Solution)
            .Config(ContextBuilder.Patch("""
                <pipelines>
                  <httpRequestBegin>
                    <processor type="Acme.Foundation.Pipelines.LegacyRedirectResolver, Acme.Foundation.Pipelines"
                               patch:after="processor[@type='Sitecore.Pipelines.HttpRequest.ItemResolver, Sitecore.Kernel']" />
                  </httpRequestBegin>
                </pipelines>
                """))
            .Build();

        var finding = Assert.Single(new CustomPipelineProcessorRule().Analyze(context));

        Assert.Contains("delivery-side pipeline 'httpRequestBegin'", finding.Message);
        Assert.Contains("solution type", finding.Message);
        Assert.Equal(Severity.Rework, finding.Severity);
    }

    [Fact]
    public void Ignores_stock_and_deleted_processors()
    {
        var context = new ContextBuilder().Config(ContextBuilder.Patch("""
            <pipelines>
              <httpRequestBegin>
                <processor type="Sitecore.Pipelines.HttpRequest.DeviceResolver, Sitecore.Kernel" />
                <processor type="Acme.Legacy.Thing, Acme.Legacy">
                  <patch:delete />
                </processor>
              </httpRequestBegin>
            </pipelines>
            """)).Build();

        Assert.Empty(new CustomPipelineProcessorRule().Analyze(context));
    }

    [Fact]
    public void Flags_event_handler_with_event_name()
    {
        var context = new ContextBuilder().Config(ContextBuilder.Patch("""
            <events>
              <event name="item:saved">
                <handler type="Acme.Events.ItemSavedHandler, Acme.Events" method="OnItemSaved" />
              </event>
            </events>
            """)).Build();

        var finding = Assert.Single(new CustomPipelineProcessorRule().Analyze(context));

        Assert.Contains("event 'item:saved'", finding.Message);
        Assert.Contains("outside this checkout", finding.Message);
    }

    [Fact]
    public void Leaves_serialisation_tooling_to_its_own_rule()
    {
        var context = new ContextBuilder().Config(ContextBuilder.Patch("""
            <pipelines>
              <httpRequestBegin>
                <processor type="Unicorn.ControlPanel.UnicornControlPanelPipelineProcessor, Unicorn" />
              </httpRequestBegin>
            </pipelines>
            <events>
              <event name="role:created">
                <handler type="Unicorn.Roles.Events.UnicornRolesEventHandler, Unicorn.Roles" method="RoleCreated" />
              </event>
            </events>
            """)).Build();

        Assert.Empty(new CustomPipelineProcessorRule().Analyze(context));
    }

    [Fact]
    public void Treats_helix_style_sitecore_namespaces_as_solution_code()
    {
        var context = new ContextBuilder().Config(ContextBuilder.Patch("""
            <pipelines>
              <getContentEditorWarnings>
                <processor type="Sitecore.Foundation.Editing.Warnings.ShowLockOwner, Sitecore.Foundation.Editing" />
              </getContentEditorWarnings>
            </pipelines>
            """)).Build();

        var finding = Assert.Single(new CustomPipelineProcessorRule().Analyze(context));

        Assert.Contains("pipeline 'getContentEditorWarnings'", finding.Message);
        Assert.DoesNotContain("delivery-side", finding.Message);
    }
}
