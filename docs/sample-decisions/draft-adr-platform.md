# Decide: Platform

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 3 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 3 findings in this area (3 info). Each rule below names a decision the team cannot avoid.

### COMP011 Sitecore platform baseline

Confirm the source platform version and its support status, and decide whether to upgrade before migrating. The version determines the supported migration tooling, how content and serialised items can move, and how much code needs attention before migration even starts.

## Evidence

- COMP011 `(solution)`: Sitecore package baseline. `9 Sitecore package(s) across 9 project file(s); Sitecore.Kernel 10.3.1, 10.4.0`
- COMP011 `src/Feature/Newsletter/code/Acme.Feature.Newsletter.csproj:12`: Sitecore assemblies referenced from a local folder or a Sitecore install instead of NuGet. `2 assemblies in 1 project file: Sitecore.EmailCampaign, Sitecore.Kernel`
- COMP011 `src/Feature/Newsletter/code/packages.config:3`: Version drift: projects reference different versions of the same Sitecore package. `Sitecore.Kernel: 10.4.0 in 8 project files, 10.3.1 in 1 project file`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
