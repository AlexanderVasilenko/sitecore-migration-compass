# Decide: Security and identity

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 3 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 3 findings in this area (3 blocker). Each rule below names a decision the team cannot avoid.

### COMP009 Security, membership and identity customisation

Custom membership, roles, virtual users and federated sign-in do not carry over to SitecoreAI. Decide the identity strategy for each audience: the platform's own identity for content authors, an external identity provider integrated in the head application for site visitors, or authentication handled entirely at application level.

## Evidence

- COMP009 `src/Foundation/Security/code/Providers/CrmMembershipProvider.cs:6`: Custom membership, role or profile provider. `class CrmMembershipProvider : MembershipProvider`
- COMP009 `src/Foundation/Security/code/Services/DealerLoginService.cs:11`: Virtual user created at runtime. `AuthenticationManager.BuildVirtualUser(@"extranet\" + dealerId, true)`
- COMP009 `src/Project/Website/code/Web.config:11`: Custom membership provider registered (solution type). `<add name="crm" type="Acme.Foundation.Security.Providers.CrmMembershipProvider, Acme.Foundation.Security" application...`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
