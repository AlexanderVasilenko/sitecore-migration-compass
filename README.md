# Sitecore Migration Compass

[![CI](https://github.com/AlexanderVasilenko/sitecore-migration-compass/actions/workflows/ci.yml/badge.svg)](https://github.com/AlexanderVasilenko/sitecore-migration-compass/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/SitecoreMigrationCompass.svg)](https://www.nuget.org/packages/SitecoreMigrationCompass)
[![Licence: MIT](https://img.shields.io/badge/licence-MIT-blue.svg)](LICENSE)

A migration readiness scanner for Sitecore XP and XM solutions moving to
SitecoreAI (formerly XM Cloud). Point it at a checkout and it tells you which
decisions your team cannot avoid, with the evidence for each one.

- **A readiness report** in Markdown: blockers, rework and inventory, grouped
  by decision area, every finding pinned to a file and line.
- **A draft ADR per decision area**, with the context and evidence filled in
  and the decision left to the team.
- **A JSON report** with every finding, so readiness can be tracked in CI as a
  trend rather than bought once as an audit.

No build, no NuGet restore, no running Sitecore instance. It reads the code.

## What a report looks like

From [the full sample report](docs/sample-report.md), produced by scanning the
fictional legacy solution in [samples/LegacySolution](samples/LegacySolution):

| Blockers | Rework | Info | Decision areas | Rules fired |
| ---: | ---: | ---: | ---: | ---: |
| 18 | 12 | 12 | 11 | 13 of 13 |

> **COMP007 Custom data providers and item providers** (Blocker)
>
> Custom data providers inject external data into the content tree at runtime,
> which SitecoreAI does not support. Decide per provider: import the data as
> content on a schedule, fetch it in the head application, or serve it from a
> separate API.

| Rule | Severity | Location | Finding |
| --- | --- | --- | --- |
| COMP007 | Blocker | `src/Foundation/ProductCatalog/code/DataProviders/ProductCatalogDataProvider.cs:11` | Custom data or item provider. |
| COMP005 | Rework | `src/Foundation/Pipelines/code/App_Config/Include/Foundation/Acme.Foundation.Pipelines.config:6` | Custom processor in delivery-side pipeline 'httpRequestBegin' (solution type): this logic will not run behind Experience Edge. |

The matching draft ADRs are in [docs/sample-decisions](docs/sample-decisions).
For a run against a real codebase, see [how Compass was validated](docs/VALIDATION.md)
on Sitecore's public Habitat solution.

## Quick start

Install the global tool (requires the .NET 8 SDK or later):

```bash
dotnet tool install --global SitecoreMigrationCompass
compass /path/to/your/solution --out readiness.md --adr decisions
```

Or run it from source:

```bash
git clone https://github.com/AlexanderVasilenko/sitecore-migration-compass.git
cd sitecore-migration-compass
dotnet run --project src/Compass.Cli -- /path/to/your/solution --out readiness.md --adr decisions
```

Options:

| Option | What it does |
| --- | --- |
| `-o`, `--out <file>` | Write the Markdown report to a file instead of stdout |
| `--json <file>` | Also write a JSON report with every finding |
| `--adr <directory>` | Also write one draft ADR per decision area |
| `--fail-on <level>` | Exit with code 2 when a finding reaches `blocker` (default), `rework` or `info`; `never` always exits 0 |
| `-q`, `--quiet` | No progress output and no report on stdout |
| `--list-rules` | Print the rule catalogue |

Exit codes: `0` success, `1` usage error, `2` the `--fail-on` threshold was reached.

## Use it in CI

Run it on every merge and watch the numbers fall as the migration progresses:

```yaml
- name: Migration readiness
  run: |
    dotnet tool install --global SitecoreMigrationCompass
    compass . --out readiness.md --json readiness.json --fail-on never
- uses: actions/upload-artifact@v4
  with:
    name: migration-readiness
    path: readiness.*
```

## What it checks

| ID | Rule | Default severity |
| --- | --- | --- |
| COMP001 | xDB tracking and analytics API usage | Blocker |
| COMP002 | Email Experience Manager and marketing automation usage | Blocker |
| COMP003 | Forms usage (Sitecore Forms or WFFM) | Blocker |
| COMP004 | Content Search and Solr customisation | Rework |
| COMP005 | Custom pipeline processors and event handlers | Rework |
| COMP006 | MVC renderings inventory | Info |
| COMP007 | Custom data providers and item providers | Blocker |
| COMP008 | Scheduled agents and tasks | Rework |
| COMP009 | Security, membership and identity customisation | Blocker |
| COMP010 | Configuration for content delivery servers | Info |
| COMP011 | Sitecore platform baseline | Info |
| COMP012 | Experience Editor coupled code | Rework |
| COMP015 | Serialisation tooling state | Info |

What each rule detects and the decision it forces are in the
[rule catalogue](docs/RULE_CATALOGUE.md), along with rules on the backlog.

## How it works

Static analysis over a plain checkout, from five sources of signal:

1. C# sources, parsed as Roslyn syntax trees (no compilation)
2. XML configuration, including App_Config include patches, with line numbers
3. Razor views, read as text
4. Package references from project files, `Directory.Packages.props` and
   `packages.config`, plus Sitecore DLLs referenced from a lib folder
5. The file inventory itself (TDS projects, SCS module files)

Configured types are classified as the solution's own, Sitecore's, or a third
party's, so a `<processor>` from your code and one from a module are both
reported, and stock Sitecore configuration is not.

Design decisions and their rationale are in
[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) and [docs/adr](docs/adr).

## Limitations

- Syntax-level analysis matches names and shapes, so expect occasional false
  positives. Every finding carries its evidence so a human can dismiss it fast.
- Front-end code (JSS, Content SDK, Next.js) is out of scope for now.
- Item data is out of scope: Compass reads code and configuration, not
  serialised items or databases.
- No effort estimates. Severity bands are honest; hours would be false precision.

## Why

Everyone selling you a migration also sells you the assessment. Meanwhile the
actual signals sit in your repository: xDB calls, config patches that mean
nothing in SaaS, forms, search customisations, scheduled agents. Compass reads
those signals. It will not tell you whether to migrate. It tells you which
decisions you cannot avoid, and shows you the evidence for each one.

A compass, not an autopilot: humans make the decisions, the tool gathers the
evidence.

## Origin

In April 2026 I gave a SUGCON Europe talk in London, *From Pages to Decisions:
Prepare Yourself for SitecoreAI*, arguing that 2026 is the year Sitecore
developers stop building pages and start designing decisions: a governed AI
agent runs Signal → Context → Decision → Action → Governance → Learning,
continuously, once SitecoreAI is live.

Compass runs the first half of that same pattern, deliberately, for the
decision most teams are stuck on before they ever get that far: what to do
with years of customisation that has no home in SitecoreAI. A finding is a
Signal, backed by a file and a line. Its decision area and severity are the
Context. The decision prompt names the Decision. Compass stops there on
purpose — this is not a call a system should make for you — and hands you the
two pieces the talk calls Governance instead: an audit trail and
explainability, as a draft ADR per decision area, so a person makes the call
and it stays on record for the next one.

## Contributing

Contributions are welcome, especially rules from people who have lived through
real migrations. Start with a rule proposal issue. See
[CONTRIBUTING.md](CONTRIBUTING.md).

## Licence

MIT. See [LICENSE](LICENSE). Sitecore is a trademark of Sitecore Corporation
A/S. This is an independent community project, not affiliated with or endorsed
by Sitecore.
