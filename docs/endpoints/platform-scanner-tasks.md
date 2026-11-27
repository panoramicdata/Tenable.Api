# Tenable Platform & Settings: Scanner Tasks

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scanner Tasks`).

| Method | Path | Client method | Test |
|---|---|---|---|
| PUT | `scanners/{scanner_id}/link` | `IPlatformScannerTasks.SetLinkStateAsync` | `PlatformScannerTasksTests.SetLinkState_PutsLink` |
| POST | `scanners/{scanner_id}/scans/{scan_uuid}/control` | `IPlatformScannerTasks.ControlScanAsync` | `PlatformScannerTasksTests.ControlScan_PostsAction` |
| POST | `scanners/{scanner_uuid}/directives` | `IPlatformScannerTasks.SendDirectiveAsync` | `PlatformScannerTasksTests.SendDirective_PostsDirectiveAndReadsResult` |
| POST | `scanners/bulk/directives` | `IPlatformScannerTasks.SendBulkDirectiveAsync` | `PlatformScannerTasksTests.SendBulkDirective_PostsScannersAndReadsResults` |
