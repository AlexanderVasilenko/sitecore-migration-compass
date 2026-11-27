using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Compass.Core.Analysis;

/// <summary>Where a type referenced from configuration comes from.</summary>
internal enum TypeOrigin
{
    /// <summary>Declared by C# code in the scanned checkout.</summary>
    Solution,

    /// <summary>Shipped by Sitecore.</summary>
    Sitecore,

    /// <summary>Shipped by .NET (System.*, Microsoft.*).</summary>
    Framework,

    /// <summary>Development-time serialisation tooling (Unicorn, Rainbow), reported by COMP015 instead.</summary>
    Tooling,

    /// <summary>Anything else: a third-party module, or code that lives outside this checkout.</summary>
    External
}

/// <summary>Helpers for Sitecore XML configuration and include patches.</summary>
internal static class ConfigQueries
{
    public static readonly XNamespace PatchNamespace = "http://www.sitecore.net/xmlconfig/";
    public static readonly XNamespace RoleNamespace = "http://www.sitecore.net/xmlconfig/role/";

    // Serialisation tooling installs many processors and providers of its own; COMP015 reports it once.
    private static readonly string[] ToolingPrefixes =
    {
        "Unicorn.", "Rainbow.", "Kamsar.WebConsole."
    };

    // Habitat-style solutions often keep these prefixes for their own code.
    private static readonly string[] HelixStylePrefixes =
    {
        "Sitecore.Feature.", "Sitecore.Foundation.", "Sitecore.Project."
    };

    public static int LineOf(XObject node)
    {
        return node is IXmlLineInfo info && info.HasLineInfo() ? info.LineNumber : 0;
    }

    /// <summary>The value of a plain (non-namespaced) type attribute, if present.</summary>
    public static string? TypeAttribute(XElement element)
    {
        return (string?)element.Attribute("type");
    }

    /// <summary>"Acme.Pipelines.Foo, Acme.Pipelines" becomes "Acme.Pipelines.Foo".</summary>
    public static string TypeName(string typeReference)
    {
        var comma = typeReference.IndexOf(',');
        return (comma >= 0 ? typeReference[..comma] : typeReference).Trim();
    }

    public static TypeOrigin Classify(string typeReference, AnalysisContext context)
    {
        var typeName = TypeName(typeReference);

        if (context.DeclaredNamespaces.Any(ns => typeName.StartsWith(ns + ".", StringComparison.Ordinal)))
        {
            return TypeOrigin.Solution;
        }

        if (HelixStylePrefixes.Any(p => typeName.StartsWith(p, StringComparison.Ordinal)))
        {
            return TypeOrigin.Solution;
        }

        if (ToolingPrefixes.Any(p => typeName.StartsWith(p, StringComparison.Ordinal)))
        {
            return TypeOrigin.Tooling;
        }

        if (typeName.StartsWith("Sitecore.", StringComparison.Ordinal))
        {
            return TypeOrigin.Sitecore;
        }

        if (typeName.StartsWith("System.", StringComparison.Ordinal)
            || typeName.StartsWith("Microsoft.", StringComparison.Ordinal))
        {
            return TypeOrigin.Framework;
        }

        return TypeOrigin.External;
    }

    /// <summary>True for types Compass treats as customisation: the solution's own or a third party's.</summary>
    public static bool IsCustom(string typeReference, AnalysisContext context)
    {
        return Classify(typeReference, context) is TypeOrigin.Solution or TypeOrigin.External;
    }

    public static string OriginLabel(string typeReference, AnalysisContext context)
    {
        return Classify(typeReference, context) == TypeOrigin.Solution
            ? "solution type"
            : "non-Sitecore type from a module or code outside this checkout";
    }

    /// <summary>True when a patch removes the element, so it no longer applies.</summary>
    public static bool IsDeleted(XElement element)
    {
        return element.Elements(PatchNamespace + "delete").Any()
               || element.Attribute(PatchNamespace + "delete") is not null;
    }

    public static bool HasAncestor(XElement element, string localName)
    {
        return element.Ancestors().Any(a => a.Name.LocalName == localName);
    }

    /// <summary>The opening tag of an element, as it would appear in the file, capped for reports.</summary>
    public static string StartTag(XElement element, int maxLength = 160)
    {
        var sb = new StringBuilder("<");
        sb.Append(QualifiedName(element, element.Name));
        foreach (var attribute in element.Attributes().Where(a => !a.IsNamespaceDeclaration))
        {
            sb.Append(' ')
                .Append(QualifiedName(element, attribute.Name))
                .Append("=\"")
                .Append(attribute.Value)
                .Append('"');
        }

        sb.Append(element.HasElements || !string.IsNullOrEmpty(element.Value) ? ">" : " />");

        var text = sb.ToString();
        return text.Length <= maxLength ? text : text[..(maxLength - 3)] + "...";
    }

    private static string QualifiedName(XElement scope, XName name)
    {
        if (name.Namespace == XNamespace.None)
        {
            return name.LocalName;
        }

        var prefix = scope.GetPrefixOfNamespace(name.Namespace);
        return string.IsNullOrEmpty(prefix) ? name.LocalName : prefix + ":" + name.LocalName;
    }
}
