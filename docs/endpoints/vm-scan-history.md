# Vulnerability Management: Scan History

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scan History`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scans/{scan_id}/history` | `IVmScanHistory.ListAsync` | `VmScanHistoryTests.List_SendsRolloverFlagAndPagingAndMapsEveryField` |
| GET | `scans/{scan_id}/history/{history_uuid}` | `IVmScanHistory.GetAsync` | `VmScanHistoryTests.Get_GetsRunAndMapsEveryField` |
| DELETE | `scans/{scan_id}/history/{history_uuid}` | `IVmScanHistory.DeleteAsync` | `VmScanHistoryTests.Delete_DeletesRunWithRollovers` |
