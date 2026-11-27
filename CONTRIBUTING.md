# Contributing

Thanks for considering a contribution. The most valuable thing you can bring
is field experience: rules born from a real migration are worth more than
rules born from documentation.

## Ground rules

1. Open an issue before a pull request, so scope is agreed first. For a new
   rule, use the rule proposal template.
2. One rule per pull request. Every rule ships with tests.
3. A rule must state the decision it forces, not just the problem it finds.
   If a finding does not lead to a decision, it belongs in a linter, not here.
4. False positives are acceptable at syntax level; silent false negatives are
   not. When in doubt, flag it and let a human dismiss it.
5. AI-assisted contributions are welcome. The contributor remains fully
   accountable for correctness, licensing and quality of what they submit.
6. Documentation is written in British English.

## Build and test

You need the .NET 8 SDK.

```bash
dotnet build
dotnet test
dotnet run --project src/Compass.Cli -- samples/LegacySolution
```

## Adding a rule

1. Pick or propose an entry in [docs/RULE_CATALOGUE.md](docs/RULE_CATALOGUE.md).
2. Add a class in `src/Compass.Core/Rules/Definitions` deriving from
   `RuleBase`. Rules are discovered by reflection, so there is nothing to
   register.
3. Give it a stable `COMPnnn` id and a `DecisionPrompt` that names the
   options a team has to choose between.
4. Add unit tests in `tests/Compass.Core.Tests/Rules`, using `ContextBuilder`
   so they never touch the file system.
5. Add the smallest realistic example of what it detects to
   `samples/LegacySolution`. The end-to-end tests check that every rule finds
   something there.
6. Mark the rule `done` in the catalogue and regenerate the sample output:

   ```bash
   dotnet run --project src/Compass.Cli -- samples/LegacySolution \
     --out docs/sample-report.md --adr docs/sample-decisions --fail-on never
   ```

The contract tests fail the build if a rule names no decision, or if the
catalogue and the implemented rules disagree.
