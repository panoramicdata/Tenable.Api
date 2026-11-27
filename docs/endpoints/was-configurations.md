# Web App Scanning: Configurations

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Configurations`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/export/configs/{config_id}` | `IWasConfigs.ExportForCiCdAsync` | `WasConfigsTests.ExportForCiCd_ReturnsTheHoconFile` |
| GET | `api/v3/export/configs/remediation/{vuln_id}` | `IWasConfigs.GetRemediationAsync` | `WasConfigsTests.GetRemediation_ReadsConfiguration` |
| POST | `was/v2/configs` | `IWasConfigs.CreateAsync` | `WasConfigsTests.Create_PostsEveryFieldAndReadsReference` |
| GET | `was/v2/configs/{config_id}` | `IWasConfigs.GetAsync` | `WasConfigsTests.Get_ReadsEveryField` |
| PUT | `was/v2/configs/{config_id}` | `IWasConfigs.UpsertAsync` | `WasConfigsTests.Upsert_PutsMinimalRequest` |
| PATCH | `was/v2/configs/{config_id}` | `IWasConfigs.MoveAsync` | `WasConfigsTests.Move_PatchesFolderName` |
| DELETE | `was/v2/configs/{config_id}` | `IWasConfigs.DeleteAsync` | `WasConfigsTests.Delete_DeletesConfiguration` |
| GET | `was/v2/configs/{config_id}/status/{tracking_id}` | `IWasConfigs.GetStatusAsync` | `WasConfigsTests.GetStatus_ReadsTrackingStatus` |
| POST | `was/v2/configs/search` | `IWasConfigs.SearchAsync` | `WasConfigsTests.Search_PostsFilterAndIsAllowedWhenReadOnly` |
