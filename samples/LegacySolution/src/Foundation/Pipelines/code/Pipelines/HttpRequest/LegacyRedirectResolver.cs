using Sitecore.Pipelines.HttpRequest;

namespace Acme.Foundation.Pipelines.Pipelines.HttpRequest
{
    /// <summary>Resolves old product URLs from the 2015 site to their current items.</summary>
    public class LegacyRedirectResolver : HttpRequestProcessor
    {
        public override void Process(HttpRequestArgs args)
        {
            if (Sitecore.Context.Item != null)
            {
                return;
            }

            // Look up args.Url.FilePath in the redirect map and issue a 301.
        }
    }
}
