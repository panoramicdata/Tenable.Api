# Vulnerability Management: Scan Results

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scan Results`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scans/{scan_id}/attachments/{attachment_id}` | `IVmScanResults.GetAttachmentAsync` | `VmScanResultsTests.GetAttachment_DownloadsFileWithKey` |
| GET | `scans/{scan_uuid}/hosts/{host_id}` | `IVmScanResults.GetHostAsync` | `VmScanResultsTests.GetHost_SendsRunAndMapsEveryField` |
| GET | `scans/{scan_uuid}/hosts/{host_id}/plugins/{plugin_id} (deprecated)` | | |
