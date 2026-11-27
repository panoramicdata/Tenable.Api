# Exposure Management: Inventory

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Inventory`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v1/t1/inventory/assets/properties` | `IExposureInventory.ListAssetPropertiesAsync` | `ExposureInventoryTests.ListAssetProperties_SendsAssetClassesAndReadsProperties` |
| POST | `api/v1/t1/inventory/assets/search` | `IExposureInventory.SearchAssetsAsync` | `ExposureInventoryTests.SearchAssets_PostsQueryAndIsAllowedWhenReadOnly` |
| GET | `api/v1/t1/inventory/findings/properties` | `IExposureInventory.ListFindingPropertiesAsync` | `ExposureInventoryTests.ListFindingProperties_ReadsProperties` |
| POST | `api/v1/t1/inventory/findings/search` | `IExposureInventory.SearchFindingsAsync` | `ExposureInventoryTests.SearchFindings_PostsQueryAndIsAllowedWhenReadOnly` |
| GET | `api/v1/t1/inventory/software/properties` | `IExposureInventory.ListSoftwarePropertiesAsync` | `ExposureInventoryTests.ListSoftwareProperties_ReadsProperties` |
| POST | `api/v1/t1/inventory/software/search` | `IExposureInventory.SearchSoftwareAsync` | `ExposureInventoryTests.SearchSoftware_PostsQueryAndIsAllowedWhenReadOnly` |
