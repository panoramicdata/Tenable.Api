# Vulnerability Management: Editor

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Editor`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `editor/{type}/{id}` | `IVmEditor.GetAsync` | `VmEditorTests.Get_SendsTypeAndMapsEveryField` |
| GET | `editor/{type}/{object_id}/audits/{file_id}` | `IVmEditor.DownloadAuditAsync` | `VmEditorTests.DownloadAudit_GetsFile` |
| GET | `editor/{type}/templates` | `IVmEditor.ListTemplatesAsync` | `VmEditorTests.ListTemplates_SendsTypeAndMapsEveryField` |
| GET | `editor/{type}/templates/{wizard_uuid}` | `IVmEditor.GetTemplateAsync` | `VmEditorTests.GetTemplate_GetsTemplateAndMapsEveryField` |
| GET | `editor/policy/{policy_id}/families/{family_id}/plugins/{plugin_id}` | `IVmEditor.GetPluginDescriptionAsync` | `VmEditorTests.GetPluginDescription_GetsPluginAndMapsEveryField` |
