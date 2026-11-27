# Attack Surface Management: Assets

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Assets`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `asset/{id}` | `IAsmAssets.GetAsync` | `AsmAssetsTests.Get_ReadsAsset` |
| GET | `asset/{id}/history` | `IAsmAssets.GetHistoryAsync` | `AsmAssetsTests.GetHistory_ReadsEvents` |
| GET | `asset/{id}/severity-breakdown` | `IAsmAssets.GetSeverityBreakdownAsync` | `AsmAssetsTests.GetSeverityBreakdown_ReadsCriteria` |
| POST | `assets` | `IAsmAssets.ListAsync` | `AsmAssetsTests.List_PostsIdsAndIsAllowedWhenReadOnly` |
| POST | `hiddenassets` | `IAsmAssets.ListArchivedAsync` | `AsmAssetsTests.ListArchived_PostsFiltersWithPaging` |
