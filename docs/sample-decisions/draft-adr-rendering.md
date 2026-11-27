# Decide: Rendering

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 6 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 6 findings in this area (2 rework, 4 info). Each rule below names a decision the team cannot avoid.

### COMP006 MVC renderings inventory

Every MVC rendering becomes a component in the head application. Use this inventory to size the rebuild, and decide which components to consolidate or drop rather than port one-to-one.

### COMP012 Experience Editor coupled code

Code that branches on Experience Editor mode or renders edit frames assumes server-side rendering inside Sitecore. Decide per component how editing works in the SitecoreAI Pages editor: plain field editing, component fields and datasources, or dropping the custom editing affordance.

## Evidence

- COMP012 `src/Feature/Navigation/code/Views/Navigation/MainMenu.cshtml:4`: View branches on Experience Editor mode. `@if (Sitecore.Context.PageMode.IsExperienceEditor)`
- COMP012 `src/Feature/Navigation/code/Views/Navigation/MainMenu.cshtml:6`: Edit frame rendered in a view. `using (Html.BeginEditFrame(Model.Id.ToString(), "Navigation"))`
- COMP006 `(solution)`: Razor views found. Each one is server-side markup the head application replaces. `2 .cshtml file(s) in 1 folder(s)`
- COMP006 `src/Feature/Navigation/code/Controllers/NavigationController.cs:3`: Glass Mapper in use: the model is tied to server-side rendering. `using Glass.Mapper.Sc.Web.Mvc;`
- COMP006 `src/Feature/Navigation/code/Controllers/NavigationController.cs:8`: MVC controller. `class NavigationController : SitecoreController`
- COMP006 `src/Feature/Navigation/code/Models/MenuItem.cs:2`: Glass Mapper in use: the model is tied to server-side rendering. `using Glass.Mapper.Sc.Configuration.Attributes;`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
