# Vulnerability Management: Reports

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Reports`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `reports/export` | `IVmReports.ExportAsync` | `VmReportsTests.Export_PostsTemplateAndFiltersAndIsAllowedWhenReadOnly` |
| GET | `reports/export/{report_uuid}/download` | `IVmReports.DownloadAsync` | `VmReportsTests.Download_GetsPdf` |
| GET | `reports/export/{report_uuid}/status` | `IVmReports.GetStatusAsync` | `VmReportsTests.GetStatus_GetsStatusAndReadsState` |
