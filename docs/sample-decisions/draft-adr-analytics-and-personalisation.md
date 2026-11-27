# Decide: Analytics and personalisation

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 6 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 6 findings in this area (6 blocker). Each rule below names a decision the team cannot avoid.

### COMP001 xDB tracking and analytics API usage

xDB tracking, xConnect or analytics APIs are in use, and none of them exist in SitecoreAI. Decide per feature: rebuild it on the CDP and Personalize capabilities, move the logic into the head application, or retire it. Decide separately what happens to the contact and interaction data already collected.

## Evidence

- COMP001 `src/Foundation/Analytics/code/Acme.Foundation.Analytics.csproj:7`: xDB or xConnect package referenced. `Sitecore.Analytics 10.4.0 (1 project file)`
- COMP001 `src/Foundation/Analytics/code/Acme.Foundation.Analytics.csproj:8`: xDB or xConnect package referenced. `Sitecore.XConnect 10.4.0 (1 project file)`
- COMP001 `src/Foundation/Analytics/code/Services/VisitorProfileService.cs:1`: xDB or xConnect namespaces imported. `using Sitecore.Analytics; (+1 more)`
- COMP001 `src/Foundation/Analytics/code/Services/VisitorProfileService.cs:11`: xDB Tracker API accessed. `Tracker.Current`
- COMP001 `src/Foundation/Analytics/code/Services/VisitorProfileService.cs:21`: xDB Tracker API accessed. `Tracker.Current`
- COMP001 `src/Foundation/Analytics/code/Services/VisitorProfileService.cs:27`: xDB Tracker API accessed. `Tracker.Current`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
