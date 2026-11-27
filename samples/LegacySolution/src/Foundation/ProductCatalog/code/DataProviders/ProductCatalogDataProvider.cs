using Sitecore.Data;
using Sitecore.Data.DataProviders;
using Sitecore.Data.Items;

namespace Acme.Foundation.ProductCatalog.DataProviders
{
    /// <summary>
    /// Surfaces products from the PIM as read-only items under /sitecore/content/Acme/Products,
    /// without importing them. Classic pattern, and a classic migration blocker.
    /// </summary>
    public class ProductCatalogDataProvider : DataProvider
    {
        public override ItemDefinition GetItemDefinition(ID itemId, CallContext context)
        {
            // Map the ID to a PIM product and build an ItemDefinition on the fly.
            return null;
        }

        public override IDList GetChildIDs(ItemDefinition itemDefinition, CallContext context)
        {
            return new IDList();
        }
    }
}
