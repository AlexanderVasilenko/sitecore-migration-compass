# ADR 0003: Classify configured types by origin

Status: Accepted

## Context

Sitecore configuration is full of type references: pipeline processors, event
handlers, scheduling agents, data providers, membership providers. A checked-in
App_Config folder can easily hold thousands of them, and most are Sitecore's
own. Reporting all of them would bury the signal; reporting only types from
the solution's own assemblies would miss third-party modules, which need a
migration decision just as much.

Without a build there is no assembly metadata to ask, so the classification
has to come from the checkout itself.

Options considered:

1. Treat everything outside `Sitecore.*` as custom.
2. Require users to list their own namespaces in a settings file.
3. Infer the solution's namespaces from the C# code in the checkout, and
   classify every configured type against them.

## Decision

Option 3, with two refinements. A type is:

- **Solution** when its full name sits under a namespace declared by the
  scanned C# code, or starts with the Helix-style `Sitecore.Feature.`,
  `Sitecore.Foundation.` or `Sitecore.Project.` prefixes that Habitat-derived
  solutions often kept;
- **Sitecore** when it otherwise starts with `Sitecore.`;
- **Framework** when it starts with `System.` or `Microsoft.`;
- **Tooling** when it belongs to development-time serialisation tooling
  (`Unicorn.`, `Rainbow.`, `Kamsar.WebConsole.`), which installs dozens of
  processors, handlers and a data provider of its own;
- **External** otherwise: a third-party module, or code that lives outside
  this checkout.

Rules report Solution and External types, and say which one in the finding.
Sitecore, Framework and Tooling types are not reported; serialisation tooling
is reported once, by COMP015, as the decision it really is.

The Tooling class was added after a validation run against Sitecore Habitat,
where Unicorn's own configuration produced 35 pipeline findings and a false
Blocker for its data provider (see [VALIDATION.md](../VALIDATION.md)).

## Consequences

No configuration is needed, and findings say whether the code is yours or a
module's, which changes who owns the decision. One gap remains: a type in a
`Sitecore.*` namespace outside the Helix prefixes, whose source is not in the
scanned checkout, is treated as Sitecore's and not reported. That is rare, and
a settings file to declare extra namespaces can be added later without
changing the rule contract.
