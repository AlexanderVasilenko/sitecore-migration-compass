using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace Acme.Feature.Search.ComputedFields
{
    /// <summary>Indexes the product's category path so listings can facet on it.</summary>
    public class ProductCategoryField : IComputedIndexField
    {
        public string FieldName { get; set; }

        public string ReturnType { get; set; }

        public object ComputeFieldValue(IIndexable indexable)
        {
            var item = (Item)(indexable as SitecoreIndexableItem);
            return item?.Parent?.Name;
        }
    }
}
