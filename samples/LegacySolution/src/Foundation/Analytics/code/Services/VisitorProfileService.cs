using Sitecore.Analytics;
using Sitecore.Analytics.Tracking;

namespace Acme.Foundation.Analytics.Services
{
    /// <summary>Reads and enriches the current visitor's xDB contact.</summary>
    public class VisitorProfileService
    {
        public bool HasActiveSession()
        {
            return Tracker.Current != null && Tracker.Current.IsActive;
        }

        public void RegisterGoal(string goalName)
        {
            if (!HasActiveSession())
            {
                return;
            }

            var page = Tracker.Current.CurrentPage;
            page.Register(goalName, string.Empty);
        }

        public string GetPreferredRegion()
        {
            Contact contact = Tracker.Current.Contact;
            return contact?.Identifiers.Count > 0 ? "known" : "anonymous";
        }
    }
}
