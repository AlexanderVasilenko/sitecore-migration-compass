# Sample: a fictional legacy Sitecore XP solution

Acme is not a real customer. This folder is a small, Helix-style Sitecore XP 10.x
solution written to look like the code teams actually have in their repositories:
xDB tracking, an EXM newsletter, Sitecore Forms with a CRM submit action, Solr
computed fields, delivery-side pipeline processors, a custom data provider, a
CRM membership provider, Unicorn and TDS, and a first SCS module.

It is never built. It exists so that:

1. anyone can see what Compass reports without pointing it at their own code
   (see [docs/sample-report.md](../../docs/sample-report.md)),
2. the end-to-end tests can check that every rule still finds what it should.

Run it yourself from the repository root:

```bash
dotnet run --project src/Compass.Cli -- samples/LegacySolution --out report.md --adr decisions
```

When you add a rule, add the smallest realistic example of what it detects here.
