# Architecture

Compass practises what it preaches: the significant choices below are made
explicitly, with rationale, and the most consequential ones are recorded as
ADRs in [docs/adr](adr).

## The pipeline

```
solution checkout
      |
      v
AnalysisContext.Create()        one pass over the file system:
      |                         .cs      -> Roslyn syntax trees
      |                         .config  -> XDocument with line numbers
      |                         .cshtml  -> raw text
      |                         .csproj, .props, packages.config -> package refs
      |                         every file path -> inventory
      v
SolutionScanner.Scan()          every IRule sees the same context and emits
      |                         Findings: evidence, not verdicts. A rule that
      |                         throws is recorded and skipped, never fatal.
      v
AnalysisResult
      |
      +--> MarkdownReportWriter  at a glance, decisions to make, evidence
      +--> JsonReportWriter      every finding, for CI and trend tracking
      +--> AdrDraftWriter        one draft ADR per decision area
```

## Decisions

**D1. Static, syntax-only analysis. No build required.**
The audience is a team evaluating a migration, often before anyone has the
solution compiling locally. Requiring MSBuild, NuGet restore or a running
instance would kill adoption at the door. Consequence: no semantic model, so
rules match names and shapes and accept occasional false positives. A human
confirms every finding. See [ADR 0001](adr/0001-static-syntax-only-analysis.md).

**D2. Rules are code with declarative descriptors.**
Detection logic needs the full power of Roslyn, but everything a reader cares
about (id, title, area, severity, the decision it forces) is data on a
descriptor record. Reports, catalogues and draft ADRs are generated from
descriptors. A contract test fails the build if a rule names no decision.
See [ADR 0002](adr/0002-rules-as-code-with-descriptors.md).

**D3. Findings are evidence, not verdicts.**
A finding carries file, line and the offending snippet. The tool never says
"you cannot migrate". It says "here are 47 places where you use xDB, decide
what happens to them". Decision-driven, by construction.

**D4. Configured types are classified by origin.**
A `<processor type="...">` only matters if it is customisation. Compass treats
a type as the solution's own when its namespace is declared in the scanned
C# code, as Sitecore's when it starts with `Sitecore.` (except Helix-style
`Sitecore.Feature.*`, `Sitecore.Foundation.*` and `Sitecore.Project.*`), and
as serialisation tooling for Unicorn and Rainbow, and as external otherwise.
External types are reported too, because a third-party module needs a
decision as much as your own code does. Tooling is left to COMP015.
See [ADR 0003](adr/0003-classify-configured-types-by-origin.md).

**D5. Output is Markdown, JSON and draft ADRs.**
Markdown goes into pull requests, wikis and tickets without friction, so it
caps evidence rows per rule to stay readable. JSON carries every finding for
CI dashboards. Draft ADRs give teams a running start on recording decisions.
SARIF for code-scanning integration is a candidate for later.

**D6. Reports never contain absolute paths.**
Reports get shared with vendors and partners. They name the scanned folder
and use paths relative to it, with forward slashes on every OS.

**D7. net8.0 LTS, one production dependency.**
Microsoft.CodeAnalysis.CSharp only. A long-term support target maximises the
audience for a global tool.

**D8. CI-friendly exit codes.**
`0` success, `1` usage error, `2` when a finding reaches the `--fail-on`
level (blocker by default). Teams can wire Compass into CI and treat
readiness as a trend line rather than a one-off consultancy deliverable.

## Non-goals for now

- Migrating anything. Compass reads; it never writes to your solution.
- Front-end and JSS or Content SDK analysis. Different toolchain, possibly a
  sibling project later.
- Effort estimation in hours. Numbers would be false precision; severity
  bands are honest.

## Known limitations

- Code inside inactive `#if` blocks is not analysed.
- Razor views are scanned as text, not compiled, so detection there is
  token-based.
- Item data (templates, renderings and content in serialised items or
  databases) is out of scope; Compass reads the code and configuration.
