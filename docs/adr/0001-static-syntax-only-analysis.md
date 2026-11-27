# ADR 0001: Static, syntax-only analysis with no build step

Status: Accepted

## Context

Readiness assessment happens early, often before the evaluating team can build
the solution: missing licences, private feeds, decade-old dependencies.
Options considered: full semantic analysis via MSBuildWorkspace, runtime
inspection of a live instance, or syntax-level static analysis.

## Decision

Syntax-level static analysis over a plain checkout. C# files are parsed with
Roslyn as syntax trees only. Config and project files are parsed as XML.
Razor views are read as text. No compilation, no restore, no running Sitecore.

## Consequences

Anyone can run Compass on any checkout in seconds, including in CI.
The price is precision: without a semantic model, rules match names and
shapes, so false positives happen. Rules are therefore written to over-report
slightly, every finding carries evidence, and a human makes the call.
Semantic analysis can be added later as an opt-in mode without breaking the
rule contract.
