# Decide: Serialisation

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 3 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 3 findings in this area (3 info). Each rule below names a decision the team cannot avoid.

### COMP015 Serialisation tooling state

Serialised items are the definition and content items you will move. If TDS or Unicorn is still in use, decide the path to Sitecore Content Serialization, and decide which items travel as code and which move as content.

## Evidence

- COMP015 `sitecore.json`: Sitecore Content Serialization already in use. `sitecore.json with 1 module file(s) in the checkout`
- COMP015 `src/Project/Website/code/App_Config/Include/Project/Acme.Project.Website.Serialization.config:6`: Unicorn configuration: items serialised with Unicorn. `<configuration name="Project.Website" description="Site root, settings and page templates"> (+1 more in this file)`
- COMP015 `src/Project/Website/tds/Acme.Project.Website.Master.scproj`: TDS project: items serialised with Team Development for Sitecore. `Acme.Project.Website.Master.scproj`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
