# Vulnerability Management: Scans

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scans`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scan-configs/references/by-agent-group/{agent_group_uuid}` | `IVmScans.ListByAgentGroupAsync` | `VmScansTests.ListByAgentGroup_GetsConfigsAndMapsEveryField` |
| GET | `scans` | `IVmScans.ListAsync` | `VmScansTests.List_SendsFiltersAndMapsEveryField` |
| POST | `scans` | `IVmScans.CreateAsync` | `VmScansTests.Create_PostsTemplateAndSettingsAndMapsEveryField` |
| GET | `scans/{scan_id}` | `IVmScans.GetAsync` | `VmScansTests.Get_SendsHistoryAndMapsEveryField` |
| PUT | `scans/{scan_id}` | `IVmScans.UpdateAsync` | `VmScansTests.Update_PutsTemplateAndSettings` |
| DELETE | `scans/{scan_id}` | `IVmScans.DeleteAsync` | `VmScansTests.Delete_DeletesScan` |
