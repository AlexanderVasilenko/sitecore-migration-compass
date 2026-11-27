# Decide: Email and marketing automation

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 4 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 4 findings in this area (4 blocker). Each rule below names a decision the team cannot avoid.

### COMP002 Email Experience Manager and marketing automation usage

Email Experience Manager and xDB marketing automation have no equivalent inside SitecoreAI CMS. Decide per capability: move campaigns to Sitecore Send or another email platform, rebuild automation journeys in your CDP or marketing tooling, or retire them. Subscriber lists and consent records need a migration decision of their own.

## Evidence

- COMP002 `src/Feature/Newsletter/code/App_Config/Include/Feature/Acme.Feature.Newsletter.config:12`: EXM or marketing automation types configured. `<smtpSettings type="Sitecore.EDS.Core.Net.Smtp.SmtpSettings, Sitecore.EDS.Core" singleInstance="true">`
- COMP002 `src/Feature/Newsletter/code/Services/NewsletterSubscriptionService.cs:2`: EXM or marketing automation namespaces imported. `using Sitecore.EmailCampaign.Cd.Services; (+1 more)`
- COMP002 `src/Feature/Newsletter/code/packages.config:4`: EXM or marketing automation package referenced. `Sitecore.EmailCampaign.Cm 10.3.1 (1 project file)`
- COMP002 `src/Feature/Newsletter/code/packages.config:5`: EXM or marketing automation package referenced. `Sitecore.EDS.Core 10.3.1 (1 project file)`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
