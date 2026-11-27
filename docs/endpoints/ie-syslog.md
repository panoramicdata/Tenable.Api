# Identity Exposure: Syslog

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Syslog`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/syslogs` | `IIdentityExposureSyslogs.ListAsync` | `IdentityExposureSyslogsTests.List_SendsGetAndReadsNotifiers` |
| POST | `api/syslogs` | `IIdentityExposureSyslogs.CreateAsync` | `IdentityExposureSyslogsTests.Create_PostsArrayOfNotifiers` |
| GET | `api/syslogs/{id}` | `IIdentityExposureSyslogs.GetAsync` | `IdentityExposureSyslogsTests.Get_SendsIdAndReadsNotifier` |
| PATCH | `api/syslogs/{id}` | `IIdentityExposureSyslogs.UpdateAsync` | `IdentityExposureSyslogsTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/syslogs/{id}` | `IIdentityExposureSyslogs.DeleteAsync` | `IdentityExposureSyslogsTests.Delete_SendsDelete` |
| POST | `api/syslogs/test-message` | `IIdentityExposureSyslogs.SendTestAsync` | `IdentityExposureSyslogsTests.SendTest_PostsUnsavedSettings` |
| GET | `api/syslogs/test-message/{id}` | `IIdentityExposureSyslogs.SendSavedTestAsync` | `IdentityExposureSyslogsTests.SendSavedTest_SendsGet` |
