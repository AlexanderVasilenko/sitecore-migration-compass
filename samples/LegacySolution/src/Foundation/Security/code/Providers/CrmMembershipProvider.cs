using System.Web.Security;

namespace Acme.Foundation.Security.Providers
{
    /// <summary>Validates dealer portal logins against the CRM instead of the Sitecore core database.</summary>
    public class CrmMembershipProvider : MembershipProvider
    {
        public override bool ValidateUser(string username, string password)
        {
            // Call the CRM identity endpoint.
            return false;
        }

        public override string ApplicationName { get; set; }

        // Remaining MembershipProvider members omitted from the sample.
    }
}
