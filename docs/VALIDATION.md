# Validation against a real solution

A hand-written sample proves that rules find what they should. It cannot prove
that they stay quiet about what they should not. So before the first release,
Compass was run against [Sitecore Habitat](https://github.com/Sitecore/Habitat),
Sitecore's public Helix reference solution for XP 9.x, at commit
`ea0a593` (December 2019).

## The checkout

474 C# files, 216 configuration files, 108 Razor views and 1,966 package
references. A full scan takes under a second, with no skipped files and no
rule errors.

## What the first run got wrong

| Problem | Effect | Fix |
| --- | --- | --- |
| Unicorn's own configuration was read as customisation | 35 pipeline and event findings, plus a Blocker for Unicorn's data provider | Serialisation tooling is classified separately and left to COMP015 ([ADR 0003](adr/0003-classify-configured-types-by-origin.md)) |
| `role:require="Standalone or ContentDelivery or ContentManagement"` was treated as delivery-only | A false COMP010 finding | Only expressions that reach delivery but never content management are reported |
| Lib-folder DLL references were reported per project | 50 near-identical rows | One solution-level finding with the count of projects and assemblies |
| Every matching `using` line was its own finding | Files with four xDB imports counted as four blockers | One import finding per file |
| HintPaths into a NuGet `packages` folder looked like lib-folder references | Would double-count packages.config solutions | Those references are left to packages.config |

Each fix has a regression test.

## The result

| | First run | After tuning |
| --- | ---: | ---: |
| Blockers | 213 | 136 |
| Rework | 122 | 87 |
| Info | 100 | 50 |
| Total | 435 | 273 |

The remaining findings match what a migration architect would expect from
Habitat: xDB and xConnect throughout the Accounts and Demo features, Experience
Editor branching across most views, Unicorn as the serialisation tool, a
federated authentication provider, and Sitecore 9.2 assemblies referenced from
the installation rather than NuGet.

## Run it yourself

```bash
git clone --depth 1 https://github.com/Sitecore/Habitat.git
compass Habitat --out habitat-readiness.md --fail-on never
```

More validation runs, on public or anonymised solutions, are very welcome as
contributions.
