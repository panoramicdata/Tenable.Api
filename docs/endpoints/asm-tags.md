# Attack Surface Management: Tags

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Tags`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `tag/{id}/delete` | `IAsmTags.DeleteAsync` | `AsmTagsTests.Delete_PostsToTag` |
| POST | `tag/{id}/edit` | `IAsmTags.UpdateAsync` | `AsmTagsTests.Update_PostsFormToTag` |
| POST | `tag/create` | `IAsmTags.CreateAsync` | `AsmTagsTests.Create_PostsFormAndReadsTag` |
| GET | `tags` | `IAsmTags.ListAsync` | `AsmTagsTests.List_SendsRecentAndReadsTags` |
| POST | `tags/bulkadd` | `IAsmTags.AddToAssetsAsync` | `AsmTagsTests.AddToAssets_PostsJson` |
| POST | `tags/bulkaddfilter` | `IAsmTags.AddToFilteredAssetsAsync` | `AsmTagsTests.AddToFilteredAssets_PostsFilters` |
| POST | `tags/bulkremove` | `IAsmTags.RemoveFromAssetsAsync` | `AsmTagsTests.RemoveFromAssets_PostsJson` |
| POST | `tags/bulkremovefilter` | `IAsmTags.RemoveFromFilteredAssetsAsync` | `AsmTagsTests.RemoveFromFilteredAssets_PostsFilters` |
| POST | `tags/search` | `IAsmTags.SearchAsync` | `AsmTagsTests.Search_PostsKeywordAndIsAllowedWhenReadOnly` |
