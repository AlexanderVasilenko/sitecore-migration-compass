using Sitecore.Data.Items;
using Sitecore.Tasks;

namespace Acme.Foundation.Pipelines.Tasks
{
    /// <summary>Imports the product feed every night. Triggered by a Schedule item.</summary>
    public class NightlyProductImport
    {
        public void Execute(Item[] items, CommandItem command, ScheduleItem schedule)
        {
            // Download the feed, then create or update product items under /Products.
        }
    }
}
