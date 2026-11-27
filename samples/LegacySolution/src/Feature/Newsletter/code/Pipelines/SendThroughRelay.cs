namespace Acme.Feature.Newsletter.Pipelines
{
    /// <summary>Replaces the stock EXM send step to route mail through the corporate relay.</summary>
    public class SendThroughRelay
    {
        public void Process(object args)
        {
            // Relay-specific headers and retry policy live here.
        }
    }
}
