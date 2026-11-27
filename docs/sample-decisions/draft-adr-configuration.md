# Decide: Configuration

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 5 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 5 findings in this area (4 rework, 1 info). Each rule below names a decision the team cannot avoid.

### COMP005 Custom pipeline processors and event handlers

Custom pipeline processors and event handlers run inside the Sitecore process. In SitecoreAI the content management instance can still host many authoring-side customisations, but pages are delivered through Experience Edge, so delivery-side logic never runs. Decide for each one: keep it on the content management side, move it into the head application or middleware, replace it with a webhook, or retire it.

### COMP010 Configuration for content delivery servers

Configuration that only applies to content delivery servers has no home in SitecoreAI: delivery moves to Experience Edge and the head application. Decide for each patch whether it is obsolete, or whether the behaviour it configures has to move into the head.

## Evidence

- COMP005 `src/Feature/Newsletter/code/App_Config/Include/Feature/Acme.Feature.Newsletter.config:6`: Custom processor in pipeline 'SendEmail' (solution type). It replaces a stock processor. `<processor type="Acme.Feature.Newsletter.Pipelines.SendThroughRelay, Acme.Feature.Newsletter" patch:instead="processo...`
- COMP005 `src/Foundation/Pipelines/code/App_Config/Include/Foundation/Acme.Foundation.Pipelines.config:6`: Custom processor in delivery-side pipeline 'httpRequestBegin' (solution type): this logic will not run behind Experience Edge. `<processor type="Acme.Foundation.Pipelines.Pipelines.HttpRequest.LegacyRedirectResolver, Acme.Foundation.Pipelines" p...`
- COMP005 `src/Foundation/Pipelines/code/App_Config/Include/Foundation/Acme.Foundation.Pipelines.config:13`: Custom processor in pipeline 'getContentEditorWarnings' (solution type). `<processor type="Acme.Foundation.Pipelines.Pipelines.Editing.ShowTranslationStatus, Acme.Foundation.Pipelines" />`
- COMP005 `src/Foundation/Pipelines/code/App_Config/Include/Foundation/Acme.Foundation.Pipelines.config:19`: Custom handler for event 'publish:end' (solution type). `<handler type="Acme.Foundation.Pipelines.Events.PublishNotificationHandler, Acme.Foundation.Pipelines" method="OnPubl...`
- COMP010 `src/Foundation/Pipelines/code/App_Config/Include/Foundation/Acme.Foundation.Pipelines.config:28`: Patch applies to content delivery servers but not to content management. `<settings role:require="ContentDelivery"> (+1 more in this file)`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
