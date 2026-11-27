# Attack Surface Management: Assets Bulk Operations

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Assets Bulk Operations`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `asset/bulkmove` | `IAsmAssets.MoveAsync` | `AsmAssetsTests.Move_PostsIds` |
| POST | `asset/bulkmovefilter` | `IAsmAssets.MoveFilteredAsync` | `AsmAssetsTests.MoveFiltered_PostsFilters` |
| POST | `asset/hide` | `IAsmAssets.ArchiveAsync` | `AsmAssetsTests.Archive_PostsChanges` |
| POST | `asset/hidefilter` | `IAsmAssets.ArchiveFilteredAsync` | `AsmAssetsTests.ArchiveFiltered_PostsFilters` |
