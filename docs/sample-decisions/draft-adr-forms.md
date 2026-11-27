# Decide: Forms

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 3 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 3 findings in this area (3 blocker). Each rule below names a decision the team cannot avoid.

### COMP003 Forms usage (Sitecore Forms or WFFM)

Sitecore Forms and WFFM forms do not migrate as they are. Decide per form: rebuild it with the SitecoreAI forms capability, move it to an external form service, or build it in the head application. Custom submit actions and field types need a new home either way, and so does the form data already stored.

## Evidence

- COMP003 `src/Feature/Forms/code/Acme.Feature.Forms.csproj:7`: Forms package referenced. `Sitecore.ExperienceForms 10.4.0 (1 project file)`
- COMP003 `src/Feature/Forms/code/SubmitActions/SendToCrmAction.cs:1`: Forms namespaces imported. `using Sitecore.ExperienceForms.Models; (+2 more)`
- COMP003 `src/Feature/Forms/code/SubmitActions/SendToCrmAction.cs:8`: Custom submit action. `class SendToCrmAction : SubmitActionBase<string>`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
