using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compass.Core.Analysis;

/// <summary>
/// Syntax-level helpers shared by rules. No semantic model is available by
/// design (see ADR 0001), so everything here matches names and shapes.
/// </summary>
internal static class SyntaxQueries
{
    private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled);

    public static int LineOf(SyntaxNode node)
    {
        return node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
    }

    /// <summary>True when the name equals a prefix or sits below it ("Sitecore.Analytics.Tracking").</summary>
    public static bool MatchesNamespace(string name, IEnumerable<string> prefixes)
    {
        return prefixes.Any(p => name.Equals(p, StringComparison.Ordinal)
                                 || name.StartsWith(p + ".", StringComparison.Ordinal));
    }

    public static IEnumerable<UsingDirectiveSyntax> UsingsMatching(CodeFile file, IReadOnlyList<string> prefixes)
    {
        return file.SyntaxTree.GetRoot()
            .DescendantNodes()
            .OfType<UsingDirectiveSyntax>()
            .Where(u => u.Name is not null && MatchesNamespace(u.Name.ToString(), prefixes));
    }

    public static bool ImportsNamespace(CodeFile file, IReadOnlyList<string> prefixes)
    {
        return UsingsMatching(file, prefixes).Any();
    }

    /// <summary>Classes whose base list names one of the given types (generic arity ignored).</summary>
    public static IEnumerable<(ClassDeclarationSyntax Class, BaseTypeSyntax BaseType)> ClassesDerivingFrom(
        CodeFile file,
        IReadOnlyCollection<string> baseTypeNames)
    {
        foreach (var declaration in file.SyntaxTree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            if (declaration.BaseList is null)
            {
                continue;
            }

            foreach (var baseType in declaration.BaseList.Types)
            {
                if (baseTypeNames.Contains(SimpleName(baseType.Type)))
                {
                    yield return (declaration, baseType);
                    break;
                }
            }
        }
    }

    /// <summary>Invocations such as <c>X.GetIndex(...)</c> or <c>GetIndex(...)</c>.</summary>
    public static IEnumerable<InvocationExpressionSyntax> InvocationsOf(CodeFile file, string methodName)
    {
        return file.SyntaxTree.GetRoot()
            .DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Where(i => i.Expression switch
            {
                MemberAccessExpressionSyntax m => SimpleName(m.Name) == methodName,
                SimpleNameSyntax s => SimpleName(s) == methodName,
                _ => false
            });
    }

    /// <summary>"Sitecore.Data.DataProviders.DataProvider" and "List&lt;T&gt;" become "DataProvider" and "List".</summary>
    public static string SimpleName(TypeSyntax type)
    {
        return type switch
        {
            QualifiedNameSyntax qualified => SimpleName(qualified.Right),
            AliasQualifiedNameSyntax alias => SimpleName(alias.Name),
            GenericNameSyntax generic => generic.Identifier.Text,
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            _ => type.ToString()
        };
    }

    public static string ClassSignature(ClassDeclarationSyntax declaration)
    {
        var signature = "class " + declaration.Identifier.Text;
        if (declaration.BaseList is not null)
        {
            signature += " : " + string.Join(", ", declaration.BaseList.Types.Select(t => t.Type.ToString()));
        }

        return signature;
    }

    /// <summary>Single-line, length-capped source text for evidence.</summary>
    public static string Snippet(SyntaxNode node, int maxLength = 120)
    {
        return Flatten(node.ToString(), maxLength);
    }

    public static string Flatten(string text, int maxLength = 120)
    {
        var flat = Whitespace.Replace(text, " ").Trim();
        return flat.Length <= maxLength ? flat : flat[..(maxLength - 3)] + "...";
    }
}
