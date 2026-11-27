using System;

namespace Acme.Foundation.Pipelines.Events
{
    /// <summary>Posts a message to the content team's channel when a publish finishes.</summary>
    public class PublishNotificationHandler
    {
        public void OnPublishEnd(object sender, EventArgs args)
        {
            // Build the summary and post it to the webhook URL from settings.
        }
    }
}
