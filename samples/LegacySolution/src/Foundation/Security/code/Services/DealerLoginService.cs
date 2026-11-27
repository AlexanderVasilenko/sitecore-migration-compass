using Sitecore.Security.Accounts;
using Sitecore.Security.Authentication;

namespace Acme.Foundation.Security.Services
{
    /// <summary>Signs dealers in as virtual users with roles mapped from their CRM tier.</summary>
    public class DealerLoginService
    {
        public bool SignIn(string dealerId, string tier)
        {
            User user = AuthenticationManager.BuildVirtualUser(@"extranet\" + dealerId, true);
            user.Roles.Add(Role.FromName(@"extranet\Dealer " + tier));
            return AuthenticationManager.LoginVirtualUser(user);
        }
    }
}
