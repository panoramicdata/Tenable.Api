# Vulnerability Management: Scan Status

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scan Status`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scans/{scan_id}/latest-status` | `IVmScans.GetLatestStatusAsync` | `VmScansTests.GetLatestStatus_GetsStatus` |
| GET | `scans/{scan_id}/progress` | `IVmScans.GetProgressAsync` | `VmScansTests.GetProgress_SendsRunAndReadsProgress` |
| PUT | `scans/{scan_id}/status` | `IVmScans.SetReadStatusAsync` | `VmScansTests.SetReadStatus_PutsRead` |
