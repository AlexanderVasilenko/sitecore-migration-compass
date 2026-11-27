using Compass.Core.Analysis;

namespace Compass.Core.Rules.Definitions;

/// <summary>
/// Detects custom membership, role and profile providers, virtual users and
/// federated authentication customisation.
/// </summary>
public sealed class SecurityCustomisationRule : RuleBase
{
    private static readonly string[] ProviderBases =
    {
        "MembershipProvider", "RoleProvider", "ProfileProvider", "SqlMembershipProvider", "SqlRoleProvider"
    };

    private static readonly string[] FederatedBases = { "IdentityProvidersProcessor" };
    private static readonly HashSet<string> ProviderSections = new(StringComparer.Ordinal) { "membership", "roleManager", "profile" };

    public override RuleDescriptor Descriptor { get; } = new(
        Id: "COMP009",
        Title: "Security, membership and identity customisation",
        Area: DecisionArea.SecurityAndIdentity,
        DefaultSeverity: Severity.Blocker,
        DecisionPrompt:
            "Custom membership, roles, virtual users and federated sign-in do not carry over to SitecoreAI. "
            + "Decide the identity strategy for each audience: the platform's own identity for content "
            + "authors, an external identity provider integrated in the head application for site visitors, "
            + "or authentication handled entirely at application level.");

    public override IEnumerable<Finding> Analyze(AnalysisContext context)
    {
        foreach (var codeFile in context.CodeFiles)
        {
            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, ProviderBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Custom membership, role or profile provider.",
                    SyntaxQueries.ClassSignature(declaration));
            }

            foreach (var (declaration, _) in SyntaxQueries.ClassesDerivingFrom(codeFile, FederatedBases))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(declaration),
                    "Federated authentication identity provider.",
                    SyntaxQueries.ClassSignature(declaration));
            }

            foreach (var invocation in SyntaxQueries.InvocationsOf(codeFile, "BuildVirtualUser"))
            {
                yield return Create(
                    codeFile.Path,
                    SyntaxQueries.LineOf(invocation),
                    "Virtual user created at runtime.",
                    SyntaxQueries.Snippet(invocation));
            }
        }

        foreach (var configFile in context.ConfigFiles)
        {
            foreach (var element in configFile.Document.Descendants().Where(e => e.Name.LocalName == "add"))
            {
                var section = element.Parent?.Parent?.Name.LocalName;
                var type = ConfigQueries.TypeAttribute(element);
                if (element.Parent?.Name.LocalName != "providers" || section is null || !ProviderSections.Contains(section)
                    || type is null || !ConfigQueries.IsCustom(type, context))
                {
                    continue;
                }

                yield return Create(
                    configFile.Path,
                    ConfigQueries.LineOf(element),
                    "Custom " + section + " provider registered (" + ConfigQueries.OriginLabel(type, context) + ").",
                    ConfigQueries.StartTag(element));
            }
        }
    }
}
