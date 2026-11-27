# Vulnerability Management: Filters

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Filters`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `exposure-response/combinations/allowed/filters` | `IVmFilters.ListCombinationFiltersAsync` | `VmFiltersTests.ListCombinationFilters_GetsFiltersAndMapsEveryField` |
| GET | `filters/credentials` | `IVmFilters.ListCredentialFiltersAsync` | `VmFiltersTests.ListCredentialFilters_GetsFilters` |
| GET | `filters/reports/export` | `IVmFilters.ListReportFiltersAsync` | `VmFiltersTests.ListReportFilters_GetsFiltersAndMapsEveryField` |
| GET | `filters/scans/agents` | `IVmFilters.ListAgentFiltersAsync` | `VmFiltersTests.ListAgentFilters_GetsFiltersAndMapsEveryField` |
| GET | `filters/scans/reports` | `IVmFilters.ListScanFiltersAsync` | `VmFiltersTests.ListScanFilters_GetsFilters` |
| GET | `filters/scans/reports/history` | `IVmFilters.ListScanHistoryFiltersAsync` | `VmFiltersTests.ListScanHistoryFilters_GetsFilters` |
| GET | `filters/workbenches/assets` | `IVmFilters.ListWorkbenchAssetFiltersAsync` | `VmFiltersTests.ListWorkbenchAssetFilters_GetsFilters` |
| POST | `filters/workbenches/assets (deprecated)` | | |
| GET | `filters/workbenches/vulnerabilities` | `IVmFilters.ListWorkbenchVulnerabilityFiltersAsync` | `VmFiltersTests.ListWorkbenchVulnerabilityFilters_GetsFilters` |
| POST | `filters/workbenches/vulnerabilities (deprecated)` | | |
