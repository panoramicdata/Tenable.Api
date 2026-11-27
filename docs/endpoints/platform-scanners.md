# Tenable Platform & Settings: Scanners

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scanners`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners` | `IPlatformScanners.ListAsync` | `PlatformScannersTests.List_ReadsScanners` |
| GET | `scanners/{scanner_id}` | `IPlatformScanners.GetAsync` | `PlatformScannersTests.Get_ReadsScanner` |
| PUT | `scanners/{scanner_id}` | `IPlatformScanners.UpdateAsync` | `PlatformScannersTests.Update_PutsChangesAndReadsResult` |
| DELETE | `scanners/{scanner_id}` | `IPlatformScanners.DeleteAsync` | `PlatformScannersTests.Delete_DeletesScanner` |
| GET | `scanners/{scanner_id}/aws-targets` | `IPlatformScanners.GetAwsTargetsAsync` | `PlatformScannersTests.GetAwsTargets_ReadsTarget` |
| GET | `scanners/{scanner_id}/key` | `IPlatformScanners.GetKeyAsync` | `PlatformScannersTests.GetKey_EscapesIdAndReadsKey` |
| GET | `scanners/{scanner_id}/scans` | `IPlatformScanners.ListScansAsync` | `PlatformScannersTests.ListScans_ReadsRunningScans` |
