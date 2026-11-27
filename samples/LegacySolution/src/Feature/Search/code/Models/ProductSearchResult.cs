using Sitecore.ContentSearch;
using Sitecore.ContentSearch.SearchTypes;

namespace Acme.Feature.Search.Models
{
    public class ProductSearchResult : SearchResultItem
    {
        [IndexField("category")]
        public string Category { get; set; }

        [IndexField("price_tl")]
        public decimal Price { get; set; }
    }
}
