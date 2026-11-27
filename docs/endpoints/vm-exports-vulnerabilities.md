# Vulnerability Management: Exports (Vulnerabilities)

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exports (Vulnerabilities)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `vulns/export` | `IVmVulnerabilityExports.ExportAsync` | `VmVulnerabilityExportsTests.Export_PostsFiltersAndIsAllowedWhenReadOnly` |
| POST | `vulns/export/{export_uuid}/cancel` | `IVmVulnerabilityExports.CancelAsync` | `VmVulnerabilityExportsTests.Cancel_PostsCancelAndIsRefusedWhenReadOnly` |
| GET | `vulns/export/{export_uuid}/chunks/{chunk_id}` | `IVmVulnerabilityExports.DownloadChunkAsync` | `VmVulnerabilityExportsTests.DownloadChunk_GetsChunkAndMapsEveryField` |
| GET | `vulns/export/{export_uuid}/status` | `IVmVulnerabilityExports.GetStatusAsync` | `VmVulnerabilityExportsTests.GetStatus_GetsStatusAndMapsEveryField` |
| GET | `vulns/export/status` | `IVmVulnerabilityExports.ListJobsAsync` | `VmVulnerabilityExportsTests.ListJobs_GetsJobsAndMapsEveryField` |
