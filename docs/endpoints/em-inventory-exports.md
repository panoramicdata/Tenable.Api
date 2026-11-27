# Exposure Management: Inventory Exports

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Inventory Exports`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v1/t1/inventory/export/{export_id}/download/{chunk_id}` | `IExposureInventoryExports.DownloadChunkAsync` | `ExposureInventoryExportsTests.DownloadChunk_ReturnsTheChunk` |
| GET | `api/v1/t1/inventory/export/{export_id}/status` | `IExposureInventoryExports.GetStatusAsync` | `ExposureInventoryExportsTests.GetStatus_ReadsChunks` |
| POST | `api/v1/t1/inventory/export/assets` | `IExposureInventoryExports.ExportAssetsAsync` | `ExposureInventoryExportsTests.ExportAssets_SendsOptionsAndIsAllowedWhenReadOnly` |
| GET | `api/v1/t1/inventory/export/assets/status` | `IExposureInventoryExports.ListAssetExportsAsync` | `ExposureInventoryExportsTests.ListAssetExports_SendsStatusAndReadsJobs` |
| POST | `api/v1/t1/inventory/export/findings` | `IExposureInventoryExports.ExportFindingsAsync` | `ExposureInventoryExportsTests.ExportFindings_SendsOptionsAndIsAllowedWhenReadOnly` |
| GET | `api/v1/t1/inventory/export/findings/status` | `IExposureInventoryExports.ListFindingExportsAsync` | `ExposureInventoryExportsTests.ListFindingExports_SendsNoQueryWithoutOptions` |
