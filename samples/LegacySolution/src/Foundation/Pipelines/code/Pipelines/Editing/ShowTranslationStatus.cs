using Sitecore.Pipelines.GetContentEditorWarnings;

namespace Acme.Foundation.Pipelines.Pipelines.Editing
{
    /// <summary>Warns authors when a language version is older than the English source.</summary>
    public class ShowTranslationStatus
    {
        public void Process(GetContentEditorWarningsArgs args)
        {
            // Compare __Updated of the current language with the en version.
        }
    }
}
