# Rule catalogue

The catalogue is the product; the scanner is just how it executes. Every rule
names the decision it forces, because a finding that leads to no decision
belongs in a linter, not here.

Status legend: `done` implemented with tests, `backlog` agreed but not yet
implemented. A test keeps this table honest: the build fails if a rule is
implemented but not marked `done`, or marked `done` but not implemented.

| ID | Title | Area | Default severity | Detects | Decision it forces | Status |
| --- | --- | --- | --- | --- | --- | --- |
| COMP001 | xDB tracking and analytics API usage | Analytics and personalisation | Blocker | `Sitecore.Analytics` and `Sitecore.XConnect` imports, `Tracker.*` access, xDB packages | Per feature: CDP and Personalize, the head application, or retire; plus what happens to collected data | done |
| COMP002 | Email Experience Manager and marketing automation usage | Email and marketing automation | Blocker | EXM, EDS and marketing automation imports, configured types and packages | Sitecore Send or another email platform, rebuilt journeys, or retire; plus subscriber and consent data | done |
| COMP003 | Forms usage (Sitecore Forms or WFFM) | Forms | Blocker | Forms and WFFM imports, custom submit actions and field types, configured types, packages | Per form: SitecoreAI forms, an external service, or the head application; plus stored form data | done |
| COMP004 | Content Search and Solr customisation | Search | Rework | Computed fields, search result models, `ContentSearchManager.GetIndex` calls, index definitions, computed field registrations | Sitecore Search, Experience Edge GraphQL, or an external index | done |
| COMP005 | Custom pipeline processors and event handlers | Configuration | Rework | `<processor>` and `<handler>` patches pointing at non-Sitecore types, with delivery-side pipelines called out | Keep on content management, move to the head or middleware, a webhook, or retire | done |
| COMP006 | MVC renderings inventory | Rendering | Info | Razor views, MVC controllers, Glass Mapper imports | Size of the headless rebuild; components to consolidate rather than port | done |
| COMP007 | Custom data providers and item providers | Data and integrations | Blocker | `DataProvider` and `ItemProvider` subclasses, provider registrations | Import as content, fetch in the head, or a separate API | done |
| COMP008 | Scheduled agents and tasks | Scheduling | Rework | Custom `<agent>` registrations, `Execute(Item[], CommandItem, ScheduleItem)` task commands | External scheduler or function, webhooks, or retire | done |
| COMP009 | Security, membership and identity customisation | Security and identity | Blocker | Membership, role and profile providers, virtual users, federated identity providers, provider registrations | Identity strategy per audience: authors, site visitors, applications | done |
| COMP010 | Configuration for content delivery servers | Configuration | Info | `role:require` patches that include ContentDelivery | Confirm obsolete, or move the behaviour into the head | done |
| COMP011 | Sitecore platform baseline | Platform | Info | Sitecore package versions, version drift between projects, Sitecore DLLs referenced from a lib folder | Source version and support status; upgrade before migrating or not | done |
| COMP012 | Experience Editor coupled code | Rendering | Rework | `PageMode.IsExperienceEditor` checks and edit frames, in code and in Razor views | Editing approach per component in the Pages editor | done |
| COMP013 | Media handling customisation | Media | Rework | Custom media providers, media request handlers, media configuration | Media strategy: platform media library, DAM, or external storage | backlog |
| COMP014 | Session-dependent delivery code | Platform | Blocker | Session state used in delivery-side code paths | Stateless delivery design for the head application | backlog |
| COMP015 | Serialisation tooling state | Serialisation | Info | TDS projects, Unicorn configurations, SCS `sitecore.json` and module files | Path to Sitecore Content Serialization; items as code versus content | done |

## Ideas not yet catalogued

Good starting points for a first contribution. Open a rule proposal issue
before writing code, so the decision prompt is agreed first.

- Sitecore PowerShell Extensions scripts and script modules stored as items.
- Custom Content Editor field types and editors.
- Multi-site definitions and site-resolving customisation.
- Third-party search providers (Coveo and similar) configured in the solution.
- Experience Commerce usage.

## Conventions

- Ids are stable forever. A retired rule keeps its id and is marked `retired`.
- Severity meanings: **Blocker** means a decision must exist before migration
  starts. **Rework** means effort inside a known path. **Info** means
  inventory that shapes scope.
- A rule may emit an individual finding at a different severity from its
  default when the evidence is weaker or stronger (for example, a search
  result model is Info inside the Rework search rule).
- Every rule must fill "Decision it forces". If it cannot, it is not a
  Compass rule.
