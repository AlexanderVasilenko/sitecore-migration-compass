using System;
using Sitecore.EmailCampaign.Cd.Services;
using Sitecore.EmailCampaign.Model.Messaging;

namespace Acme.Feature.Newsletter.Services
{
    /// <summary>Subscribes visitors to the monthly newsletter list in EXM.</summary>
    public class NewsletterSubscriptionService
    {
        private static readonly Guid MonthlyNewsletterList = new Guid("{6A1F0B0E-2B8D-4C3E-9F3A-1D2C3B4A5E6F}");

        private readonly IClientApiService _clientApiService;

        public NewsletterSubscriptionService(IClientApiService clientApiService)
        {
            _clientApiService = clientApiService;
        }

        public void Subscribe(Guid contactId)
        {
            _clientApiService.UpdateListSubscription(new UpdateListSubscriptionMessage
            {
                ListSubscribeOperation = ListSubscribeOperation.Subscribe,
                ContactIdentifier = contactId.ToString(),
                ListId = MonthlyNewsletterList
            });
        }
    }
}
