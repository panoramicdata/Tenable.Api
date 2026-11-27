# Vulnerability Management: Exports (Assets)

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exports (Assets)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `assets/export` | `IVmAssetExports.ExportAsync` | `VmAssetExportsTests.Export_PostsChunkSizeAndFiltersAndIsAllowedWhenReadOnly` |
| POST | `assets/export/{export_uuid}/cancel` | `IVmAssetExports.CancelAsync` | `VmAssetExportsTests.Cancel_PostsCancelAndIsRefusedWhenReadOnly` |
| GET | `assets/export/{export_uuid}/chunks/{chunk_id}` | `IVmAssetExports.DownloadChunkAsync`, `IVmAssetExports.DownloadChunkV2Async` | `VmAssetExportsTests.DownloadChunk_GetsVersion1ChunkAndMapsEveryField`, `VmAssetExportsTests.DownloadChunkV2_GetsVersion2ChunkAndMapsEveryField` |
| GET | `assets/export/{export_uuid}/status` | `IVmAssetExports.GetStatusAsync` | `VmAssetExportsTests.GetStatus_GetsStatusAndMapsEveryField` |
| GET | `assets/export/status` | `IVmAssetExports.ListJobsAsync` | `VmAssetExportsTests.ListJobs_GetsJobsAndMapsEveryField` |
| POST | `assets/v2/export` | `IVmAssetExports.ExportV2Async` | `VmAssetExportsTests.ExportV2_PostsTypesAndIsAllowedWhenReadOnly` |
