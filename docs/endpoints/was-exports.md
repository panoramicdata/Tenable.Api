# Web App Scanning: Exports

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exports`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `was/v1/export/vulns` | `IWasExports.ExportFindingsAsync` | `WasExportsTests.ExportFindings_PostsEveryFilterAndIsAllowedWhenReadOnly` |
| POST | `was/v1/export/vulns/{export_uuid}/cancel` | `IWasExports.CancelAsync` | `WasExportsTests.Cancel_PostsAndIsRefusedWhenReadOnly` |
| GET | `was/v1/export/vulns/{export_uuid}/chunks/{chunk_id}` | `IWasExports.DownloadChunkAsync` | `WasExportsTests.DownloadChunk_ReturnsTheChunk` |
| GET | `was/v1/export/vulns/{export_uuid}/status` | `IWasExports.GetStatusAsync` | `WasExportsTests.GetStatus_ReadsChunks` |
| GET | `was/v1/export/vulns/status` | `IWasExports.ListAsync` | `WasExportsTests.List_ReadsJobs` |
