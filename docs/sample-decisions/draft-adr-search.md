# Decide: Search

- Status: Proposed
- Date: 2026-11-27
- Deciders: to be named by the team
- Drafted by Sitecore Migration Compass 0.1.0 from 5 findings

## Context and problem statement

The readiness scan of `LegacySolution` found 5 findings in this area (4 rework, 1 info). Each rule below names a decision the team cannot avoid.

### COMP004 Content Search and Solr customisation

Content Search indexes, Solr cores and computed fields are not available in SitecoreAI. Decide per search use case: Sitecore Search, Experience Edge GraphQL queries, or an external index fed by webhooks. Computed fields usually turn into content model changes or into indexing logic in the new search pipeline.

## Evidence

- COMP004 `src/Feature/Search/code/App_Config/Include/Feature/Acme.Feature.Search.config:7`: Index defined or patched. `<index id="acme_products_web_index" type="Sitecore.ContentSearch.SolrProvider.SolrSearchIndex, Sitecore.ContentSearch...`
- COMP004 `src/Feature/Search/code/App_Config/Include/Feature/Acme.Feature.Search.config:24`: 1 computed field registered. `<fields hint="raw:AddComputedIndexField">`
- COMP004 `src/Feature/Search/code/ComputedFields/ProductCategoryField.cs:8`: Custom computed index field. `class ProductCategoryField : IComputedIndexField`
- COMP004 `src/Feature/Search/code/Services/ProductSearchService.cs:12`: Index queried directly through ContentSearchManager. `ContentSearchManager.GetIndex("acme_products_web_index")`
- COMP004 `src/Feature/Search/code/Models/ProductSearchResult.cs:6`: Custom search result model. `class ProductSearchResult : SearchResultItem`

## Options considered

To be written by the team. Start from the options each rule above names,
and record the ones you rejected and why.

## Decision

To be written by the team.

## Consequences

To be written by the team: effort, risk, what becomes easier, what becomes harder.
