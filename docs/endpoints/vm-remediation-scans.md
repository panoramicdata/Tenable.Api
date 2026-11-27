# Vulnerability Management: Remediation Scans

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Remediation Scans`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scans/remediation` | `IVmRemediationScans.ListAsync` | `VmRemediationScansTests.List_SendsPagingAndMapsEveryField` |
| POST | `scans/remediation` | `IVmRemediationScans.CreateAsync` | `VmRemediationScansTests.Create_PostsSettingsAndPluginsAndMapsEveryField` |
