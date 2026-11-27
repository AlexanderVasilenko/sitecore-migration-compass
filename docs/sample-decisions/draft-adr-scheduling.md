# Decide: Scheduling

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 2 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 2 findings in this area (2 rework). Each rule below names a decision the team cannot avoid.

### COMP008 Scheduled agents and tasks

Scheduled agents and task commands run inside the Sitecore process on a timer. Decide how to re-platform each job: an external scheduler or serverless function calling the APIs, an event-driven flow using webhooks, or retire it.

## Evidence

- COMP008 `src/Foundation/Pipelines/code/App_Config/Include/Foundation/Acme.Foundation.Pipelines.config:25`: Custom scheduling agent running every 00:30:00. `<agent type="Acme.Foundation.Pipelines.Tasks.CacheWarmupAgent, Acme.Foundation.Pipelines" method="Run" interval="00:3...`
- COMP008 `src/Foundation/Pipelines/code/Tasks/NightlyProductImport.cs:9`: Scheduled task command, run from a schedule item. `NightlyProductImport.Execute(Item[] items, CommandItem command, ScheduleItem schedule)`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
