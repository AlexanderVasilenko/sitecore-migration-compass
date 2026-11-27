using System.Web.Mvc;
using Acme.Feature.Navigation.Models;
using Glass.Mapper.Sc.Web.Mvc;
using Sitecore.Mvc.Controllers;

namespace Acme.Feature.Navigation.Controllers
{
    public class NavigationController : SitecoreController
    {
        private readonly IMvcContext _mvcContext;

        public NavigationController(IMvcContext mvcContext)
        {
            _mvcContext = mvcContext;
        }

        public ActionResult MainMenu()
        {
            var root = _mvcContext.GetHomeItem<MenuItem>();
            return View("~/Views/Navigation/MainMenu.cshtml", root);
        }

        public ActionResult Breadcrumb()
        {
            var current = _mvcContext.GetContextItem<MenuItem>();
            return View("~/Views/Navigation/Breadcrumb.cshtml", current);
        }
    }
}
