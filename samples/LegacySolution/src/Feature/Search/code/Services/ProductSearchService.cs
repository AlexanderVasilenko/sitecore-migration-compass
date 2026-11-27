using System.Collections.Generic;
using System.Linq;
using Acme.Feature.Search.Models;
using Sitecore.ContentSearch;

namespace Acme.Feature.Search.Services
{
    public class ProductSearchService
    {
        public IReadOnlyList<ProductSearchResult> ByCategory(string category)
        {
            var index = ContentSearchManager.GetIndex("acme_products_web_index");
            using (var context = index.CreateSearchContext())
            {
                return context.GetQueryable<ProductSearchResult>()
                    .Where(p => p.Category == category)
                    .Take(50)
                    .ToList();
            }
        }
    }
}
