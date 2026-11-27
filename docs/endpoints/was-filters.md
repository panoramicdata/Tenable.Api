# Web App Scanning: Filters

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Filters`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `was/v2/configs/{config_id}/scans/filters` | `IWasFilters.ListScanFiltersAsync` | `WasFiltersTests.ListScanFilters_GetsFiltersOfConfiguration` |
| GET | `was/v2/configs/filters` | `IWasFilters.ListConfigFiltersAsync` | `WasFiltersTests.ListConfigFilters_ReadsFilters` |
| GET | `was/v2/scans/{scan_id}/vulnerabilities/filters` | `IWasFilters.ListScanVulnerabilityFiltersAsync` | `WasFiltersTests.ListScanVulnerabilityFilters_GetsFiltersOfScan` |
| GET | `was/v2/user-templates/filters` | `IWasFilters.ListUserTemplateFiltersAsync` | `WasFiltersTests.ListUserTemplateFilters_GetsFilters` |
| GET | `was/v2/vulnerabilities/filters` | `IWasFilters.ListVulnerabilityFiltersAsync` | `WasFiltersTests.ListVulnerabilityFilters_GetsFilters` |
