# Attack Surface Management: Inventory

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Inventory`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `inventories/create` | `IAsmInventories.CreateAsync` | `AsmInventoriesTests.Create_SendsQuery` |
| POST | `inventories/delete` | `IAsmInventories.LeaveAsync` | `AsmInventoriesTests.Leave_SendsInventoryId` |
| GET | `inventories/list` | `IAsmInventories.ListAsync` | `AsmInventoriesTests.List_ReadsInventories` |
| POST | `inventory` | `IAsmInventories.ListAssetsAsync` | `AsmInventoriesTests.ListAssets_PostsFiltersAndReadsPage` |
| PATCH | `inventory/current` | `IAsmInventories.UpdateCurrentAsync` | `AsmInventoriesTests.UpdateCurrent_PatchesSettings` |
| GET | `inventory/limit` | `IAsmInventories.GetAssetLimitAsync` | `AsmInventoriesTests.GetAssetLimit_ReadsLimit` |
