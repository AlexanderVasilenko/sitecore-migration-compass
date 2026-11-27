# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the project uses
[Semantic Versioning](https://semver.org/).

## [0.1.0] - 2026-11-27

First public release.

### Added

- Static analysis engine over a plain checkout: C# syntax trees, XML
  configuration with line numbers, Razor views as text, package references
  (including central package management and lib-folder DLL references) and
  a file inventory.
- Thirteen rules: COMP001 to COMP012 and COMP015. See the
  [rule catalogue](docs/RULE_CATALOGUE.md).
- Classification of configured types as solution, Sitecore, framework or
  external, so stock configuration is not reported.
- Markdown report, JSON report and one draft ADR per decision area.
- `compass` command-line tool, packaged as a dotnet global tool, with
  `--fail-on` thresholds for CI.
- A fictional legacy solution in `samples/` with its generated report, and
  end-to-end tests that scan it.
- Contract tests that keep rule descriptors and the catalogue honest.
- Tuned against the public Sitecore Habitat solution: serialisation tooling,
  mixed role expressions and per-project lib-folder references no longer
  produce false or duplicate findings. See [docs/VALIDATION.md](docs/VALIDATION.md).

[0.1.0]: https://github.com/AlexanderVasilenko/sitecore-migration-compass/releases/tag/v0.1.0
