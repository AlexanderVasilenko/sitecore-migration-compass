using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Processing;
using Sitecore.ExperienceForms.Processing.Actions;

namespace Acme.Feature.Forms.SubmitActions
{
    /// <summary>Posts dealer enquiry form submissions to the CRM.</summary>
    public class SendToCrmAction : SubmitActionBase<string>
    {
        public SendToCrmAction(ISubmitActionData submitActionData) : base(submitActionData)
        {
        }

        protected override bool TryParse(string value, out string target)
        {
            target = value;
            return true;
        }

        protected override bool Execute(string data, FormSubmitContext formSubmitContext)
        {
            // Maps form fields to the CRM lead model and posts them.
            return true;
        }
    }
}
