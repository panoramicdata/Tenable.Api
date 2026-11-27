# Vulnerability Management: Scan Exports

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scan Exports`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `scans/{scan_id}/export` | `IVmScanExports.ExportAsync` | `VmScanExportsTests.Export_PostsIndexedFiltersAndIsAllowedWhenReadOnly` |
| GET | `scans/{scan_id}/export/{file_id}/download` | `IVmScanExports.DownloadAsync` | `VmScanExportsTests.Download_GetsFile` |
| GET | `scans/{scan_id}/export/{file_id}/status` | `IVmScanExports.GetStatusAsync` | `VmScanExportsTests.GetStatus_GetsStatus` |
| GET | `scans/exports` | `IVmScanExports.ListAsync` | `VmScanExportsTests.List_SendsPagingAndMapsEveryField` |
