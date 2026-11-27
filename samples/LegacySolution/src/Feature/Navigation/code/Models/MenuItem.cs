using System.Collections.Generic;
using Glass.Mapper.Sc.Configuration.Attributes;

namespace Acme.Feature.Navigation.Models
{
    [SitecoreType(AutoMap = true)]
    public class MenuItem
    {
        public virtual string NavigationTitle { get; set; }

        [SitecoreInfo(SitecoreInfoType.Url)]
        public virtual string Url { get; set; }

        [SitecoreChildren]
        public virtual IEnumerable<MenuItem> Children { get; set; }
    }
}
