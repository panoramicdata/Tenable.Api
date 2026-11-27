# Web App Scanning: Scans

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scans`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/export/{scan_id}` | `IWasScans.DownloadDebugInfoAsync` | `WasScansTests.DownloadDebugInfo_ReturnsTheFile` |
| POST | `api/v3/was/import` | `IWasScans.ImportAsync` | `WasScansTests.Import_PostsTheFileAsFiledata` |
| POST | `was/v2/configs/{config_id}/scans` | `IWasScans.LaunchAsync` | `WasScansTests.Launch_PostsToConfiguration` |
| POST | `was/v2/configs/{config_id}/scans/search` | `IWasScans.SearchAsync` | `WasScansTests.Search_PostsFilterAndIsAllowedWhenReadOnly` |
| GET | `was/v2/scans/{scan_id}` | `IWasScans.GetAsync` | `WasScansTests.Get_ReadsScan` |
| PATCH | `was/v2/scans/{scan_id}` | `IWasScans.UpdateStatusAsync` | `WasScansTests.UpdateStatus_PatchesRequestedAction` |
| DELETE | `was/v2/scans/{scan_id}` | `IWasScans.DeleteAsync` | `WasScansTests.Delete_DeletesScan` |
| GET | `was/v2/scans/{scan_id}/notes` | `IWasScans.ListNotesAsync` | `WasScansTests.ListNotes_SendsPagingAndReadsNotes` |
| GET | `was/v2/scans/{scan_id}/report` | `IWasScans.DownloadReportAsync` | `WasScansTests.DownloadReport_SendsTheFormatAndReturnsTheFile` |
| PUT | `was/v2/scans/{scan_id}/report` | `IWasScans.GenerateReportAsync` | `WasScansTests.GenerateReport_PutsTheFormatAsContentType` |
| POST | `was/v2/scans/{scan_id}/vulnerabilities/search` | `IWasScans.SearchVulnerabilitiesAsync` | `WasScansTests.SearchVulnerabilities_PostsFilterAndIsAllowedWhenReadOnly` |
