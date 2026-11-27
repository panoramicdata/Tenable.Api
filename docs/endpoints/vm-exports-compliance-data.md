# Vulnerability Management: Exports (Compliance Data)

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exports (Compliance Data)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `compliance/export` | `IVmComplianceExports.ExportAsync` | `VmComplianceExportsTests.Export_PostsFiltersAndIsAllowedWhenReadOnly` |
| POST | `compliance/export/{export_uuid}/cancel` | `IVmComplianceExports.CancelAsync` | `VmComplianceExportsTests.Cancel_PostsCancelAndIsRefusedWhenReadOnly` |
| GET | `compliance/export/{export_uuid}/chunks/{chunk_id}` | `IVmComplianceExports.DownloadChunkAsync` | `VmComplianceExportsTests.DownloadChunk_GetsChunkAndMapsEveryField` |
| GET | `compliance/export/{export_uuid}/status` | `IVmComplianceExports.GetStatusAsync` | `VmComplianceExportsTests.GetStatus_GetsStatusAndMapsEveryField` |
| GET | `compliance/export/status` | `IVmComplianceExports.ListJobsAsync` | `VmComplianceExportsTests.ListJobs_GetsJobsAndMapsEveryField` |
