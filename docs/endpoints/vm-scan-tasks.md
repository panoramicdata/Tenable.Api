# Vulnerability Management: Scan Tasks

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scan Tasks`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `scans/{scan_id}/copy` | `IVmScans.CopyAsync` | `VmScansTests.Copy_PostsFolderAndNameAndMapsEveryField` |
| POST | `scans/{scan_id}/credentials/{credentials_id}/upgrade` | `IVmScans.UpgradeCredentialsAsync` | `VmScansTests.UpgradeCredentials_PostsManagedCredentials` |
| PUT | `scans/{scan_id}/schedule` | `IVmScans.SetScheduleAsync` | `VmScansTests.SetSchedule_PutsEnabledAndMapsEveryField` |
| POST | `scans/check-auto-targets` | `IVmScans.CheckRoutesAsync` | `VmScansTests.CheckRoutes_PostsTargetsAndIsAllowedWhenReadOnly` |
| GET | `scans/count` | `IVmScans.CountAsync` | `VmScansTests.Count_SendsActiveAndReadsCount` |
| POST | `scans/import` | `IVmScans.ImportAsync` | `VmScansTests.Import_PostsFileAndMapsEveryField` |
| GET | `scans/timezones` | `IVmScans.ListTimezonesAsync` | `VmScansTests.ListTimezones_GetsTimezonesAndMapsEveryField` |
