# Decide: Data and integrations

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 2 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 2 findings in this area (2 blocker). Each rule below names a decision the team cannot avoid.

### COMP007 Custom data providers and item providers

Custom data providers inject external data into the content tree at runtime, which SitecoreAI does not support. Decide per provider: import the data as content on a schedule, fetch it in the head application, or serve it from a separate API.

## Evidence

- COMP007 `src/Foundation/ProductCatalog/code/App_Config/Include/Foundation/Acme.Foundation.ProductCatalog.config:5`: Custom data provider registered (solution type). `<productCatalog type="Acme.Foundation.ProductCatalog.DataProviders.ProductCatalogDataProvider, Acme.Foundation.Produc...`
- COMP007 `src/Foundation/ProductCatalog/code/DataProviders/ProductCatalogDataProvider.cs:11`: Custom data or item provider. `class ProductCatalogDataProvider : DataProvider`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
