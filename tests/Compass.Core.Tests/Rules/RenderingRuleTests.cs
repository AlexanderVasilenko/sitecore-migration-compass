using Compass.Core.Rules.Definitions;
using Xunit;

namespace Compass.Core.Tests.Rules;

public class MvcRenderingInventoryRuleTests
{
    [Fact]
    public void Inventories_views_controllers_and_glass_models()
    {
        var context = new ContextBuilder()
            .Razor("<nav>@Model.Title</nav>", "/fixture/Views/Navigation/MainMenu.cshtml")
            .Razor("<ol></ol>", "/fixture/Views/Navigation/Breadcrumb.cshtml")
            .Code("""
                using Glass.Mapper.Sc;
                using Sitecore.Mvc.Controllers;

                public class NavigationController : SitecoreController
                {
                }
                """)
            .Build();

        var findings = new MvcRenderingInventoryRule().Analyze(context).ToList();

        Assert.Contains(findings, f => f.Line == 0 && f.Evidence.StartsWith("2 .cshtml file(s) in 1 folder(s)"));
        Assert.Contains(findings, f => f.Message == "MVC controller." && f.Evidence.Contains("NavigationController"));
        Assert.Contains(findings, f => f.Message.StartsWith("Glass Mapper"));
    }

    [Fact]
    public void Says_nothing_for_a_solution_without_mvc()
    {
        var context = new ContextBuilder().Code("public class Plain { }").Build();

        Assert.Empty(new MvcRenderingInventoryRule().Analyze(context));
    }
}

public class ExperienceEditorCouplingRuleTests
{
    [Fact]
    public void Flags_mode_checks_and_edit_frames_in_code()
    {
        var context = new ContextBuilder().Code("""
            public class Teaser
            {
                public bool Editing() => Sitecore.Context.PageMode.IsExperienceEditorEditing;
                public object Frame() => new Sitecore.Web.UI.WebControls.EditFrame();
            }
            """).Build();

        var findings = new ExperienceEditorCouplingRule().Analyze(context).ToList();

        Assert.Equal(2, findings.Count);
        Assert.Contains(findings, f => f.Message == "Edit frame created in code.");
    }

    [Fact]
    public void Flags_razor_lines_with_their_line_numbers()
    {
        var context = new ContextBuilder().Razor("""
            <div class="menu">
            @if (Sitecore.Context.PageMode.IsExperienceEditor)
            {
                using (Html.BeginEditFrame(Model.Item.ID.ToString(), "Menu"))
                {
                }
            }
            </div>
            """).Build();

        var findings = new ExperienceEditorCouplingRule().Analyze(context).ToList();

        Assert.Equal(2, findings.Count);
        Assert.Contains(findings, f => f.Line == 2 && f.Message == "View branches on Experience Editor mode.");
        Assert.Contains(findings, f => f.Line == 4 && f.Message == "Edit frame rendered in a view.");
    }
}
