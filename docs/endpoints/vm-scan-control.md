# Vulnerability Management: Scan Control

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scan Control`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `scans/{scan_id}/launch` | `IVmScans.LaunchAsync` | `VmScansTests.Launch_PostsTargetsAndReadsRun` |
| POST | `scans/{scan_id}/pause` | `IVmScans.PauseAsync` | `VmScansTests.Pause_PostsToScan` |
| POST | `scans/{scan_id}/resume` | `IVmScans.ResumeAsync` | `VmScansTests.Resume_PostsToScan` |
| POST | `scans/{scan_id}/stop` | `IVmScans.StopAsync` | `VmScansTests.Stop_PostsToScan` |
| POST | `scans/{schedule_uuid}/force-stop` | `IVmScans.ForceStopAsync` | `VmScansTests.ForceStop_PostsToSchedule` |
